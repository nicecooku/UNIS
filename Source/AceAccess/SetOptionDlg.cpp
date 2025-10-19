// SetOptionDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetOptionDlg.h"
#include "SetLocalDlg.h"
#include "SetServerDlg.h"
#include "SetAlarmDlg.h"
#include "SetMailDlg.h"
#include "SetElseConfigDlg.h"
#include "SetPasswordDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetOptionDlg dialog


CSetOptionDlg::CSetOptionDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetOptionDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetOptionDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CSetOptionDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetOptionDlg)
	DDX_Control(pDX, IDC_TB_CTRL, m_TabCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetOptionDlg, CDialog)
	//{{AFX_MSG_MAP(CSetOptionDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetOptionDlg message handlers

BOOL CSetOptionDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();

	// TODO: Add extra initialization here
	SetWindowText(theApp.multiLang->GetTextItem(TDS_ENVIRONMENT_SETTINGS));
	if(sc.bUnisWork)
	{
		m_TabCtrl.SetDlgPages(5, true);
		m_TabCtrl.AddDlgPages(new CSetLocalDlg, IDD_SET_LOCAL, theApp.multiLang->GetTextItem(TDS_LOCAL_OPTION_SETTING));
		m_TabCtrl.AddDlgPages(new CSetServerDlg, IDD_SET_SERVER, theApp.multiLang->GetTextItem(TDS_SERVER_OPTION_SETTING));
		m_TabCtrl.AddDlgPages(new CSetAlarmDlg, IDD_SET_ALARM, theApp.multiLang->GetTextItem(TDS_ALARM_OPTION_SETTING));
		m_TabCtrl.AddDlgPages(new CSetMailDlg, IDD_SET_MAIL, theApp.multiLang->GetTextItem(TDS_MAIL_OPTION_SETTING));
		m_TabCtrl.AddDlgPages(new CSetPasswordDlg, IDD_SET_PASSWORD, theApp.multiLang->GetTextItem(TDS_SET_PWD_SECURITY));
		m_TabCtrl.AddDlgPages(new CSetElseConfigDlg, IDD_SET_ELSE_CONFIG, theApp.multiLang->GetTextItem(TDS_ELSE_OPTION_SETTING));
	}
	else
	{
		m_TabCtrl.SetDlgPages(4, true);
		m_TabCtrl.AddDlgPages(new CSetLocalDlg, IDD_SET_LOCAL, theApp.multiLang->GetTextItem(TDS_LOCAL_OPTION_SETTING));
		m_TabCtrl.AddDlgPages(new CSetServerDlg, IDD_SET_SERVER, theApp.multiLang->GetTextItem(TDS_SERVER_OPTION_SETTING));
		m_TabCtrl.AddDlgPages(new CSetMailDlg, IDD_SET_MAIL, theApp.multiLang->GetTextItem(TDS_MAIL_OPTION_SETTING));
		m_TabCtrl.AddDlgPages(new CSetAlarmDlg, IDD_SET_ALARM, theApp.multiLang->GetTextItem(TDS_ALARM_OPTION_SETTING));
		m_TabCtrl.AddDlgPages(new CSetPasswordDlg, IDD_SET_PASSWORD, theApp.multiLang->GetTextItem(TDS_SET_PWD_SECURITY));
	}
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

void CSetOptionDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	
	// TODO: Add your message handler code here
	
}

HBRUSH CSetOptionDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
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


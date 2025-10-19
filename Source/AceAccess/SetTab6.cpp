// SetTab6.cpp : implementation file
//

#include "stdafx.h"
#include "AceAccess.h"
#include "SetTab6.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetTab6 dialog


CSetTab6::CSetTab6(CWnd* pParent /*=NULL*/)
	: CDialog(CSetTab6::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetTab6)
	m_tmBreakfast1 = 0;
	m_tmBreakfast2 = 0;
	m_tmDinner1 = 0;
	m_tmDinner2 = 0;
	m_tmLatesnack1 = 0;
	m_tmLatesnack2 = 0;
	m_tmLunch1 = 0;
	m_tmLunch2 = 0;
	m_tmSnack1 = 0;
	m_tmSnack2 = 0;
	//}}AFX_DATA_INIT
}


void CSetTab6::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetTab6)
	DDX_Control(pDX, IDC_TIME_SNACK2, m_dtSnack2);
	DDX_Control(pDX, IDC_TIME_SNACK1, m_dtSnack1);
	DDX_Control(pDX, IDC_TIME_LUNCH2, m_dtLunch2);
	DDX_Control(pDX, IDC_TIME_LUNCH1, m_dtLunch1);
	DDX_Control(pDX, IDC_TIME_LATESNACK2, m_dtLatesnack2);
	DDX_Control(pDX, IDC_TIME_LATESNACK1, m_dtLatesnack1);
	DDX_Control(pDX, IDC_TIME_DINNER2, m_dtDinner2);
	DDX_Control(pDX, IDC_TIME_DINNER1, m_dtDinner1);
	DDX_Control(pDX, IDC_TIME_BREAKFAST2, m_dtBreakfast2);
	DDX_Control(pDX, IDC_TIME_BREAKFAST1, m_dtBreakfast1);
	DDX_DateTimeCtrl(pDX, IDC_TIME_BREAKFAST1, m_tmBreakfast1);
	DDX_DateTimeCtrl(pDX, IDC_TIME_BREAKFAST2, m_tmBreakfast2);
	DDX_DateTimeCtrl(pDX, IDC_TIME_DINNER1, m_tmDinner1);
	DDX_DateTimeCtrl(pDX, IDC_TIME_DINNER2, m_tmDinner2);
	DDX_DateTimeCtrl(pDX, IDC_TIME_LATESNACK1, m_tmLatesnack1);
	DDX_DateTimeCtrl(pDX, IDC_TIME_LATESNACK2, m_tmLatesnack2);
	DDX_DateTimeCtrl(pDX, IDC_TIME_LUNCH1, m_tmLunch1);
	DDX_DateTimeCtrl(pDX, IDC_TIME_LUNCH2, m_tmLunch2);
	DDX_DateTimeCtrl(pDX, IDC_TIME_SNACK1, m_tmSnack1);
	DDX_DateTimeCtrl(pDX, IDC_TIME_SNACK2, m_tmSnack2);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetTab6, CDialog)
	//{{AFX_MSG_MAP(CSetTab6)
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetTab6 message handlers

void CSetTab6::RefreshControls()
{
	GetDlgItem(IDC_ST_BREAKFAST)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_BREAKFAST));
	GetDlgItem(IDC_ST_LUNCH)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_LUNCH));
	GetDlgItem(IDC_ST_DINNER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_DINNER));
	GetDlgItem(IDC_ST_LATESNACK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_LATESNACK));
	GetDlgItem(IDC_ST_SNACK)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_SNACK));

	m_dtBreakfast1.SetFormat("HH:mm");
	m_dtBreakfast2.SetFormat("HH:mm");
	m_dtLunch1.SetFormat("HH:mm");
	m_dtLunch2.SetFormat("HH:mm");
	m_dtDinner1.SetFormat("HH:mm");
	m_dtDinner2.SetFormat("HH:mm");
	m_dtLatesnack1.SetFormat("HH:mm");
	m_dtLatesnack2.SetFormat("HH:mm");
	m_dtSnack1.SetFormat("HH:mm");
	m_dtSnack2.SetFormat("HH:mm");

	m_tmBreakfast1 = CTime(2000, 1,1, 0,0,0);
	m_tmBreakfast2 = CTime(2000, 1,1, 0,0,0);
	m_tmLunch1 = CTime(2000, 1,1, 0,0,0);
	m_tmLunch2 = CTime(2000, 1,1, 0,0,0);
	m_tmDinner1 = CTime(2000, 1,1, 0,0,0);
	m_tmDinner2 = CTime(2000, 1,1, 0,0,0);
	m_tmLatesnack1 = CTime(2000, 1,1, 0,0,0);
	m_tmLatesnack2 = CTime(2000, 1,1, 0,0,0);
	m_tmSnack1 = CTime(2000, 1,1, 0,0,0);
	m_tmSnack2 = CTime(2000, 1,1, 0,0,0);

	UpdateData(FALSE);
}

BOOL CSetTab6::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	RefreshControls();
	
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

HBRUSH CSetTab6::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
		return theApp.dlgBkBrush;
  	} 
	HBRUSH hbr = CDialog::OnCtlColor(pDC, pWnd, nCtlColor);
	return hbr;
}

// ViewInitMenu.cpp : implementation file
//

#include "stdafx.h"
#include APP_HEADER_FILE
#include "PreDef.h"
//nclude "aceaccess.h"

#include "MainFrm.h"
#include "ViewInitMenu.h"

#include "LogSearchMainDlg.h"
#include "SetOptionDlg.h"
#include "HTMLhelp.h"		// HTML Help API Header
#include "InfoEmployeDlg.h"
#include "InfoVisitorDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CViewInitMenu

IMPLEMENT_DYNCREATE(CViewInitMenu, CFormView)

CViewInitMenu::CViewInitMenu()
	: CFormView(CViewInitMenu::IDD)
{
	//{{AFX_DATA_INIT(CViewInitMenu)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT

	bInitial = FALSE;
}

CViewInitMenu::~CViewInitMenu()
{
}

void CViewInitMenu::DoDataExchange(CDataExchange* pDX)
{
	CFormView::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CViewInitMenu)
	DDX_Control(pDX, IDC_TITLE_ARROW, m_ctl_Arrow);
	DDX_Control(pDX, IDC_ST_TITLEBAR, m_ctl_Title);
	DDX_Control(pDX, IDC_BTN_ACCESSCONTROL, m_ctl_BtnAccessCtrl);
	DDX_Control(pDX, IDC_BTN_CONFIGURATION, m_ctl_BtnConfig);
	DDX_Control(pDX, IDC_BTN_HELP, m_ctl_BtnHelp);
	DDX_Control(pDX, IDC_BTN_LOG, m_ctl_BtnLog);
	DDX_Control(pDX, IDC_BTN_USER, m_ctl_BtnUser);
	DDX_Control(pDX, IDC_BTN_MONITORING, m_ctl_Monitoring);
	DDX_Control(pDX, IDC_BTN_VISITOR, m_ctl_Visitor);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CViewInitMenu, CFormView)
	//{{AFX_MSG_MAP(CViewInitMenu)
	ON_BN_CLICKED(IDC_BTN_MONITORING, OnBtnMonitoring)
	ON_BN_CLICKED(IDC_BTN_CONFIGURATION, OnBtnConfiguration)
	ON_BN_CLICKED(IDC_BTN_LOG, OnBtnLog)
	ON_BN_CLICKED(IDC_BTN_HELP, OnBtnHelp)
	ON_WM_CTLCOLOR()
	ON_WM_SIZE()
	ON_BN_CLICKED(IDC_BTN_ACCESSCONTROL, OnBtnAccesscontrol)
	ON_BN_CLICKED(IDC_BTN_VISITOR, OnBtnVisitor)
	ON_BN_CLICKED(IDC_BTN_USER, OnBtnUser)
	ON_WM_PAINT()
	ON_WM_DESTROY()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CViewInitMenu diagnostics

#ifdef _DEBUG
void CViewInitMenu::AssertValid() const
{
	CFormView::AssertValid();
}

void CViewInitMenu::Dump(CDumpContext& dc) const
{
	CFormView::Dump(dc);
}
#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CViewInitMenu message handlers

void CViewInitMenu::OnInitialUpdate() 
{
	CFormView::OnInitialUpdate();
	
	// TODO: Add your specialized code here and/or call the base class

	m_BackBrush.CreateSolidBrush(RGB(255,255, 255));

	bInitial = TRUE;

	RefreshControl();
	
}


void CViewInitMenu::OnBtnMonitoring() 
{
	// TODO: Add your control notification handler code here
	((CMainFrame *)theApp.m_pMainWnd)->ShowInitView(VIEW_MONITOR);
//	((CMainFrame *)theApp.m_pMainWnd)->ChangeView(VIEW_MONITOR);	
}

void CViewInitMenu::OnBtnConfiguration() 
{
	// TODO: Add your control notification handler code here

	if(!sc.logon.auth.setLocal)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}		
	CSetOptionDlg dlg;
	sc.pTopDlg = &dlg;
	if(dlg.DoModal() == IDOK)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RESTART));
		DestroyWindow();
	}
	sc.pTopDlg = NULL;	
}

void CViewInitMenu::OnBtnLog() 
{
	// TODO: Add your control notification handler code here

	CLogSearchMainDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;		
}

void CViewInitMenu::OnBtnHelp() 
{
	// TODO: Add your control notification handler code here
	CString strPath;
	strPath.Format("%sHelp\\UnisHelp.chm", theApp.m_szProgramDir);
	
	HtmlHelp(NULL, strPath, HH_DISPLAY_TOPIC, 0);
}

HBRUSH CViewInitMenu::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
{
	HBRUSH hbr = CFormView::OnCtlColor(pDC, pWnd, nCtlColor);

		if (nCtlColor != CTLCOLOR_EDIT && nCtlColor != CTLCOLOR_LISTBOX) {
   		pDC->SetBkMode(TRANSPARENT);
	//	return theApp.dlgBkBrush;
		return m_BackBrush;
  	} 

	// TODO: Change any attributes of the DC here
	
	// TODO: Return a different brush if the default is not desired
	return hbr;
}
void CViewInitMenu::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	
	// TODO: Add your message handler code here

	if(bInitial)
	{

		CRect rcClient, rcControl, rcText, MyRect;
		GetClientRect(&rcClient);
		
		int xSpace = rcClient.Width()/100;
		int ySpace = rcClient.Height()/100;
		int nSpace = 0;

		//텍스트바
		GetDlgItem(IDC_TITLE_ARROW)->GetWindowRect(&rcControl);
		GetDlgItem(IDC_TITLE_ARROW)->MoveWindow(xSpace, ySpace, rcControl.Width(), rcControl.Height()); // 타이틀바 "U"
		m_ctl_Title.MoveWindow(xSpace+rcControl.Width(), ySpace*3, 550, 24);	//타이틀바 텍스트
		GetDlgItem(IDC_ST_TITLE)->MoveWindow(xSpace, ySpace+rcControl.Height()+xSpace/4, rcClient.Width()-xSpace*2, 2);	//타이틀바 언더라인

		GetDlgItem(IDC_VIRDI_LOGO)->GetWindowRect(&rcControl);
		nSpace = ySpace+rcControl.Height()+xSpace/4 - rcControl.Height();
		GetDlgItem(IDC_VIRDI_LOGO)->MoveWindow(rcClient.Width()-rcControl.Width()-xSpace, nSpace, rcControl.Width(), rcControl.Height() );

		//중앙 원 이미지
		int DefaultX = 1677; // 해상도 width 1920 일때
		int DefaultY = 993;  // 해상도 height 1080 일때
		GetDlgItem(IDC_IMG_ABOUTUNIS)->GetWindowRect(&rcControl);

		int nClientX = rcClient.Width();
		int nClientY = rcClient.Height();

		int nControlWidth = (nClientX*450) / DefaultX;
		int nControlHeight = (nClientY*450) / DefaultY;

		nControlWidth = max(nControlWidth, nControlHeight);
		nControlHeight = max(nControlWidth, nControlHeight);

		rcControl.SetRect(0, 0 , nControlWidth, nControlHeight);
		GetDlgItem(IDC_IMG_ABOUTUNIS)->MoveWindow(rcClient.Width()/2 - (rcControl.Width()/2), (rcClient.Height()/2)+(nSpace) - (rcControl.Height()/2), rcControl.Width(), rcControl.Height());

		int nLeft = rcClient.Width()/2 - (rcControl.Width()/2);
		int nRight = nLeft + rcControl.Width();
		int nTop = (rcClient.Height()/2) + /*(20)*/ - (rcControl.Height()/2);
		int nBottom = nTop + rcControl.Height();
		
		GetDlgItem(IDC_BTN_MONITORING)->GetWindowRect(&rcControl);
		GetDlgItem(IDC_ST_MONITORING)->GetWindowRect(&rcText);

		// 첫째줄
		GetDlgItem(IDC_BTN_MONITORING)->MoveWindow(nLeft-rcControl.Width()+xSpace*2, nTop-(rcControl.Height()/2), rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_MONITORING)->MoveWindow(nLeft-rcText.Width()+xSpace, nTop-(rcControl.Height()/2) + rcControl.Height(), rcText.Width(), 15);

		GetDlgItem(IDC_BTN_USER)->MoveWindow(nRight-xSpace*2, nTop - (rcControl.Height()/2), rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_USER)->MoveWindow(nRight-xSpace*3, nTop-(rcControl.Height()/2) + rcControl.Height() , rcText.Width(), 15);

		// 둘째줄
		GetDlgItem(IDC_BTN_LOG)->MoveWindow(nLeft-rcControl.Width()-xSpace*4, nTop+((nBottom - nTop)/2)-(rcControl.Height()/2), rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_LOG)->MoveWindow(nLeft-rcText.Width()-xSpace*5, nTop + ((nBottom - nTop)/2) - (rcControl.Height()/2) + rcControl.Height(), rcText.Width(), 15);

		GetDlgItem(IDC_BTN_VISITOR)->MoveWindow(nRight+xSpace*4, nTop + ((nBottom - nTop)/2) - (rcControl.Height()/2), rcControl.Width(), rcControl.Height());		
		GetDlgItem(IDC_ST_VISITOR)->MoveWindow(nRight+xSpace*3, nTop + ((nBottom - nTop)/2) - (rcControl.Height()/2) + rcControl.Height(), rcText.Width() + 20, 15);

		// 셋째줄
		GetDlgItem(IDC_BTN_CONFIGURATION)->MoveWindow(nLeft-rcControl.Width()+xSpace*2, nBottom-(rcControl.Height()/2), rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_CONFIG)->MoveWindow(nLeft-rcControl.Width()+xSpace, nBottom - (rcControl.Height()/2) + rcControl.Height(), rcText.Width(), 15);

		GetDlgItem(IDC_BTN_ACCESSCONTROL)->MoveWindow(nRight-xSpace*2 , nBottom-(rcControl.Height()/2), rcControl.Width(), rcControl.Height(), TRUE);
		GetDlgItem(IDC_ST_ACCESS)->MoveWindow(nRight-xSpace*3, nBottom+(rcControl.Height()/2), rcText.Width() +20, 15);

		// 넷째줄
		GetDlgItem(IDC_BTN_HELP)->MoveWindow(rcClient.Width()/2 - rcControl.Width()/2, nBottom+xSpace, rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_HELP)->MoveWindow(rcClient.Width()/2 - rcText.Width()/2, nBottom+xSpace+rcControl.Height(), rcText.Width(), 15);



		//하단 설명 텍스트
//		GetDlgItem(IDC_ST_VIEW1)->MoveWindow(nLeft + 50, nTop + 200, 230, 80);
//		GetDlgItem(IDC_ST_VIEW2)->MoveWindow(rcControl.left + 205 + 65 + 10, rcControl.top + 160, 230, 80);
//		GetDlgItem(IDC_ST_VIEW3)->MoveWindow(rcControl.left + 205 + 65 + 10, rcControl.top + 260, 230, 80);
	}
}
/*
void CViewInitMenu::OnSize(UINT nType, int cx, int cy) 
{
	CFormView::OnSize(nType, cx, cy);
	
	// TODO: Add your message handler code here

	if(bInitial)
	{
		CRect rcClient, rcControl, rcText, MyRect;;
		GetClientRect(&rcClient);
		
		//텍스트바
		GetDlgItem(IDC_TITLE_ARROW)->MoveWindow(20, 5, 80, 70);
		GetDlgItem(IDC_ST_TITLE)->MoveWindow(20, 20 + 48, rcClient.Width() - 150, 2);	//타이틀바 언더라인
		m_ctl_Title.MoveWindow(100, 35, 550, 24);	//타이틀바 텍스트

		GetDlgItem(IDC_VIRDI_LOGO)->GetWindowRect(&rcControl);
		GetDlgItem(IDC_VIRDI_LOGO)->MoveWindow(rcClient.Width() - rcControl.Width() - 20, 40, rcControl.Width(), rcControl.Height() );

		//중앙 원 이미지
		GetDlgItem(IDC_IMG_ABOUTUNIS)->GetWindowRect(&rcControl);
		GetDlgItem(IDC_IMG_ABOUTUNIS)->MoveWindow(rcClient.Width()/2 - (rcControl.Width()/2), (rcClient.Height()/2) + (20) - (rcControl.Height()/2), rcControl.Width(), rcControl.Height());

		int nLeft = rcClient.Width()/2 - (rcControl.Width()/2);
		int nRight = nLeft + rcControl.Width();
		int nTop = (rcClient.Height()/2) + (20) - (rcControl.Height()/2);
		int nBottom = nTop + rcControl.Height();

		GetDlgItem(IDC_BTN_MONITORING)->GetWindowRect(&rcControl);
		GetDlgItem(IDC_ST_MONITORING)->GetWindowRect(&rcText);

		GetDlgItem(IDC_BTN_MONITORING)->MoveWindow(nLeft - rcControl.Width() + 40, nTop - (rcControl.Height()/2), rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_MONITORING)->MoveWindow(nLeft - rcControl.Width() - 10 , nTop - (rcControl.Height()/2) +  rcControl.Height(), rcText.Width(), 15);

		GetDlgItem(IDC_BTN_USER)->MoveWindow(nRight - 45, nTop - (rcControl.Height()/2), rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_USER)->MoveWindow(nRight - 40, nTop - (rcControl.Height()/2) + rcControl.Height() , rcText.Width(), 15);

		GetDlgItem(IDC_BTN_LOG)->MoveWindow( nLeft - rcControl.Width() - 25, nTop + ((nBottom - nTop)/2) - (rcControl.Height()/2), rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_LOG)->MoveWindow( nLeft - rcControl.Width() - 25, nTop + ((nBottom - nTop)/2) - (rcControl.Height()/2) + rcControl.Height(), rcText.Width(), 15);

		GetDlgItem(IDC_BTN_VISITOR)->MoveWindow( nRight + 30, nTop + ((nBottom - nTop)/2) - (rcControl.Height()/2), rcControl.Width(), rcControl.Height());		
		GetDlgItem(IDC_ST_VISITOR)->MoveWindow( nRight + 30, nTop + ((nBottom - nTop)/2) - (rcControl.Height()/2) + rcControl.Height(), rcText.Width() + 20, 15);

		GetDlgItem(IDC_BTN_CONFIGURATION)->MoveWindow( nLeft - rcControl.Width() + 40, nBottom - (rcControl.Height()/2) - 10, rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_CONFIG)->MoveWindow( nLeft - rcControl.Width() + 40, nBottom - (rcControl.Height()/2) + rcControl.Height() - 10, rcText.Width(), 15);

		GetDlgItem(IDC_BTN_ACCESSCONTROL)->MoveWindow( nRight - 60 , nBottom - 60 , rcControl.Width(), rcControl.Height(), TRUE);
		GetDlgItem(IDC_ST_ACCESS)->MoveWindow( nRight - 60, nBottom - 60 + rcControl.Height(), rcText.Width() +20, 15);

		GetDlgItem(IDC_BTN_HELP)->MoveWindow(nLeft - 10 + (nRight - nLeft)/2 - (rcControl.Width()/2), nBottom + 25, rcControl.Width(), rcControl.Height());
		GetDlgItem(IDC_ST_HELP)->MoveWindow(nLeft - 10 + (nRight - nLeft)/2 - (rcControl.Width()/2), nBottom + 25 + rcControl.Height(), rcText.Width(), 15);



		//하단 설명 텍스트
//		GetDlgItem(IDC_ST_VIEW1)->MoveWindow(nLeft + 50, nTop + 200, 230, 80);
//		GetDlgItem(IDC_ST_VIEW2)->MoveWindow(rcControl.left + 205 + 65 + 10, rcControl.top + 160, 230, 80);
//		GetDlgItem(IDC_ST_VIEW3)->MoveWindow(rcControl.left + 205 + 65 + 10, rcControl.top + 260, 230, 80);
	}
}
*/
void CViewInitMenu::OnBtnAccesscontrol() 
{
	// TODO: Add your control notification handler code here
	((CMainFrame *)theApp.m_pMainWnd)->ShowInitView(VIEW_ACCESS);
//	((CMainFrame *)theApp.m_pMainWnd)->ChangeView(VIEW_ACCESS);	
}

void CViewInitMenu::OnBtnVisitor() 
{
	// TODO: Add your control notification handler code here
	((CMainFrame *)theApp.m_pMainWnd)->ShowInitView(VIEW_VISITOR);
//	((CMainFrame *)theApp.m_pMainWnd)->ChangeView(VIEW_VISITOR);	
	
	CInfoVisitorDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.d_id = 0;
	dlg.procType = JOB_PROC_INSERT;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CViewInitMenu::OnBtnUser() 
{
	// TODO: Add your control notification handler code here
	((CMainFrame *)theApp.m_pMainWnd)->ShowInitView(VIEW_EMPLOYE);
//	((CMainFrame *)theApp.m_pMainWnd)->ChangeView(VIEW_EMPLOYE);	


	CInfoEmployeDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.d_id = 0;
	dlg.procType = JOB_PROC_INSERT;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CViewInitMenu::RefreshControl()
{
	
	GetDlgItem(IDC_ST_MONITORING)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MANAGEMENT_MONITOR));
	GetDlgItem(IDC_ST_USER)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MAIN_ADD_USER));
	GetDlgItem(IDC_ST_ACCESS)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCESS_CONTROL));
	GetDlgItem(IDC_ST_HELP)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MAIN_HELP));
	GetDlgItem(IDC_ST_LOG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MAIN_LOG_MANAGEMENT));
	GetDlgItem(IDC_ST_VISITOR)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MAIN_ADD_VISITOR));
	GetDlgItem(IDC_ST_CONFIG)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ENVIRONMENT_SETTINGS));
	
	m_ctl_Monitoring.LoadBitmap(IDB_BTN_MONITORING);
	m_ctl_Monitoring.SetToolTipText(theApp.multiLang->GetTextItem(TDS_MANAGEMENT_MONITOR));
	
	m_ctl_BtnUser.LoadBitmap(IDB_BTN_USER);
	m_ctl_BtnUser.SetToolTipText(theApp.multiLang->GetTextItem(TDS_MANAGEMENT_USER));
	
	m_ctl_BtnAccessCtrl.LoadBitmap(IDB_BTN_ACCESSCONTROL);
	m_ctl_BtnAccessCtrl.SetToolTipText(theApp.multiLang->GetTextItem(TDS_ACCESS_CONTROL));
	
	m_ctl_BtnHelp.LoadBitmap(IDB_BTN_HELP);
	m_ctl_BtnHelp.SetToolTipText(theApp.multiLang->GetTextItem(TDM_HELP));
	
	m_ctl_BtnLog.LoadBitmap(IDB_BTN_LOG);
	m_ctl_BtnLog.SetToolTipText(theApp.multiLang->GetTextItem(TDM_MANAGEMENT_LOG));
	
	m_ctl_Visitor.LoadBitmap(IDB_BTN_VISITOR);
	m_ctl_Visitor.SetToolTipText(theApp.multiLang->GetTextItem(TDS_MANAGEMENT_VISITOR));
	
	m_ctl_BtnConfig.LoadBitmap(IDB_BTN_CONFIG);
	m_ctl_BtnConfig.SetToolTipText(theApp.multiLang->GetTextItem(TDS_CONFIG));

	m_ctl_Title.SetText(_T("Welcome to UNIS Access Control"))
		.SetFontSize(24).SetFontBold(true).SetColor(RGB(0, 0, 0), RGB(255, 255, 255));
	

	GetDlgItem(IDC_ST_VIEW1)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_VIEW2)->ShowWindow(SW_HIDE);
	GetDlgItem(IDC_ST_VIEW3)->ShowWindow(SW_HIDE);

//	GetDlgItem(IDC_ST_VIEW1)->SetWindowText(theApp.multiLang->GetTextItem(TDS_ACCESSCTRL_INTRO));	
//	GetDlgItem(IDC_ST_VIEW2)->SetWindowText(theApp.multiLang->GetTextItem(TDS_TIMEATT_INTRO));			   
//	GetDlgItem(IDC_ST_VIEW3)->SetWindowText(theApp.multiLang->GetTextItem(TDS_MEAL_INTRO));
}

void CViewInitMenu::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	// TODO: Add your message handler code here


	// Do not call CFormView::OnPaint() for painting messages
}

void CViewInitMenu::OnDestroy() 
{
	CFormView::OnDestroy();
	
	// TODO: Add your message handler code here
	m_BackBrush.DeleteObject();
}

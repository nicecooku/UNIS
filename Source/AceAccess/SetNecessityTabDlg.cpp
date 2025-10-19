// SetNecessityTabDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SetNecessityTabDlg.h"
#include "SetNecessityFieldDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSetNecessityTabDlg dialog


CSetNecessityTabDlg::CSetNecessityTabDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CSetNecessityTabDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CSetNecessityTabDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CSetNecessityTabDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CSetNecessityTabDlg)
	DDX_Control(pDX, IDC_TB_CTRL, m_TabCtrl);
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSetNecessityTabDlg, CDialog)
	//{{AFX_MSG_MAP(CSetNecessityTabDlg)
	ON_WM_DESTROY()
	ON_WM_CTLCOLOR()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSetNecessityTabDlg message handlers

BOOL CSetNecessityTabDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	SetWindowText(theApp.multiLang->GetTextItem(TDM_SET_NECESSITY_FIELD));

	m_TabCtrl.SetDlgPages(3, true);

	// Tab별 정보 다름(0:사용자, 1:방문객, 2:단말기)
	CSetNecessityFieldDlg* pDlg0 = new CSetNecessityFieldDlg;
	pDlg0->nfType = 0;	// 사용자
	pDlg0->cntContent = theApp.nfCntEmploye;
	pDlg0->pContent = theApp.nfEmploye;
	CSetNecessityFieldDlg* pDlg1 = new CSetNecessityFieldDlg; 
	pDlg1->nfType = 1;	// 방문객
	pDlg1->cntContent = theApp.nfCntVisitor;
	pDlg1->pContent = theApp.nfVisitor;
	CSetNecessityFieldDlg* pDlg2 = new CSetNecessityFieldDlg; // 단말기
	pDlg2->nfType = 2;	// 단말기
	pDlg2->cntContent = theApp.nfCntTerminal;
	pDlg2->pContent = theApp.nfTerminal;

	m_TabCtrl.AddDlgPages(pDlg0, IDD_SET_NECESSITY_FIELD, theApp.multiLang->GetTextItem(TDS_USER));
	m_TabCtrl.AddDlgPages(pDlg1, IDD_SET_NECESSITY_FIELD, theApp.multiLang->GetTextItem(TDS_VISITOR));
	m_TabCtrl.AddDlgPages(pDlg2, IDD_SET_NECESSITY_FIELD, theApp.multiLang->GetTextItem(TDS_TERMINAL));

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

void CSetNecessityTabDlg::OnDestroy() 
{
	CDialog::OnDestroy();
	// TODO: Add your message handler code here
	
}

HBRUSH CSetNecessityTabDlg::OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor) 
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

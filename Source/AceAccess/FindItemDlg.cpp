// FindItemDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "FindItemDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CFindItemDlg dialog

CFindItemDlg::CFindItemDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CFindItemDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CFindItemDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CFindItemDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CFindItemDlg)
		// NOTE: the ClassWizard will add DDX and DDV calls here
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CFindItemDlg, CDialog)
	//{{AFX_MSG_MAP(CFindItemDlg)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CFindItemDlg message handlers

BOOL CFindItemDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	HWND hWnd;

	hWnd = GetSafeHwnd();

//	SetWindowLong(hWnd, GWL_EXSTYLE, GetWindowLong(hWnd, GWL_EXSTYLE) | WS_EX_LAYERED);
//	SetLayeredWindowAttributes(hWnd, 0, 128, LWA_ALPHA);	

	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

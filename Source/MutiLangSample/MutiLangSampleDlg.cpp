// MutiLangSampleDlg.cpp : implementation file
//

#include "stdafx.h"
#include "MutiLangSample.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "MutiLangSampleDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMutiLangSampleDlg dialog

CMutiLangSampleDlg::CMutiLangSampleDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CMutiLangSampleDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CMutiLangSampleDlg)
	//}}AFX_DATA_INIT
	// Note that LoadIcon does not require a subsequent DestroyIcon in Win32
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CMutiLangSampleDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMutiLangSampleDlg)
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CMutiLangSampleDlg, CDialog)
	//{{AFX_MSG_MAP(CMutiLangSampleDlg)
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_BN_CLICKED(IDC_BT_OPEN, OnBtOpen)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMutiLangSampleDlg message handlers

BOOL CMutiLangSampleDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon
	
	// TODO: Add extra initialization here
	/*
	HWND hWnd;
	GetDlgItem(IDC_STATIC1, &hWnd);
	m_ctrlTest.SetWindowText("Editable Text");
	m_btnOK.SetWindowText("Editable Button");
	SetWindowText("Editable DialogBox");
	*/

	m_pUCMultiLang = new CUCMultiLang();

	return TRUE;  // return TRUE  unless you set the focus to a control
}

// If you add a minimize button to your dialog, you will need the code below
//  to draw the icon.  For MFC applications using the document/view model,
//  this is automatically done for you by the framework.

void CMutiLangSampleDlg::OnPaint() 
{
	if (IsIconic())
	{
		CPaintDC dc(this); // device context for painting

		SendMessage(WM_ICONERASEBKGND, (WPARAM) dc.GetSafeHdc(), 0);

		// Center icon in client rectangle
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		// Draw the icon
		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CDialog::OnPaint();
	}
}

// The system calls this to obtain the cursor to display while the user drags
//  the minimized window.
HCURSOR CMutiLangSampleDlg::OnQueryDragIcon()
{
	return (HCURSOR) m_hIcon;
}

void CMutiLangSampleDlg::OnBtOpen() 
{
	// TODO: Add your control notification handler code here
	CFileDialog Dlg(true, "xls", "Excel",
				    OFN_HIDEREADONLY | OFN_OVERWRITEPROMPT,
				    "Excel Files (*.xls)|*.xls||");

	if(Dlg.DoModal() == IDOK)
	{

		m_pUCMultiLang->Load(Dlg.GetPathName());
		
		SetWindowText(m_pUCMultiLang->GetTextItem((int)IDD_MUTILANGSAMPLE_DIALOG));
		GetDlgItem(IDC_ST_TEXT)->SetWindowText(m_pUCMultiLang->GetTextItem((int)IDC_ST_TEXT));
		GetDlgItem(IDC_ED_TEXT)->SetWindowText(m_pUCMultiLang->GetTextItem((int)IDC_ED_TEXT));
		GetDlgItem(IDC_BT_TEXT)->SetWindowText(m_pUCMultiLang->GetTextItem((int)IDC_BT_TEXT));

	}	
}

BOOL CMutiLangSampleDlg::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	if(m_pUCMultiLang)
	{
		delete m_pUCMultiLang;
		m_pUCMultiLang = NULL;
	}
	return CDialog::DestroyWindow();
}

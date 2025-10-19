// IntroDlg.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "PopupIntroDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CPopupIntroDlg dialog


CPopupIntroDlg::CPopupIntroDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CPopupIntroDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CPopupIntroDlg)
		// NOTE: the ClassWizard will add member initialization here
	//}}AFX_DATA_INIT
}


void CPopupIntroDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CPopupIntroDlg)
		// NOTE: the ClassWizard will add DDX and DDV calls here
	//}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CPopupIntroDlg, CDialog)
	//{{AFX_MSG_MAP(CPopupIntroDlg)
	ON_WM_PAINT()
	ON_WM_TIMER()
	ON_WM_CLOSE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CPopupIntroDlg message handlers

BOOL CPopupIntroDlg::OnInitDialog() 
{
	CDialog::OnInitDialog();
	
	// TODO: Add extra initialization here
	CString	strFile;
	strFile.Format(".\\UNIS_Intro.bmp");
	strFile.MakeLower(); // 소문자로 변환
	if(strFile.Right(4) == ".bmp")
	{
		m_IntroPic.LoadBitmapFromFile(strFile);
		SetWindowPos(&wndTopMost, 0, 0, m_IntroPic.m_nWidth, m_IntroPic.m_nHeight, SWP_NOOWNERZORDER);
		m_IntroPic.DisplayBitmap(m_hWnd, 0, 0, m_IntroPic.m_nWidth, m_IntroPic.m_nHeight, true);
		//Invalidate(TRUE);
		
	}
	//ModifyStyleEx(WS_EX_APPWINDOW, WS_EX_TOOLWINDOW, 0); // 작업표시줄에 안나오게
	/*
	if(strFile.Right(4) == ".jpg") // JPEG 파일
	{
		UINT	len;
		BITMAPINFO	*bi;
		bi = CreateBitmapFromJpeg(strFile, &len);
		m_IntroPic.ReceiveBitmapData((BYTE*)bi, len);
	}
	*/
	
	SetTimer(1, 15000, NULL);
	SetTimer(2, 1000, NULL);
	return TRUE;  // return TRUE unless you set the focus to a control
	              // EXCEPTION: OCX Property Pages should return FALSE
}

void CPopupIntroDlg::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	// TODO: Add your message handler code here
	m_IntroPic.DisplayBitmap(m_hWnd, 0, 0, m_IntroPic.m_nWidth, m_IntroPic.m_nHeight, true);
	// Do not call CDialog::OnPaint() for painting messages
}

void CPopupIntroDlg::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	KillTimer(nIDEvent);
	if(nIDEvent == 1)
	{
		OnOK();
	}
	else if(nIDEvent == 2)
	{
		ShowWindow(SW_SHOW);
	}
		
	CDialog::OnTimer(nIDEvent);
}

void CPopupIntroDlg::OnClose() 
{
	// TODO: Add your message handler code here and/or call default
	
	CDialog::OnClose();
}

BOOL CPopupIntroDlg::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	m_IntroPic.RemoveBitmap();
	return CDialog::DestroyWindow();
}

// StaticScreen.cpp : implementation file
//

#include "stdafx.h"
//#include "WebApp.h"
#include "StaticScreen.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CStaticScreen

CStaticScreen::CStaticScreen()
{
}

CStaticScreen::~CStaticScreen()
{
}


BEGIN_MESSAGE_MAP(CStaticScreen, CStatic)
	//{{AFX_MSG_MAP(CStaticScreen)
	ON_WM_PAINT()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CStaticScreen message handlers

void CStaticScreen::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	// TODO: Add your message handler code here
//	DDX_Update(NULL);
	
	// Do not call CStatic::OnPaint() for painting messages
}

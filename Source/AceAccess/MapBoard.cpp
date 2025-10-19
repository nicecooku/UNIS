// MapBoard.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "MapBoard.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CMapBoard

CMapBoard::CMapBoard()
{
}

CMapBoard::~CMapBoard()
{
}


BEGIN_MESSAGE_MAP(CMapBoard, CStatic)
	//{{AFX_MSG_MAP(CMapBoard)
	ON_WM_SETFOCUS()
	ON_WM_KILLFOCUS()
	ON_WM_LBUTTONDOWN()
	ON_WM_PAINT()
	ON_WM_RBUTTONUP()
	ON_WM_MOUSEMOVE()
	ON_WM_LBUTTONUP()
	ON_WM_RBUTTONDOWN()
	ON_WM_LBUTTONDBLCLK()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMapBoard message handlers

void CMapBoard::PreSubclassWindow() 
{
	m_pWndParent = GetParent();	
	bFocus = false;
	CStatic::PreSubclassWindow();
}

void CMapBoard::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	m_pWndParent->SendMessage(WM_MAP_PAINT, (WPARAM)this, (LPARAM)&dc);
}

void CMapBoard::OnSetFocus(CWnd* pOldWnd) 
{
	CStatic::OnSetFocus(pOldWnd);
	bFocus = true;
}

void CMapBoard::OnKillFocus(CWnd* pNewWnd) 
{
	CStatic::OnKillFocus(pNewWnd);
	bFocus = false;
}

void CMapBoard::OnLButtonDown(UINT nFlags, CPoint point) 
{
	SetFocus();
	SetCapture();
//	CStatic::OnLButtonDown(nFlags, point);
	m_pWndParent->SendMessage(WM_MAP_LBUTTONDN, (WPARAM)this, MAKELONG(point.x, point.y));
}

void CMapBoard::OnLButtonUp(UINT nFlags, CPoint point) 
{
	ReleaseCapture();
//	CStatic::OnLButtonUp(nFlags, point);
	m_pWndParent->SendMessage(WM_MAP_LBUTTONUP, (WPARAM)this, MAKELONG(point.x, point.y));
}

void CMapBoard::OnRButtonDown(UINT nFlags, CPoint point) 
{
	SetFocus();
//	CStatic::OnRButtonDown(nFlags, point);
}

void CMapBoard::OnRButtonUp(UINT nFlags, CPoint point) 
{
//	CStatic::OnRButtonUp(nFlags, point);
	m_pWndParent->SendMessage(WM_MAP_RBUTTONUP, (WPARAM)this, MAKELONG(point.x, point.y));
}


void CMapBoard::OnMouseMove(UINT nFlags, CPoint point) 
{
//	CStatic::OnMouseMove(nFlags, point);
	if(point.x < 0)
	{
		int a = 0;
	}

	m_pWndParent->SendMessage(WM_MAP_MOUSEMOVE, (WPARAM)this, MAKELONG(point.x, point.y));
}



void CMapBoard::OnLButtonDblClk(UINT nFlags, CPoint point) 
{
//	CStatic::OnLButtonDblClk(nFlags, point);
	m_pWndParent->SendMessage(WM_MAP_LBTNDBLCLK, (WPARAM)this, MAKELONG(point.x, point.y));
}

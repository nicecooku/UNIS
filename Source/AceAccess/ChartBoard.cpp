// ChartBoard.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "ChartBoard.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CChartBoard

CChartBoard::CChartBoard()
{
}

CChartBoard::~CChartBoard()
{
}


BEGIN_MESSAGE_MAP(CChartBoard, CStatic)
	//{{AFX_MSG_MAP(CChartBoard)
	ON_WM_PAINT()
	ON_NOTIFY(NM_DBLCLK, IDC_STATIC1, OnDblclkChart1)
	ON_WM_RBUTTONUP()
	ON_WM_RBUTTONDOWN()
	ON_WM_LBUTTONDBLCLK()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CChartBoard message handlers

void CChartBoard::PreSubclassWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	m_pWndParent = GetParent();		
	CStatic::PreSubclassWindow();
}
void CChartBoard::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	// TODO: Add your message handler code here
	m_pWndParent->SendMessage(WM_CHART_PAINT, (WPARAM)this, (LPARAM)&dc);	
	// Do not call CStatic::OnPaint() for painting messages
}


void CChartBoard::OnDblclkChart1() 
{
}


void CChartBoard::OnRButtonUp(UINT nFlags, CPoint point) 
{
//	CStatic::OnRButtonUp(nFlags, point);
	m_pWndParent->SendMessage(WM_CHART_RBUTTONUP, (WPARAM)this, MAKELONG(point.x, point.y));
}


void CChartBoard::OnRButtonDown(UINT nFlags, CPoint point) 
{
	SetFocus();
//	CStatic::OnRButtonDown(nFlags, point);
}


void CChartBoard::OnLButtonDblClk(UINT nFlags, CPoint point) 
{
//	CStatic::OnLButtonDblClk(nFlags, point);
	m_pWndParent->SendMessage(WM_CHART_LBTNDBLCLK, (WPARAM)this, MAKELONG(point.x, point.y));
}

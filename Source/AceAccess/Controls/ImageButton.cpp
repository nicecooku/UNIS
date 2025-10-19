// ImageButton.cpp: implementation of the CImageButton class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
//#include "ImageSave.h"
#include "ImageButton.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CImageButton::CImageButton()
{
	m_bTracking = FALSE;
	m_bOver		= FALSE;
}

CImageButton::~CImageButton()
{

}

IMPLEMENT_DYNAMIC(CImageButton, CBitmapButton)

BEGIN_MESSAGE_MAP(CImageButton, CBitmapButton)
//{{AFX_MSG_MAP(CHoverButton)
ON_WM_MOUSEMOVE()
ON_MESSAGE(WM_MOUSELEAVE, OnMouseLeave)
ON_MESSAGE(WM_MOUSEHOVER, OnMouseHover)
//}}AFX_MSG_MAP
END_MESSAGE_MAP()


void CImageButton::DrawItem(LPDRAWITEMSTRUCT lpDrawItemStruct)
{
	CDC *mydc = CDC::FromHandle(lpDrawItemStruct->hDC);

	CDC *pMemDC = new CDC;
	pMemDC->CreateCompatibleDC(mydc);

	CBitmap * pOldBitmap;
	pOldBitmap = pMemDC->SelectObject(&mybitmap);
	
	CPoint point(0, 0);

	if(lpDrawItemStruct->itemState & ODS_SELECTED)
	{
		mydc->BitBlt(0, 0, m_ButtonSize.cx, m_ButtonSize.cy, pMemDC, m_ButtonSize.cx, 0, SRCCOPY);		//down
	}
	else if(lpDrawItemStruct->itemState & ODS_DISABLED)
	{
		mydc->BitBlt(0, 0, m_ButtonSize.cx, m_ButtonSize.cy, pMemDC,m_ButtonSize.cx * 3, 0, SRCCOPY);	//disable
	}
	else
	{
		if(m_bOver)
		{
			mydc->BitBlt(0, 0, m_ButtonSize.cx, m_ButtonSize.cy, pMemDC, m_ButtonSize.cx * 2, 0, SRCCOPY);	//over
		}
		else
		{
			mydc->BitBlt(0, 0, m_ButtonSize.cx, m_ButtonSize.cy, pMemDC, 0, 0,SRCCOPY);						//normal
		}
	}

	pMemDC->SelectObject(pOldBitmap);
	delete pMemDC;
}

BOOL CImageButton::LoadBitmap(UINT bitmapid)
{
	mybitmap.Attach(::LoadImage(::AfxGetInstanceHandle(),MAKEINTRESOURCE(bitmapid), IMAGE_BITMAP,0,0,LR_LOADMAP3DCOLORS));
	BITMAP	bitmapbits;
	mybitmap.GetBitmap(&bitmapbits);
	m_ButtonSize.cy=bitmapbits.bmHeight;
	m_ButtonSize.cx=bitmapbits.bmWidth/4;
	SetWindowPos( NULL, 0,0, m_ButtonSize.cx,m_ButtonSize.cy,SWP_NOMOVE   |SWP_NOOWNERZORDER   );
	return TRUE;
}


void CImageButton::OnMouseHover(WPARAM wparam, LPARAM lparam) 
{
	// TODO: Add your message handler code here and/or call default
	m_bOver=TRUE;
	//Invalidate();
	Invalidate(FALSE);	//±ô¹ÚÀÓ ¹æÁö
}


LRESULT CImageButton::OnMouseLeave(WPARAM wparam, LPARAM lparam)
{
	m_bTracking = FALSE;
	m_bOver=FALSE;
	//Invalidate();
	Invalidate(FALSE);	//±ô¹ÚÀÓ ¹æÁö
	return 0;
}

void CImageButton::OnMouseMove(UINT nFlags, CPoint point) 
{
	//	TODO: Add your message handler code here and/or call default
	
	if (!m_bTracking)
	{
		TRACKMOUSEEVENT tme;
		tme.cbSize = sizeof(tme);
		tme.hwndTrack = m_hWnd;
		tme.dwFlags = TME_LEAVE|TME_HOVER;
		tme.dwHoverTime = 1;
		m_bTracking = _TrackMouseEvent(&tme);
	}
	RelayEvent(WM_MOUSEMOVE,(WPARAM)nFlags,MAKELPARAM(LOWORD(point.x),LOWORD(point.y)));

	CBitmapButton::OnMouseMove(nFlags, point);
}

void CImageButton::SetToolTipText(CString s)
{
	if(m_tooltip.m_hWnd==NULL){
		if(m_tooltip.Create(this))	//first assignment
			if(m_tooltip.AddTool(this, (LPCTSTR)s))
				m_tooltip.Activate(1);
	} else {
		m_tooltip.UpdateTipText((LPCTSTR)s,this);
	}
}

void CImageButton::RelayEvent(UINT message, WPARAM wParam, LPARAM lParam)
{
	// This function will create a MSG structure, fill it in a pass it to
	// the ToolTip control, m_ttip.  Note that we ensure the point is in window
	// coordinates (relative to the control's window).
	if(NULL != m_tooltip.m_hWnd){
		MSG msg;
		msg.hwnd = m_hWnd;
		msg.message = message;
		msg.wParam = wParam;
		msg.lParam = lParam;
		msg.time = 0;
		msg.pt.x = LOWORD(lParam);
		msg.pt.y = HIWORD(lParam);
		
		m_tooltip.RelayEvent(&msg);
	}
}
// SubBtnMask.cpp : implementation file
//

#include "stdafx.h"
#include "aceaccess.h"
#include "SubBtnMask.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSubBtnMask

CSubBtnMask::CSubBtnMask()
{
	fEnable = false;
	fSelect = false;
	ctrl_class = 0;
	ctrl_id = 0;

	clrEnableText = RGB(0, 0, 0);
	clrEnableBkgrd = RGB(255, 255, 255);
	clrEnableRound = RGB(0, 0, 0);

	clrDisableText = RGB(128, 128, 128);
	clrDisableBkgrd = RGB(225, 225, 225);
	clrDisableRound = RGB(192, 192, 192);

	clrSelectRound = RGB(255, 0, 0);
}

CSubBtnMask::~CSubBtnMask()
{
}


BEGIN_MESSAGE_MAP(CSubBtnMask, CButton)
	//{{AFX_MSG_MAP(CSubBtnMask)
	ON_WM_MOUSEMOVE()
	ON_WM_LBUTTONDOWN()
	ON_WM_PAINT()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSubBtnMask message handlers

void CSubBtnMask::OnLButtonDown(UINT nFlags, CPoint point) 
{
	if(fEnable) GetParent()->SendMessage(UM_CLICK_DOWN, ctrl_class, ctrl_id); // Enable
	else GetParent()->SendMessage(UM_CLICK_DOWN, ctrl_class, -1); // Disable
	
	CButton::OnLButtonDown(nFlags, point);
}

void CSubBtnMask::OnMouseMove(UINT nFlags, CPoint point) 
{
}

void CSubBtnMask::OnPaint() 
{
	CPaintDC dc(this); // device context for painting

	CString	str;
	GetWindowText(str);
	RECT	rc;
	GetClientRect(&rc);
	dc.SetBkMode(TRANSPARENT);
	CBrush	br;
	CPen	pen;

	if(fEnable)
	{
		br.CreateSolidBrush(clrEnableBkgrd);
		dc.FillRect(&rc, &br);
		if(fSelect)
		{
			pen.CreatePen(PS_SOLID, 1, clrSelectRound);
			dc.SelectObject(&pen);

			for(int i=0; i<2; i++)
			{
				dc.MoveTo(rc.left+i, rc.top+i);
				dc.LineTo(rc.right-1-i, rc.top+i);
				dc.LineTo(rc.right-1-i, rc.bottom-1-i);
				dc.LineTo(rc.left+i, rc.bottom-1-i);
				dc.LineTo(rc.left+i, rc.top+i);
			}
		}
		else
		{
			pen.CreatePen(PS_SOLID, 1, clrEnableRound);
			dc.SelectObject(&pen);
			dc.MoveTo(rc.left, rc.top);
			dc.LineTo(rc.right-1, rc.top);
			dc.LineTo(rc.right-1, rc.bottom-1);
			dc.LineTo(rc.left, rc.bottom-1);
			dc.LineTo(rc.left, rc.top);
		}
	}
	else // Disable
	{
		br.CreateSolidBrush(clrDisableBkgrd);
		dc.FillRect(&rc, &br);
		pen.CreatePen(PS_SOLID, 1, clrDisableRound);
		dc.SelectObject(&pen);
		dc.MoveTo(rc.left, rc.top);
		dc.LineTo(rc.right-1, rc.top);
		dc.LineTo(rc.right-1, rc.bottom-1);
		dc.LineTo(rc.left, rc.bottom-1);
		dc.LineTo(rc.left, rc.top);
	}
	dc.DrawText(str, &rc, DT_CENTER | DT_SINGLELINE | DT_VCENTER);
	br.DeleteObject();
	pen.DeleteObject();

}


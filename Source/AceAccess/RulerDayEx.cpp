// RulerDay.cpp : implementation file
//

#include "stdafx.h"
//#include "fpmgr.h"
#include "RulerDayEx.h"
//#include "PreDef.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRulerDayEx

CRulerDayEx::CRulerDayEx()
{
	m_logbrush.lbStyle = BS_SOLID;
    m_logbrush.lbColor = GetSysColor(COLOR_3DFACE); //BUTTONCOLOR; 
    m_logbrush.lbHatch = HS_HORIZONTAL;
	m_pSchedule = NULL;
	m_tickdown = true;
	m_ProcType = 0;
}

CRulerDayEx::~CRulerDayEx()
{
}


BEGIN_MESSAGE_MAP(CRulerDayEx, CProgressCtrl)
	//{{AFX_MSG_MAP(CRulerDayEx)
	ON_WM_PAINT()
	ON_WM_LBUTTONDOWN()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CRulerDayEx message handlers

void CRulerDayEx::OnPaint() 
{
	if(m_pSchedule == NULL) return;
		
	CPaintDC dc(this);
    CRect rcClient;
    GetClientRect(&rcClient);

	int width = rcClient.Width();

    dc.DPtoLP(&rcClient);    

    CBrush brush;
    brush.CreateBrushIndirect(&m_logbrush);
    CBrush* pOldBrush = (CBrush*)dc.SelectObject(&m_logbrush);

	//Clear
	dc.FillRect(&rcClient, &brush);
	dc.Draw3dRect(&rcClient, ::GetSysColor(COLOR_3DHILIGHT), ::GetSysColor(COLOR_3DSHADOW));

	int TotalMinute; // 시분을 모두 분으로만 처리(0 - 1440)

    CRect rcWrite;
	int i;
	int MaxSlier = m_ProcType == 1 ? 6 : 12;
	for(i=0; i < MaxSlier; i++)
	{
		if(m_pSchedule[i*5] == 0x01)
		{
			TotalMinute = m_pSchedule[i*5+1] * 60 + m_pSchedule[i*5+2];
			rcWrite.left = (width * TotalMinute) / 1440;
			rcWrite.top = rcClient.top;

			TotalMinute = m_pSchedule[i*5+3] * 60 + m_pSchedule[i*5+4];
			rcWrite.right = (width * TotalMinute) / 1440;
			rcWrite.bottom = rcClient.bottom;
			if(m_ProcType == 1)
			{
				if(i < 3)
					dc.FillSolidRect(rcWrite, RGB(255,0,128));	//Red
				else
					dc.FillSolidRect(rcWrite, RGB(0,128,255));  //Blue
			}
			else
			{
				dc.FillSolidRect(rcWrite, RGB(0,128,255));  //Blue
			}
			
		}
	}

	DrawTicks(&dc);

	dc.SelectObject(pOldBrush);
}

void CRulerDayEx::DrawTicks(CDC* pDC)
{
    CRect rcClient;
    GetClientRect(&rcClient);
    pDC->DPtoLP(&rcClient);

	CPen aPen;
	LOGPEN	lp;
//    if(m_bCaptured)
//        m_penColor = RGB(128,128,128);

    aPen.CreatePen(PS_SOLID, 1, RGB(0,0,0));
	aPen.GetLogPen(&lp);

	int width = rcClient.Width()-lp.lopnWidth.x; // 24표시위해

    CPen* pOldPen = pDC->SelectObject(&aPen);
    // draw big ticks 
    int tick=rcClient.Width()/24;
    int SmallHeight = rcClient.Height()/3;
    int BigHeight = rcClient.Height()/2;
	
	int xPos;
	for(int i = 0; i <= 24; i++)
	{
		xPos = (i*width)/24;
		if(m_tickdown)
		{
			pDC->MoveTo(xPos, rcClient.bottom);
			if((i/3*3) == i) // 3배수마다
				pDC->LineTo(xPos, rcClient.bottom-BigHeight);
			else
				pDC->LineTo(xPos, rcClient.bottom-SmallHeight);

		}
		else
		{
			pDC->MoveTo(xPos, rcClient.top);
			if((i/3*3) == i) // 3배수마다
				pDC->LineTo(xPos, rcClient.top+BigHeight);
			else
				pDC->LineTo(xPos, rcClient.top+SmallHeight);
		}
	}
    pDC->SelectObject(pOldPen);

}

void CRulerDayEx::OnLButtonDown(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	GetParent()->SendMessage( WM_SELECT_SLIDER, (WPARAM)NULL, (LPARAM)m_nIndex);

	CProgressCtrl::OnLButtonDown(nFlags, point);
}

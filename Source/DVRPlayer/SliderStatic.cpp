// SaveStatic.cpp : implementation file
//

#include "stdafx.h"
#include "resource.h"
#include "SliderStatic.h"



#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


#define	PIXELS_PER_HOUR		(SLIDER_W/24)

#define SECS_IN_DAY			(24*60*60)



/////////////////////////////////////////////////////////////////////////////
// CSliderStatic

CSliderStatic::CSliderStatic()
{
//	m_nNumItem = 0;
	m_bInit = FALSE;
	m_bLButtonDown = FALSE;
	m_nCurSec = 0;

	search = NULL;
	play = NULL;
}

CSliderStatic::~CSliderStatic()
{
}


BEGIN_MESSAGE_MAP(CSliderStatic, CStatic)
	//{{AFX_MSG_MAP(CSliderStatic)
	ON_WM_LBUTTONDOWN()
	ON_WM_LBUTTONUP()
	ON_WM_PAINT()
	ON_WM_DESTROY()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSliderStatic message handlers
int	 CSliderStatic::PosToSec(int nPos)
{
	int nSec;
	nSec = nPos*(60*60)/PIXELS_PER_HOUR;
	return nSec;
}


void CSliderStatic::OnLButtonDown(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	m_bLButtonDown = TRUE;

	SetCapture();

	SetCurSec(PosToSec(point.x));

	CStatic::OnLButtonDown(nFlags, point);
}

void CSliderStatic::OnLButtonUp(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	ReleaseCapture();
	SetCurSec(PosToSec(point.x));

	dra_play_pos(play, (double)m_nCurSec);

	CStatic::OnLButtonUp(nFlags, point);
	m_bLButtonDown = FALSE;
}

void CSliderStatic::OnDestroy() 
{
	CStatic::OnDestroy();
	
	// TODO: Add your message handler code here

	if (m_bInit)
	{
		m_dcSlider.DeleteDC();
		m_dcDisp.DeleteDC();

		m_bInit = FALSE;
	}
}

void CSliderStatic::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	// TODO: Add your message handler code here

	if (!m_bInit)
	{
		m_dcSlider.CreateCompatibleDC( &dc );
		m_dcDisp.CreateCompatibleDC( &dc );

		CBitmap bmp;
		bmp.LoadBitmap( IDB_SEARCH_SLIDER_BG );
		m_dcDisp.SelectObject(&bmp);

		m_bInit = TRUE;
	}

	// 실제로 그리기..
	dc.BitBlt( 0, 0, SLIDER_W, SLIDER_H, &m_dcDisp, 0, 0, SRCCOPY );

	TRACE("CSliderStatic::OnPaint..\n");

	// Do not call CStatic::OnPaint() for painting messages
}
// used
/***************************************************************************************
 그리는 함수들.. 
 ***************************************************************************************/
void CSliderStatic::DrawRei()
{

	CBitmap bmp;
	bmp.LoadBitmap( IDB_SEARCH_SLIDER_BG );
	m_dcSlider.SelectObject(&bmp);


	for (int hour=0; hour<24; hour++)
	{

		int d1 = 0;
		int e1 = 0;

		char bRec[60];
		char bEvent[60];

		memset(bRec, 0, sizeof(char)*60);
		memset(bEvent, 0, sizeof(char)*60);
		if (dra_search_get_rei_hour(search, hour, -1, bRec, bEvent)  != 0)
			break;

		for (int px=0; px<PIXELS_PER_HOUR; px++)
		{
			int sx = px * 60 / PIXELS_PER_HOUR;
			d1 = bRec[sx];
			e1 = bEvent[sx];
			if (sx < 59)
			{
				d1 |= bRec[sx+1];
				e1 |= bEvent[sx+1];
			}

			if (d1)
			{
				RECT rc;
				SetRect(&rc, 
					hour*PIXELS_PER_HOUR+px, 2,
					hour*PIXELS_PER_HOUR+px+1, 8);
				m_dcSlider.FillSolidRect(&rc, RGB(0, 0, 255));
			}
			if (e1)
			{
				RECT rc;
				SetRect(&rc, 
					hour*PIXELS_PER_HOUR+px, 5,
					hour*PIXELS_PER_HOUR+px+1, 8);
				m_dcSlider.FillSolidRect(&rc, RGB(255, 0, 0));
			}
		}
	}

	SetCurSec(m_nCurSec);
}




void CSliderStatic::SetCurSec(int nCurSec)
{
	if (nCurSec < 0)
		nCurSec = 0;
	if (nCurSec >= SECS_IN_DAY)
		nCurSec = SECS_IN_DAY - 1;
	m_nCurSec = nCurSec;

//	TRACE("CSliderStatic::SetCurSec.. nCurSec:%d\n", nCurSec);

	if (m_bInit)
	{
		int	 nPos = 0;
		nPos = m_nCurSec*PIXELS_PER_HOUR/(60*60);

		m_dcDisp.BitBlt(0, 0, SLIDER_W, SLIDER_H, &m_dcSlider, 0, 0, SRCCOPY);
		RECT	rc;
		SetRect(&rc, nPos-1, 0, nPos+1, SLIDER_H-2);
		m_dcDisp.FillSolidRect(&rc, RGB(0, 255, 0));
		CWindowDC dc(this);
		dc.BitBlt( 0, 0, SLIDER_W, SLIDER_H, &m_dcDisp, 0, 0, SRCCOPY );
	}
}

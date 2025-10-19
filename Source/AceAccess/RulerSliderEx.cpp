#include "stdafx.h"
#include "RulerSliderEx.h"
#include "PreDef.h"
#include "../Common/UDBClient/UDBClient.h"
#include "Util.h"


#define SPLITSIZE		2
#define DEFAULT_ZONE	30

IMPLEMENT_DYNAMIC(CRulerSliderEx, CProgressCtrl)


BEGIN_MESSAGE_MAP(CRulerSliderEx, CProgressCtrl)
    //{{AFX_MSG_MAP(CRulerSliderEx)
    ON_WM_LBUTTONDOWN()
    ON_WM_LBUTTONUP()
    ON_WM_MOUSEMOVE()
    ON_WM_PAINT()
    ON_WM_ERASEBKGND()
    ON_WM_SIZE()
	ON_WM_RBUTTONDOWN()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

CRulerSliderEx::CRulerSliderEx()
{
    Init();
	m_MaxSlider = MAX_SLIDER;
}

CRulerSliderEx::~CRulerSliderEx()
{
}

void CRulerSliderEx::SetTick(BOOL tick = TRUE, COLORREF solidColor = RGB(255,255,255))
{
	m_tickdown = tick;
	m_solidColor = solidColor;
}

void CRulerSliderEx::Init()
{
	m_count = 0;
	m_select = 0;
	
    m_logbrush.lbStyle = BS_SOLID;
    m_logbrush.lbColor = BUTTONCOLOR;//GetSysColor(COLOR_3DFACE); //BUTTONCOLOR; 
    m_logbrush.lbHatch = HS_HORIZONTAL;
    
	for(int i=0;i<MAX_SLIDER;i++)
	{
		m_slider[i].bCaptured = FALSE;
		m_slider[i].bRightSlider = FALSE;
		m_slider[i].bLeftSlider = FALSE;
		memset(&m_slider[i], 0, sizeof(SLIDER_EX));
    }
	
	
	m_penColor = ::GetSysColor(COLOR_WINDOWTEXT);
}

int CRulerSliderEx::GetLeftPos()
{
	if (!IsWindow(m_hWnd))
		return 0;

	return m_slider[m_select].ptLeftPos.x;
}

int CRulerSliderEx::GetRightPos()
{
	if (!IsWindow(m_hWnd))
		return 0;

	CRect rect;
	GetClientRect(rect);
	return rect.right - m_slider[m_select].ptRightPos.x;
}


void CRulerSliderEx::OnLButtonDown(UINT nFlags, CPoint point)
{
    CRect rcClient;
    GetClientRect(&rcClient);
    CDC* pDC = GetDC();
    pDC->DPtoLP(&point);

    if((point.x >= m_slider[m_select].ptRightPos.x-SPLITSIZE && point.x <= m_slider[m_select].ptRightPos.x+SPLITSIZE && m_slider[m_select].ptRightPos.x > 0))
    {
        SetCapture();
		m_slider[m_select].bCaptured = TRUE;

		SetCursor(LoadCursor(NULL, IDC_SIZEWE));
        m_slider[m_select].bRightSlider = TRUE;
	}
    else if((point.x >= m_slider[m_select].ptLeftPos.x-SPLITSIZE && point.x <= m_slider[m_select].ptLeftPos.x+SPLITSIZE && m_slider[m_select].ptRightPos.x > 0))
    {
        SetCapture();
		m_slider[m_select].bCaptured = TRUE;

		SetCursor(LoadCursor(NULL, IDC_SIZEWE));
        m_slider[m_select].bLeftSlider = TRUE;
	}
	else 
	{
		OnRButtonDown(nFlags, point);
	}
    
	ReleaseDC(pDC);

	CProgressCtrl::OnLButtonDown(nFlags, point);
}

void CRulerSliderEx::OnLButtonUp(UINT nFlags, CPoint point)
{
    if(m_slider[m_select].bCaptured)
    {
        m_slider[m_select].bCaptured = FALSE;
        m_slider[m_select].bRightSlider = FALSE;
        m_slider[m_select].bLeftSlider = FALSE;
        m_penColor = ::GetSysColor(COLOR_WINDOWTEXT);
        Invalidate(TRUE);
        ReleaseCapture();

		GetParent()->SendMessage( WM_CHANGE_SLIDER, (WPARAM)NULL, (LPARAM)m_tickdown);
    }

	CProgressCtrl::OnLButtonUp(nFlags, point);
}

void CRulerSliderEx::OnMouseMove(UINT nFlags, CPoint point)
{
    CDC* pDC = GetDC();
    
	if(m_slider[m_select].bCaptured && m_slider[m_select].ptLeftPos.x == m_slider[m_select].ptRightPos.x) 
		ClearSlider();

	if(m_slider[m_select].bCaptured)
    {
        CRect rcClient;
        GetClientRect(&rcClient);
        pDC->DPtoLP(&rcClient);
        pDC->DPtoLP(&point);
		
		if(m_slider[m_select].bLeftSlider && point.x <= m_slider[m_select].ptRightPos.x)
		{
			// <-- Left slider
			int nRange = rcClient.left;
			if(m_otherinfo.pCount)
			{
				for(int i=0; i<*(m_otherinfo.pCount);i++)	// 다른 
				{
					if(m_otherinfo.pSlider[i]->ptRightPos.x <= m_slider[m_select].ptLeftPos.x) 
						nRange = m_otherinfo.pSlider[i]->ptRightPos.x;
					else
						break;
				}
			}
			
			if(m_select == 0)		// 첫번째 
			{
				if(point.x >= rcClient.left && point.x >= nRange)
				{
					m_slider[m_select].ptLeftPos = point;
				}
			}
			else					// 중간
			{
				if(point.x > m_slider[m_select-1].ptRightPos.x && point.x >= nRange) 
				{
					m_slider[m_select].ptLeftPos = point;
				}
			}
		}

		if(m_slider[m_select].bRightSlider && point.x >= m_slider[m_select].ptLeftPos.x)
		{
			// Right slider -->
			//int nRange = rcClient.right - 1;	//288
			int nRange = rcClient.right;
			if(m_otherinfo.pCount)
			{
				for(int i = *(m_otherinfo.pCount); i>0; i--)
				{
					if(m_otherinfo.pSlider[i-1]->ptLeftPos.x >= m_slider[m_select].ptRightPos.x) 
						nRange = m_otherinfo.pSlider[i-1]->ptLeftPos.x;
					else
						break;
				}
			}
			
			if(m_select == m_count-1)   // 마지막
			{
				if(point.x <= rcClient.right && point.x <= nRange)
				{
					m_slider[m_select].ptRightPos = point;
				}
				
			}
			else						// 중간
			{
				if(point.x <= m_slider[m_select+1].ptLeftPos.x && point.x <= nRange)
				{
					m_slider[m_select].ptRightPos = point;
				}
			}
		}
		
        //only invalidate if mouse drag something
        if(m_slider[m_select].bRightSlider || m_slider[m_select].bLeftSlider)
            Invalidate(TRUE);

		GetParent()->SendMessage(WM_CHANGE_SLIDER, (WPARAM)1, (LPARAM)m_tickdown);
		//TRACE("Right: %d, Left: %d\n", GetRightPos(), GetLeftPos());
    }

	// 마우스 커서 바꾸기
	SetCursor(LoadCursor(NULL, IDC_ARROW));
    
	for(int i=0; i<m_count; i++)
	{
		if((point.x >= m_slider[i].ptRightPos.x-SPLITSIZE && point.x <= m_slider[i].ptRightPos.x+SPLITSIZE)||
        (point.x >= m_slider[i].ptLeftPos.x-SPLITSIZE && point.x <= m_slider[i].ptLeftPos.x+SPLITSIZE))
		{
			SetCursor(LoadCursor(NULL, IDC_SIZEWE));
			m_select = i;
			break;
		}
	}

    ReleaseDC(pDC);
}

void CRulerSliderEx::ClearSlider()
{
//	SetCursor(LoadCursor(NULL, IDC_ARROW));
	ReleaseCapture();
	m_slider[m_select].bCaptured = FALSE;
	
	for(int i = m_select; i < m_count-1; i++)
	{
		m_slider[i] = m_slider[i+1];
	}

	ZeroMemory(&m_slider[m_count-1], sizeof(SLIDER_EX));
	m_count--;
	
	GetParent()->SendMessage( WM_CHANGE_SLIDER, (WPARAM)NULL, (LPARAM)m_tickdown);
}

void CRulerSliderEx::OnPaint()
{
    CPaintDC dc(this);
    CRect rcClient;
    GetClientRect(&rcClient);
    dc.DPtoLP(&rcClient);    

    CBrush brush;
    brush.CreateBrushIndirect(&m_logbrush);
    CBrush* pOldBrush = (CBrush*)dc.SelectObject(&m_logbrush);

	//Clear
	dc.FillRect(&rcClient, &brush);
//    dc.Draw3dRect(&rcClient, BORDER1, BORDER2);
	dc.Draw3dRect(&rcClient, ::GetSysColor(COLOR_3DHILIGHT), ::GetSysColor(COLOR_3DSHADOW));

    CRect rcWrite;
	
	for(int i=0; i<m_count; i++)
	{
		rcWrite.left = m_slider[i].ptLeftPos.x;
		rcWrite.top = rcClient.top;
		rcWrite.right = m_slider[i].ptRightPos.x;
		rcWrite.bottom = rcClient.bottom;
		dc.FillSolidRect(rcWrite, m_solidColor);//::GetSysColor(COLOR_WINDOW));
    
	}
	
    //draw big and small ticks
    DrawTicks(&dc);
/*
    TEXTMETRIC tm;
    dc.GetTextMetrics(&tm);
    
    CFont hFont;
    hFont.CreateFont(12, 0, 000, 000, FW_NORMAL, 0, 0, 0, ANSI_CHARSET, 
        OUT_TT_PRECIS, CLIP_TT_ALWAYS, PROOF_QUALITY, VARIABLE_PITCH|FF_ROMAN, "Times New Roman");
    CFont* pOldFont= dc.SelectObject(&hFont);
    
    int x;
    CString str;
    CSize size = dc.GetTextExtent(str);
    //draw arrow and text inicating number of ticks passed by
    if(m_bRightSlider)
    {
        dc.MoveTo(rcClient.right, rcClient.Height()/2);
        dc.LineTo(m_rcRightSlider.left, rcClient.Height()/2); 
        //dc.SetBkMode(TRANSPARENT);
        str.Format("%d", rcClient.right - m_rcRightSlider.left);
        if(size.cx < m_rcRightSlider.Width())
            x = m_rcRightSlider.left+((m_rcRightSlider.Width()-4)/2) - 2;
        else
            x = rcClient.right+4;
            dc.TextOut(x , rcClient.Height()/2-6, str); 
    }
    if(m_bLeftSlider)
    {
        dc.MoveTo(rcClient.left, rcClient.Height()/2);
        dc.LineTo(m_rcLeftSlider.right, rcClient.Height()/2);
        //dc.SetBkMode(TRANSPARENT);
        str.Format("%d", m_rcLeftSlider.right - rcClient.left);
        if(size.cx < m_rcLeftSlider.Width())
            x = (m_rcLeftSlider.Width()-4)/2 - 2;
        else
            x = rcClient.left - size.cx;
            dc.TextOut(x, rcClient.Height()/2-6, str); 
    }
*/
//    dc.SelectObject(pOldFont);
    dc.SelectObject(pOldBrush);

}

BOOL CRulerSliderEx::Create(DWORD dwStyle, const RECT& rect, CWnd* pParentWnd, UINT nID) 
{
//	Init(rect);
    return CProgressCtrl::Create(dwStyle, rect, pParentWnd, nID);
}

void CRulerSliderEx::OnSize(UINT nType, int cx, int cy) 
{
    CProgressCtrl::OnSize(nType, cx, cy);

//	Init(CRect(0,0,cx,0));
}

void CRulerSliderEx::DrawTicks(CDC* pDC)
{
    CRect rcClient;
    GetClientRect(&rcClient);
    pDC->DPtoLP(&rcClient);

	CPen aPen;
	LOGPEN	lp;
//    if(m_bCaptured)
//        m_penColor = RGB(128,128,128);

    aPen.CreatePen(PS_SOLID, 1, m_penColor);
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

BOOL CRulerSliderEx::OnEraseBkgnd(CDC* pDC) 
{
    return TRUE;
}


void CRulerSliderEx::PreSubclassWindow() 
{
	if (IsWindow(m_hWnd))
	{
		CRect rect;
		GetClientRect(rect);
//		Init(rect);
	}

	CProgressCtrl::PreSubclassWindow();
}

void CRulerSliderEx::OnRButtonDown(UINT nFlags, CPoint point) 
{
	
	// TODO: Add your message handler code here and/or call default
	int i,j;
	SLIDER_EX tempslider;
	CRect rect;
	GetClientRect(rect);
		
	// 현재 설정된 구간은 안됨
	/*
	for(i=0; i < m_count; i++)
	{
		if(point.x >= m_slider[i].ptLeftPos.x - 11 && point.x <= m_slider[i].ptRightPos.x)
		{
			return;
		}
	}
	
	if(m_otherinfo.pCount)
	{
		for(i=0; i < *(m_otherinfo.pCount); i++)
		{
			if(point.x >= m_otherinfo.pSlider[i]->ptLeftPos.x - 11 && point.x <= m_otherinfo.pSlider[i]->ptRightPos.x)
			{
				if(point.x != 0 && m_otherinfo.pSlider[i]->ptLeftPos.x != 0 && m_otherinfo.pSlider[i]->ptRightPos.x != 0)
					return;
			}
		}
	}
	*/
	for(i=0; i < m_count; i++)
	{
		if(point.x >= m_slider[i].ptLeftPos.x && point.x <= m_slider[i].ptRightPos.x)
		{
			return;
		}
	}
	
	if(m_otherinfo.pCount)
	{
		for(i=0; i < *(m_otherinfo.pCount); i++)
		{
			if(point.x >= m_otherinfo.pSlider[i]->ptLeftPos.x && point.x <= m_otherinfo.pSlider[i]->ptRightPos.x)
			{
				return;
			}
		}
	}

	// 새 슬라이드 생성
	if(m_count >= m_MaxSlider) return;
	
	m_slider[m_count].ptRightPos.x = point.x + DEFAULT_ZONE; // 한시간 (12 point)
    m_slider[m_count].ptLeftPos.x = point.x;

	// 순서대로 자리바꿈
	for(i = 0; i < m_count; i++)
	{
		for(j=i+1; j <= m_count; j++)
		{
			if(m_slider[i].ptLeftPos.x > m_slider[j].ptLeftPos.x)
			{
				tempslider = m_slider[j];
				m_slider[j] = m_slider[i];
				m_slider[i] = tempslider;
			}
		}
	}
	
	m_count++;
	Invalidate(TRUE);

	GetParent()->SendMessage( WM_CHANGE_SLIDER, (WPARAM)NULL, (LPARAM)m_tickdown);
}

void CRulerSliderEx::SetPos(BYTE *schedule)
{
	CRect rect;
	GetClientRect(&rect);
	int width = rect.Width();

	int mm; // 시분을 모두 분으로만 처리(0 - 1440)
	int i;
	int pos = 0;
	int nTotalMinute = 0;

	m_count = 0;
	m_select = 0;

	for(i=0; i<m_MaxSlider; i++)
	{
		if(schedule[i*5] == 0x01)
		{
			mm = schedule[i*5+1] * 60 + schedule[i*5+2];
			pos = (width * mm) / 1440;
			nTotalMinute = min((pos*1440) / width, 1440);

			if (mm != CorrectMinute(nTotalMinute))
			{
				pos++;
			}

			m_slider[m_count].ptLeftPos.x = pos;
			//m_slider[m_count].ptLeftPos.x = (width * mm) / 288;
			
			mm = schedule[i*5+3] * 60 + schedule[i*5+4];
			pos = (width * mm) / 1440;
			nTotalMinute = min((pos*1440) / width, 1440);
			if (mm != CorrectMinute(nTotalMinute))
			{
				pos++;
			}
			m_slider[m_count].ptRightPos.x = pos;
			//m_slider[m_count].ptRightPos.x = (width * mm) / 288;
			
			m_count++;
		}
	}
	
	GetParent()->SendMessage( WM_CHANGE_SLIDER, (WPARAM)NULL, (LPARAM)m_tickdown);
}

void CRulerSliderEx::SetPosMinute(BYTE *schedule)
{
	CRect rect;
	GetClientRect(&rect);
	int width = rect.Width();

	int mm; 
	int i;
	int pos = 0;
	int nTotalMinute = 0;

	m_count = 0;
	m_select = 0;

	for(i=0; i<m_MaxSlider; i++)
	{
		if(schedule[i*3] == 0x01)
		{
			mm = schedule[i*3+1];	// * 60 + schedule[i*5+2];
			pos = (width * mm) / 60;
			nTotalMinute = min((pos*60) / width, 60);

		//	if (mm != CorrectMinute(nTotalMinute))
		//	{
		//		pos++;
		//	}

			m_slider[m_count].ptLeftPos.x = pos;
			//m_slider[m_count].ptLeftPos.x = (width * mm) / 288;
			
			mm = schedule[i*3+2];	// * 60 + schedule[i*5+4];
			pos = (width * mm) / 60;
			nTotalMinute = min((pos*60) / width, 60);
		//	if (mm != CorrectMinute(nTotalMinute))
		//	{
		//		pos++;
		//	}
			m_slider[m_count].ptRightPos.x = pos;
			//m_slider[m_count].ptRightPos.x = (width * mm) / 288;
			
			m_count++;
		}
	}	
	
//	GetParent()->SendMessage( WM_CHANGE_SLIDER, (WPARAM)NULL, (LPARAM)m_tickdown);
}


int CRulerSliderEx::CorrectMinute(int nTotalMinute)
{
	int hour = 0;
	int minute = 0;
	int Unit = 5;
	if(nTotalMinute >= 1437) nTotalMinute = 1440;
	
	hour = (nTotalMinute/60); // Hour
	minute = (nTotalMinute-(hour*60));
	float fMinute = ((float)minute) / Unit;
	minute = (int)(fMinute+0.5) * Unit;
	if(minute == 60) 
	{
		if(hour != 23) hour++;
		minute = 0;
	}
	return hour*60 + minute; // 분

}

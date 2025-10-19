// BarWnd.cpp : implementation file
//

#include "stdafx.h"
//#include "test.h"
#include "RectBar.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CRectBar

IMPLEMENT_DYNAMIC(CRectBar, CProgressCtrl)

BEGIN_MESSAGE_MAP(CRectBar, CProgressCtrl)
	//{{AFX_MSG_MAP(CRectBar)
	ON_WM_LBUTTONDOWN()
	ON_WM_PAINT()
	ON_WM_SIZE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()


/////////////////////////////////////////////////////////////////////////////
// CRectBar message handlers
CRectBar::CRectBar()
{
	m_tickWidth = 0;
	m_tickHeight = 0;		// 각 셀의 넓이와 높이
	m_tickCol = 0;
	m_tickRow = 0;			// 열과 행의 개수
	m_xTick = -1;
	m_yTick = -1;
	m_nSchCount = 0;

	m_bTickEnable = FALSE;
	m_bResizieEnable = FALSE;		// 컨트롤 크기 자동 조절

	memset(m_tickSch, 0, sizeof(m_tickSch));

    m_logBrush.lbStyle = BS_SOLID;
    m_logBrush.lbColor = GetSysColor(COLOR_3DFACE); //BUTTONCOLOR; 
    m_logBrush.lbHatch = HS_VERTICAL;//HS_HORIZONTAL;

    m_schBrush.lbStyle = BS_SOLID;
    m_schBrush.lbColor = RGB(92,209,229);//GetSysColor(COLOR_3DFACE); //BUTTONCOLOR; 
    m_schBrush.lbHatch = HS_VERTICAL;//HS_HORIZONTAL;


    m_focusBrush.lbStyle = BS_SOLID;
    m_focusBrush.lbColor = RGB(255,167,167);//GetSysColor(COLOR_3DFACE); //BUTTONCOLOR; 
    m_focusBrush.lbHatch = HS_VERTICAL;//HS_HORIZONTAL;

}

CRectBar::~CRectBar()
{
}


/*
int CRectBar::OnCreate(LPCREATESTRUCT lpCreateStruct) 
{
	if (CProgressCtrl::OnCreate(lpCreateStruct) == -1)
		return -1;
	
	// TODO: Add your specialized creation code here
	
	return 0;
}
*/


BOOL CRectBar::Create(DWORD dwStyle, const RECT& rect, CWnd* pParentWnd, UINT nID) 
{
//	Init(rect);
    return CProgressCtrl::Create(dwStyle, rect, pParentWnd, nID);
}

void CRectBar::OnSize(UINT nType, int cx, int cy) 
{
    CProgressCtrl::OnSize(nType, cx, cy);

//	Init(CRect(0,0,cx,0));
}

void CRectBar::PreSubclassWindow() 
{
	if (IsWindow(m_hWnd))
	{
		CRect rect;
		GetClientRect(rect);
//		Init(rect);
	}

	CProgressCtrl::PreSubclassWindow();
}

void CRectBar::OnPaint() 
{
	CPaintDC dc(this); // device context for painting
	
	// TODO: Add your message handler code here
	/*
    CRect rcClient;
    GetClientRect(&rcClient);
    dc.DPtoLP(&rcClient);

	CBrush brush;
    brush.CreateBrushIndirect(&m_logBrush);
    CBrush* pOldBrush = (CBrush*)dc.SelectObject(&m_logBrush);

	int x1, y1, x2, y2;
	
	for(int i = 0; i < m_tickRow; i ++)
	{
		for(int j = 0; j < m_tickCol; j ++)
		{
			x1 = j*m_tickWidth;
			y1 = i*m_tickHeight;
			x2 = x1+m_tickWidth+ (m_bResizieEnable ? m_gabWidth : 0);
			y2 = y1+m_tickHeight+ (m_bResizieEnable ? m_gabHeight : -13);

			rcClient.SetRect(x1, y1, x2, y2);
			dc.SelectObject(&brush);
			dc.Rectangle(rcClient);
			brush.DeleteObject();
		}
	}
	
	dc.SelectObject(pOldBrush);
	DrawTicks(&dc);
	ReleaseDC(&dc);
	*/

	DrawTicks(&dc);
	ReleaseDC(&dc);
	

	//Clear
	/*
	dc.FillRect(&rcClient, &brush);
	//dc.Draw3dRect(&rcClient, BORDER1, BORDER2);
	dc.Draw3dRect(&rcClient, ::GetSysColor(COLOR_3DHILIGHT), ::GetSysColor(COLOR_3DSHADOW));
	*/

    //CRect rcWrite;
	/*
	dc.Rectangle( rcClient );

	//가로선
	for (int i = 1; i < m_tickRow; i++)
	{
		dc.MoveTo( 0, m_tickHeight*i );
		dc.LineTo( m_tickWidth*m_tickCol, m_tickHeight*i );
	}
	//세로선
	for( i=0; i<m_tickCol; i++)
	{
		dc.MoveTo( m_tickWidth*i, 0 );
		dc.LineTo( m_tickWidth*i, m_tickHeight*m_tickCol );
    
	}
	*/


	// Do not call CWnd::OnPaint() for painting messages
}
BOOL CRectBar::SetTick(int nTickRow, int nTickCol, COLORREF* logRgb, COLORREF* schRgb, COLORREF* focusRgb, int nLeft, int nTop, int nWidth, int nHeight) 
{
//	CRect rcWindow; 
//	CRect rcClient;

	LOGPEN	lp;
	CPen aPen;
    aPen.CreatePen(PS_SOLID, 1, m_penColor);
	aPen.GetLogPen(&lp);

	GetWindowRect(&m_rcWindow);
	GetClientRect(&m_rcClient);

	// 원본 Rect을 저장한다.
	m_rcOriginal.CopyRect(&m_rcWindow);
	
	m_tickCol = nTickCol;
	m_tickRow = nTickRow;

	//int xx, yy;
	//xx = (float)rcClient.Width() / (float)nTickCol + 0.5;
	//yy = rcClient.Height() / nTickRow;

	m_tickWidth = 0;
	m_tickHeight = 0;
	m_gabWidth = 0;
	m_gabHeight = 0;

	//	m_tickWidth = (float)m_rcClient.Width() / (float)nTickCol;// + 0.5;
	//	m_tickHeight = (float)m_rcClient.Height() / (float)nTickRow;// + 0.5;
	m_tickWidth = nWidth / nTickCol;
	m_tickHeight = nHeight / nTickRow;
	m_gabWidth = lp.lopnWidth.x;
	m_gabHeight = lp.lopnWidth.x;

	if(logRgb) m_logBrush.lbColor = *logRgb;
	if(schRgb) m_schBrush.lbColor = *schRgb;
	if(focusRgb) m_focusBrush.lbColor = *focusRgb;

	int x, y, cx, cy;
//	x = m_rcWindow.left;
//	y = m_rcWindow.top;
	x = nLeft;
	y = nTop;
	cx = m_tickWidth * m_tickCol;// + m_gabWidth*4;
	cy = m_tickHeight * m_tickRow;// + m_gabHeight*4;

	if(m_bResizieEnable == TRUE)
	{
		cx += 3;
		SetWindowPos( NULL, x, y, cx, cy, SWP_NOZORDER | SWP_NOMOVE);
		GetWindowRect(&m_rcWindow);
		GetClientRect(&m_rcClient);
		m_tickHeight =m_rcClient.Height() / nTickRow;
	}

	return TRUE;
}

void CRectBar::DrawTicks(CDC* pDC)
{
    CRect rcClient;
	CBrush logBrush;

    logBrush.CreateBrushIndirect(&m_logBrush);
    CBrush* pOldBrush = (CBrush*)pDC->SelectObject(&m_logBrush);


	int x1, y1, x2, y2;
	CBrush brush;
	
	for(int i = 0; i < m_tickRow; i ++)
	{
		for(int j = 0; j < m_tickCol; j ++)
		{
			if(m_tickSch[i][j] == 1)
				brush.CreateBrushIndirect(&m_schBrush);
			else
				brush.CreateBrushIndirect(&m_logBrush);
			x1 = j*m_tickWidth;
			y1 = i*m_tickHeight;
			x2 = x1+m_tickWidth + 1;//(m_bResizieEnable ? m_gabWidth : 0);
			y2 = y1+m_tickHeight; //(m_bResizieEnable ? m_gabHeight : 0);

			rcClient.SetRect(x1, y1, x2, y2);
			pDC->SelectObject(&brush);
			pDC->Rectangle(rcClient);
			brush.DeleteObject();
		}
	}

	pDC->SelectObject( pOldBrush );
	logBrush.DeleteObject();
	
}

void CRectBar::OnLButtonDown(UINT nFlags, CPoint point) 
{
	// TODO: Add your message handler code here and/or call default
	CRect rcClient;
	rcClient.SetRect(0, 0, m_tickWidth*m_tickCol, m_tickHeight*m_tickRow);

	if(rcClient.PtInRect(point))
	{
		int xTick = point.x / m_tickWidth;
		int yTick = point.y / m_tickHeight;
		SetTickFocus(yTick, xTick, TRUE);
	}

	CWnd::OnLButtonDown(nFlags, point);
}


void CRectBar::SetTickEnable(BOOL bFlag)
{
	m_bTickEnable = bFlag;
}
void CRectBar::SetResizeEnable(BOOL bFlag)
{
	m_bResizieEnable = bFlag;
}

void CRectBar::Init()
{
	m_xTick = -1;
	m_yTick = -1;

	Invalidate(TRUE);
}

void CRectBar::GetTickPos(int nRow, int nCol, CRect* pRect)
{
//	CRect rc; 
//	GetWindowRect(&rc);

	pRect->top = m_rcWindow.top + nRow*m_tickHeight;
	pRect->bottom = pRect->top+m_tickHeight;//+m_gabHeight;
	pRect->left = m_rcWindow.left + nCol*m_tickWidth;
	pRect->right = pRect->left+m_tickWidth;//+m_gabWidth;
	
}

void CRectBar::GetTickFocus(int* nRow, int* nCol)
{
	*nCol = m_xTick;
	*nRow = m_yTick;
}

void CRectBar::SetTickFocus(int nRow, int nCol, BOOL bSendMessage)
{
	if(m_bTickEnable)
	{
		if(m_tickSch[nRow][nCol] == 0) return;
	}

	CDC* pDC = GetDC();
	
	int x1, y1, x2, y2;
	CBrush brush;
	CRect rcTick;

	// 이전 Tick을 삭제한다.
	if(m_tickSch[m_yTick][m_xTick] == 1)
		brush.CreateBrushIndirect(&m_schBrush);
	else
		brush.CreateBrushIndirect(&m_logBrush);

	x1 = m_xTick*m_tickWidth;
	y1 = m_yTick*m_tickHeight;
	x2 = x1+m_tickWidth+1;//+m_gabWidth;
	y2 = y1+m_tickHeight;//+m_gabHeight;

	rcTick.SetRect(x1, y1, x2, y2);
	pDC->SelectObject(&brush);
	pDC->Rectangle(rcTick);
	brush.DeleteObject();

	// 새로운 Tick을 그린다.
	brush.CreateBrushIndirect(&m_focusBrush);
	x1 = nCol*m_tickWidth;
	y1 = nRow*m_tickHeight;
	x2 = x1+m_tickWidth+1;//+m_gabWidth;
	y2 = y1+m_tickHeight;//+m_gabHeight;

	rcTick.SetRect(x1, y1, x2, y2);
	pDC->SelectObject(&brush);
	pDC->Rectangle(rcTick);
	brush.DeleteObject();
		
	m_xTick = nCol;
	m_yTick = nRow;
	CWnd* pParent = GetParent();
	//::SendMessage(pParent->m_hWnd, WM_LBUTTONCLICK_TICK, nRow, nCol);

	if(bSendMessage)
	{
		::SendMessage(pParent->m_hWnd, WM_LBUTTONCLICK_TICK, m_tickCol, nCol);
	}

	ReleaseDC(pDC);
}

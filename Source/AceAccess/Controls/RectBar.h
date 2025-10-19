#if !defined(AFX_BARWND_H__F0CD4129_7C63_49C0_B61B_B127D5DD594D__INCLUDED_)
#define AFX_BARWND_H__F0CD4129_7C63_49C0_B61B_B127D5DD594D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// BarWnd.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CRectBar window
#define MAX_TICK	128
#define WM_LBUTTONCLICK_TICK	WM_USER+100

/*
const COLORREF BACKCOLOR = RGB(255,255,255); //RGB(235,243,247); //RGB(243,251,221); 
const COLORREF BACKBTCOLOR = RGB(243,251,221); 
const COLORREF BUTTONCOLOR = RGB(231,247,187);
const COLORREF BORDER1 = RGB(150,198,23);
const COLORREF BORDER2 = RGB(185,233,61);
//const COLORREF BORDER21 = RGB(51,153,204);		// blue tone
//const COLORREF BORDER22 = RGB(148,200,248); 
const COLORREF BLACK = RGB(1, 1, 1);
const COLORREF DKGRAY = RGB(128, 128, 128);
const COLORREF FRAMETEXT = RGB(0,102,204); //RGB(0, 66, 132);
//const COLORREF FRAMETEXT2 = RGB(16,140,231);
const COLORREF FRAMEBORDER = RGB(51,153,204);
const COLORREF WHITE =   RGB(255,255,255);
const COLORREF LISTLINE = RGB(246,249,255);
const COLORREF LISTHOLSU = RGB(239, 239, 239);
*/

class CRectBar : public CProgressCtrl
{

	DECLARE_DYNAMIC(CRectBar)

// Construction
public:
	CRectBar();

	int m_nSchCount;

	BYTE m_tickSch[MAX_TICK][MAX_TICK];	// Tick schedule (1 or 0)
	LOGBRUSH m_schBrush;				// 스케쥴에 적용할 brush
	LOGBRUSH m_focusBrush;				// 현재 슬라이드 brush
	CRect m_rcOriginal;

	// Attributes
	
	BOOL SetTick(int nTickRow, int nTickCol, COLORREF* logRgb, COLORREF* schRgb, COLORREF* focusRgb, int nLeft, int nTop, int nWidth, int nHeight);
	void SetTickEnable(BOOL bFlag);		// 스케쥴 Tick 만 선택 가능하게 한다면 TRUE.
	void SetResizeEnable(BOOL bFlag);	// Control을 생성되는 Tick 개수 기준으로 Resizing
	void Init();
	void GetTickFocus(int* nRow, int* nCol);// 현재 Tick의 위치를 구한다.
	void SetTickFocus(int nRow, int nCol, BOOL bSendMessage = FALSE);	// Tick의 위치를 변경한다.
	void GetTickPos(int nRow, int nCol, CRect* pRect);		// Tick의 좌표를 구한다.
private:
    LOGBRUSH m_logBrush;
    COLORREF m_penColor;

	int m_tickWidth,  m_tickHeight;		// 각 셀의 넓이와 높이
	int m_tickCol,	m_tickRow;			// 열(MAX_TICK)과 행(고정=1)의 개수
	int m_xTick, m_yTick;				// 현재 슬라이드 위치
	int m_gabWidth, m_gabHeight;
	BOOL m_bTickEnable;					// 스케쥴링된 Tick만 선택 가능
	BOOL m_bResizieEnable;				// Control을 생성되는 Tick 개수 기준으로 Resizing

	void DrawTicks(CDC* pDC);

	CRect m_rcWindow;
	CRect m_rcClient;

	


// Attributes
public:

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRectBar)
    virtual BOOL Create(DWORD dwStyle, const RECT& rect, CWnd* pParentWnd, UINT nID);
	protected:
	virtual void PreSubclassWindow();
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CRectBar();

	// Generated message map functions
protected:
	//{{AFX_MSG(CRectBar)
//	afx_msg int OnCreate(LPCREATESTRUCT lpCreateStruct);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnPaint();
	afx_msg void OnSize(UINT nType, int cx, int cy);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_BARWND_H__F0CD4129_7C63_49C0_B61B_B127D5DD594D__INCLUDED_)

#if !defined(AFX_CHARTBOARD_H__7FBDAEFD_EF97_440B_A488_ECDCE7015D48__INCLUDED_)
#define AFX_CHARTBOARD_H__7FBDAEFD_EF97_440B_A488_ECDCE7015D48__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ChartBoard.h : header file
//
#define	WM_CHART_PAINT		WM_USER+301 // WP=CWnd, LP=&CPaintDC
#define	WM_CHART_RBUTTONUP	WM_USER+302 // WP=CWnd, LP=POINTS
#define	WM_CHART_LBUTTONDN	WM_USER+303 // WP=CWnd, LP=POINTS
#define	WM_CHART_MOUSEMOVE	WM_USER+304 // WP=CWnd, LP=POINTS
#define	WM_CHART_LBUTTONUP	WM_USER+305 // WP=CWnd, LP=POINTS
#define	WM_CHART_LBTNDBLCLK	WM_USER+306 // WP=CWnd, LP=POINTS
/////////////////////////////////////////////////////////////////////////////
// CChartBoard window

class CChartBoard : public CStatic
{
// Construction
public:
	CChartBoard();

// Attributes
public:
	CWnd*	m_pWndParent;
// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CChartBoard)
	protected:
	virtual void PreSubclassWindow();
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CChartBoard();

	// Generated message map functions
protected:
	//{{AFX_MSG(CChartBoard)
	afx_msg void OnPaint();
	afx_msg void OnDblclkChart1();

	afx_msg void OnRButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnRButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnLButtonDblClk(UINT nFlags, CPoint point);	
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CHARTBOARD_H__7FBDAEFD_EF97_440B_A488_ECDCE7015D48__INCLUDED_)

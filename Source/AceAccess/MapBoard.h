#if !defined(AFX_MAPBOARD_H__83B34938_ED14_4544_A471_70F162376FEA__INCLUDED_)
#define AFX_MAPBOARD_H__83B34938_ED14_4544_A471_70F162376FEA__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MapBoard.h : header file
//

#include "MapFunc.h"

#define	WM_MAP_PAINT		WM_USER+301 // WP=CWnd, LP=&CPaintDC
#define	WM_MAP_RBUTTONUP	WM_USER+302 // WP=CWnd, LP=POINTS
#define	WM_MAP_LBUTTONDN	WM_USER+303 // WP=CWnd, LP=POINTS
#define	WM_MAP_MOUSEMOVE	WM_USER+304 // WP=CWnd, LP=POINTS
#define	WM_MAP_LBUTTONUP	WM_USER+305 // WP=CWnd, LP=POINTS
#define	WM_MAP_LBTNDBLCLK	WM_USER+306 // WP=CWnd, LP=POINTS

/////////////////////////////////////////////////////////////////////////////
// CMapBoard window

class CMapBoard : public CStatic
{
// Construction
public:
	CMapBoard();

// Attributes
public:
	CWnd*	m_pWndParent;
	bool	bFocus;
// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMapBoard)
	protected:
	virtual void PreSubclassWindow();
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CMapBoard();

	// Generated message map functions
protected:
	//{{AFX_MSG(CMapBoard)
	afx_msg void OnSetFocus(CWnd* pOldWnd);
	afx_msg void OnKillFocus(CWnd* pNewWnd);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnPaint();
	afx_msg void OnRButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnMouseMove(UINT nFlags, CPoint point);
	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnRButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnLButtonDblClk(UINT nFlags, CPoint point);
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MAPBOARD_H__83B34938_ED14_4544_A471_70F162376FEA__INCLUDED_)

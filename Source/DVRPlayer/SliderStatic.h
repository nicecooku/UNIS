#if !defined(__SLIDER_STATIC_H)
#define __SLIDER_STATIC_H

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SaveStatic.h : header file
//
#include "dra_api.h"

#define WM_SLIDER_POS_CHANGE						(WM_USER + 0x302)

#define	SLIDER_W			640
#define	SLIDER_H			10
#define	SLIDER_UNIT_SEC		(10*60)

/////////////////////////////////////////////////////////////////////////////
// CSliderStatic window

class CSliderStatic : public CStatic
{
	BOOL	m_bLButtonDown;
	BOOL	m_bInit;
	CDC		m_dcSlider;
	CDC		m_dcDisp;

	int		m_nCurSec;

// Construction
public:
	CSliderStatic();

	dra_search_t *search;
	dra_play_t *play;
// Implementation
public:
	void DrawRei();
	int	 PosToSec(int nPos);
	void SetCurSec(int nCurSec);

	virtual ~CSliderStatic();

	// Generated message map functions
protected:
	//{{AFX_MSG(CSliderStatic)
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnLButtonUp(UINT nFlags, CPoint point);
	afx_msg void OnPaint();
	afx_msg void OnDestroy();
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(__SLIDER_STATIC_H)

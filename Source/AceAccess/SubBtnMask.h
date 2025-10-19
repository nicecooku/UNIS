#if !defined(AFX_SUBBTNMASK_H__5ECFBFC9_9587_4A22_963B_50C33416B46F__INCLUDED_)
#define AFX_SUBBTNMASK_H__5ECFBFC9_9587_4A22_963B_50C33416B46F__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SubBtnMask.h : header file
//
#define UM_CLICK_DOWN	(WM_USER + 121)

/////////////////////////////////////////////////////////////////////////////
// CSubBtnMask window

class CSubBtnMask : public CButton
{
// Construction
public:
	CSubBtnMask();

// Attributes
public:
	CString	strTitle;
	UINT	ctrl_class, ctrl_id;
	bool	fEnable, fSelect;
	COLORREF	clrEnableText, clrEnableBkgrd, clrEnableRound;
	COLORREF	clrDisableText, clrDisableBkgrd, clrDisableRound;
	COLORREF	clrSelectRound;
	void *pData;

// Operations
public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSubBtnMask)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CSubBtnMask();

	// Generated message map functions
protected:
	//{{AFX_MSG(CSubBtnMask)
	afx_msg void OnMouseMove(UINT nFlags, CPoint point);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnPaint();
	//}}AFX_MSG

	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SUBBTNMASK_H__5ECFBFC9_9587_4A22_963B_50C33416B46F__INCLUDED_)

#if !defined(AFX_DLGTABCTRL_H__70296456_7FD1_45BB_A9E2_432A81FA7A8E__INCLUDED_)
#define AFX_DLGTABCTRL_H__70296456_7FD1_45BB_A9E2_432A81FA7A8E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "BaseTabCtrl.h"
// DlgTabCtrl.h : header file
//
#define UM_CHANGE_TAB	(WM_USER+1227)

#define MAX_TAB_COUNT	20

#define ETC_FLAT		1
#define ETC_COLOR		2 // draw tabs with color
#define ETC_SELECTION	4 // highlight the selected tab
#define ETC_GRADIENT	8 // draw colors with a gradient
#define ETC_BACKTABS	16

#define PADDING			3
#define EDGE			20;

/////////////////////////////////////////////////////////////////////////////
// CDlgTabCtrl window

class CDlgTabCtrl : public CBaseTabCtrl
{
// Construction
public:
	CDlgTabCtrl();

	bool SetDlgPages(int pageCount, bool pageChange = true);
	bool AddDlgPages(CDialog *pDlg, UINT dlgResource, LPCSTR pageTitle);
	void Init(int tabID = 0);
	void ChangeTab(int tabID);
	void SetRectangle();
	void EnableCustomLook(BOOL bEnable = TRUE, DWORD dwStyle = ETC_FLAT | ETC_COLOR);
	void DisableExpandTab();
	COLORREF Darker(COLORREF crBase, float fFactor);
	COLORREF Lighter(COLORREF crBase, float fFactor);
	CSize FormatText(CString& sText, CDC* pDC, int nWidth);

// Attributes
public:
	CDialog *m_tabPages[MAX_TAB_COUNT];
	bool b_ChangePageClicked;
	int m_tabCurrent;
	int m_tabNumbers;
	DWORD s_dwCustomLook;

// Operations
public:
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDlgTabCtrl)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CDlgTabCtrl();

	// Generated message map functions
protected:
//	DWORD s_dwCustomLook;
	//{{AFX_MSG(CDlgTabCtrl)
	afx_msg BOOL OnEraseBkgnd(CDC* pDC);
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
	
	virtual void DrawMainBorder(LPDRAWITEMSTRUCT lpDrawItemStruct);
	virtual void DrawItem(LPDRAWITEMSTRUCT lpDrawItemStruct);
	virtual void DrawItemBorder(LPDRAWITEMSTRUCT lpDrawItemStruct);
	virtual COLORREF GetTabColor(BOOL bSelected = FALSE);
	virtual COLORREF GetTabTextColor(BOOL bSelected = FALSE);
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DLGTABCTRL_H__70296456_7FD1_45BB_A9E2_432A81FA7A8E__INCLUDED_)


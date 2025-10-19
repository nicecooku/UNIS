#if !defined(AFX_SETTABCTRL_H__70296456_7FD1_45BB_A9E2_432A81FA7A8E__INCLUDED_)
#define AFX_SETTABCTRL_H__70296456_7FD1_45BB_A9E2_432A81FA7A8E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "basetabctrl.h"
#include "SetTab1.h"
#include "SetTab2.h"
#include "SetTab3.h"
#include "SetTab4.h"
#include "SetTab5.h"
#include "SetTab6.h"
#include "SetTab7.h"

// SetTabCtrl.h : header file
//

// custom look

/*
enum
{
	ETC_FLAT = 1, 
	ETC_COLOR = 2, // draw tabs with color
	ETC_SELECTION = 4, // highlight the selected tab
	ETC_GRADIENT = 8, // draw colors with a gradient
	ETC_BACKTABS = 16,
};
*/
#define ETC_FLAT		1
#define ETC_COLOR		2 // draw tabs with color
#define ETC_SELECTION	4 // highlight the selected tab
#define ETC_GRADIENT	8 // draw colors with a gradient
#define ETC_BACKTABS	16

/////////////////////////////////////////////////////////////////////////////
// CSetTabCtrl window

class CSetTabCtrl : public CBaseTabCtrl
{
// Construction
public:
	CSetTabCtrl();
	
	static void EnableCustomLook(BOOL bEnable = TRUE, DWORD dwStyle = ETC_FLAT | ETC_COLOR);
	void DisableExpandTab();
		

	CDialog *m_tabPages[7];

	CSetTab1 *m_tab1;
	CSetTab2 *m_tab2;
	CSetTab3 *m_tab3;
	CSetTab4 *m_tab4;
	CSetTab5 *m_tab5;
	CSetTab6 *m_tab6;
	CSetTab7 *m_tab7;
	int m_tabCurrent;
	int m_nNumberOfPages;

// Attributes
public:
	COLORREF Darker(COLORREF crBase, float fFactor);
	COLORREF Lighter(COLORREF crBase, float fFactor);
	CSize FormatText(CString& sText, CDC* pDC, int nWidth);
// Operations
public:
	void Init();
	void SetRectangle();
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetTabCtrl)
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CSetTabCtrl();

	// Generated message map functions
protected:
	static DWORD s_dwCustomLook;
	//{{AFX_MSG(CSetTabCtrl)
	afx_msg void OnLButtonDown(UINT nFlags, CPoint point);
	afx_msg BOOL OnEraseBkgnd(CDC* pDC);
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

#endif // !defined(AFX_SETTABCTRL_H__70296456_7FD1_45BB_A9E2_432A81FA7A8E__INCLUDED_)

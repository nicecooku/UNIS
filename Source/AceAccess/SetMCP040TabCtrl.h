// SetMCP040TabCtrl.h: interface for the CSetMCP040TabCtrl class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_SETMCP040TABCTRL_H__FD88959D_619D_40C8_8DB1_F1C6089E3307__INCLUDED_)
#define AFX_SETMCP040TABCTRL_H__FD88959D_619D_40C8_8DB1_F1C6089E3307__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "basetabctrl.h"
#include "SetMCP040ConsoleTab.h"
#include "SetMCP040PartitionTab.h"
#include "SetMCP040DoorTab.h"
#include "SetMCP040PGMTab.h"
#include "SetMCP040ZoneTab.h"
#include "SetMCP040NetTab.h"
#include "SetMCP040SystemTab.h"
#include "SetMCP040LockTab.h"
#include "SetMCP040SirenTab.h"

#include "SetTab4.h"
//#include "SetTab5.h"

#define ETC_FLAT		1
#define ETC_COLOR		2 // draw tabs with color
#define ETC_SELECTION	4 // highlight the selected tab
#define ETC_GRADIENT	8 // draw colors with a gradient
#define ETC_BACKTABS	16

class CSetMCP040TabCtrl  : public CBaseTabCtrl
{
public:
	CSetMCP040TabCtrl();
	virtual ~CSetMCP040TabCtrl();

	static void EnableCustomLook(BOOL bEnable = TRUE, DWORD dwStyle = ETC_FLAT | ETC_COLOR);
	void DisableExpandTab();
		

	CDialog *m_tabPages[10];

	CSetMCP040ConsoleTab *m_tab1;
	CSetMCP040PartitionTab *m_tab2;
	CSetMCP040ZoneTab *m_tab3;
	CSetMCP040PGMTab *m_tab4;
	CSetMCP040DoorTab *m_tab5;
	CSetMCP040NetTab *m_tab6;
	CSetMCP040SystemTab *m_tab7;
	CSetMCP040LockTab * m_tab8;

	CSetTab4 * m_tab9;
	CSetMCP040SirenTab * m_tab10;

	int m_tabCurrent;
	int m_nNumberOfPages;

// Attributes
public:
	COLORREF Darker(COLORREF crBase, float fFactor);
	COLORREF Lighter(COLORREF crBase, float fFactor);
	CSize FormatText(CString& sText, CDC* pDC, int nWidth);
// Operations	public:
	void Init();
	void SetRectangle();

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

#endif // !defined(AFX_SETMCP040TABCTRL_H__FD88959D_619D_40C8_8DB1_F1C6089E3307__INCLUDED_)

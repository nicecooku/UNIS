#if !defined(AFX_LISTTERMINALALARM_H__18850D7B_18B4_4031_BECD_ABFFBE460D82__INCLUDED_)
#define AFX_LISTTERMINALALARM_H__18850D7B_18B4_4031_BECD_ABFFBE460D82__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ListTerminalAlarm.h : header file
//
#include "ListColumnCombo.h"
#include "ListColumnEdit.h"

/////////////////////////////////////////////////////////////////////////////
// CListTerminalAlarm window

class CListTerminalAlarm : public CListCtrl
{
// Construction
public:
	CListTerminalAlarm();
	bool GetItemPosition(int iItem, int iSubItem, RECT *pRC);
	void ActiveListColumnWindow(int iItem, int iCol);
	void SetRowHeight(long height);

// Attributes
public:
	CPtrList		*p_cbContents;
	CPtrList		*P_cbAlarmListContents;
	CListColumnCombo	*p_cbworkcode;
	CListColumnEdit		*p_edworkcode;
	int	oldcbItem, oldcbCol;
	int oldedItem, oldedCol;
	CRect	rcSelCol;
	int	nEditLimitText;
	CString	strDefault;

// Operations
public:
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CListTerminalAlarm)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	//}}AFX_VIRTUAL

// Implementation
public:
	virtual ~CListTerminalAlarm();

	// Generated message map functions
protected:
	//{{AFX_MSG(CListTerminalAlarm)
	afx_msg void OnKillFocus(CWnd* pNewWnd);
	afx_msg void OnParentNotify(UINT message, LPARAM lParam);
	afx_msg void OnRButtonDown(UINT nFlags, CPoint point);
	afx_msg void OnLButtonDblClk(UINT nFlags, CPoint point);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LISTTERMINALALARM_H__18850D7B_18B4_4031_BECD_ABFFBE460D82__INCLUDED_)

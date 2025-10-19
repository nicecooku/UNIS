#if !defined(AFX_ACCESSTAB4_H__3DE747C2_37D3_4B65_BDA3_4218DDEF5AE1__INCLUDED_)
#define AFX_ACCESSTAB4_H__3DE747C2_37D3_4B65_BDA3_4218DDEF5AE1__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTab4.h : header file
//
#include "ListCtrlView.h"
/////////////////////////////////////////////////////////////////////////////
// CAccessTab4 dialog

class CAccessTab4 : public CDialog
{
public:
	bool				after_initial;
// Construction
public:
	CAccessTab4(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void InitializeData();
	bool DBDeleteCode(char* pszCode);
	void DeleteCheckedCode();
// Dialog Data
	//{{AFX_DATA(CAccessTab4)
	enum { IDD = IDD_ACCESS_TAB4 };
	CColorButton	m_btnResetColumn;
	CListCtrlView	m_lclist;
		// NOTE: the ClassWizard will add data members here
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTab4)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTab4)
	virtual BOOL OnInitDialog();
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnDblclkList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTAB4_H__3DE747C2_37D3_4B65_BDA3_4218DDEF5AE1__INCLUDED_)

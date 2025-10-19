#if !defined(AFX_ACCESSTAB3_H__E7B7C674_5DEF_4048_B4BC_B22096ABC983__INCLUDED_)
#define AFX_ACCESSTAB3_H__E7B7C674_5DEF_4048_B4BC_B22096ABC983__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTab3.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CAccessTab3 dialog

class CAccessTab3 : public CDialog
{
public:
	bool				after_initial;
// Construction
public:
	int GetListItemWithCode(CString strCode, int col, CString &str);
	CAccessTab3(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void InitializeData();
	bool DBDeleteCode(char* pszCode);
	void DeleteCheckedCode();
// Dialog Data
	//{{AFX_DATA(CAccessTab3)
	enum { IDD = IDD_ACCESS_TAB3 };
	CColorButton	m_btnResetColumn;
	CListCtrlView	m_lclist;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTab3)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTab3)
	virtual BOOL OnInitDialog();
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnDblclkList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTAB3_H__E7B7C674_5DEF_4048_B4BC_B22096ABC983__INCLUDED_)

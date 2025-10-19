#if !defined(AFX_ACCESSTAB2_H__1997AF95_D44C_42A6_8C8C_4C6400CC6DF4__INCLUDED_)
#define AFX_ACCESSTAB2_H__1997AF95_D44C_42A6_8C8C_4C6400CC6DF4__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTab2.h : header file
//
#include "ListCtrlView.h"
/////////////////////////////////////////////////////////////////////////////
// CAccessTab2 dialog

class CAccessTab2 : public CDialog
{
public:
	bool				after_initial;
// Construction
public:
	int GetListItemWithCode(CString strCode, int col, CString &str);
	CAccessTab2(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void InitializeData();
	bool DBDeleteCode(char* pszCode);
	void DeleteCheckedCode();
// Dialog Data
	//{{AFX_DATA(CAccessTab2)
	enum { IDD = IDD_ACCESS_TAB2 };
	CColorButton	m_btnResetColumn;
	CListCtrlView	m_lclist;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTab2)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTab2)
	virtual BOOL OnInitDialog();
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnDblclkList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTAB2_H__1997AF95_D44C_42A6_8C8C_4C6400CC6DF4__INCLUDED_)

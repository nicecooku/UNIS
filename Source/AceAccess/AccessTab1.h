#if !defined(AFX_ACCESSTAB1_H__5A91950B_7A0C_4C04_BDA1_953CCBA0F8FF__INCLUDED_)
#define AFX_ACCESSTAB1_H__5A91950B_7A0C_4C04_BDA1_953CCBA0F8FF__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// AccessTab1.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CAccessTab1 dialog


class CAccessTab1 : public CDialog
{
public:
	bool			after_initial;

// Construction
public:
	CAccessTab1(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void InitializeData();
	bool DBDeleteCode(char* pszCode);
	void DeleteCheckedCode();

// Dialog Data
	//{{AFX_DATA(CAccessTab1)
	enum { IDD = IDD_ACCESS_TAB1 };
	CColorButton	m_btnResetColumn;
	CListCtrlView	m_lclist;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAccessTab1)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CAccessTab1)
	virtual BOOL OnInitDialog();
	afx_msg void OnSize(UINT nType, int cx, int cy);
	afx_msg void OnDblclkList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACCESSTAB1_H__5A91950B_7A0C_4C04_BDA1_953CCBA0F8FF__INCLUDED_)

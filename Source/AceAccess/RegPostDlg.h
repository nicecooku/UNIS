#if !defined(AFX_REGPOSTDLG_H__E6A4BFB7_755F_469E_833F_7EDD5E379CF4__INCLUDED_)
#define AFX_REGPOSTDLG_H__E6A4BFB7_755F_469E_833F_7EDD5E379CF4__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegPostDlg.h : header file
//
#include "ListCtrlEx.h"

/////////////////////////////////////////////////////////////////////////////
// CRegPostDlg dialog

class CRegPostDlg : public CDialog
{
// Construction
public:
	CRegPostDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshData();
	void RefreshControls();
// Dialog Data
	char	defCode[SIZE_POST_CODE+1];
	long	defLen;

	//{{AFX_DATA(CRegPostDlg)
	enum { IDD = IDD_REG_POST };
//	CXPGroupBox	m_frInputInfo;
	CListCtrlEx	m_lclist;
	CString	m_code;
	CString	m_name;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegPostDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	CColorButton m_btnRegist;
	CColorButton m_btnModify;
	CColorButton m_btnDelete;
	CColorButton m_btnClose;
	
	// Generated message map functions
	//{{AFX_MSG(CRegPostDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtDelete();
	afx_msg void OnBtRegist();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtModify();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtConfig();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGPOSTDLG_H__E6A4BFB7_755F_469E_833F_7EDD5E379CF4__INCLUDED_)

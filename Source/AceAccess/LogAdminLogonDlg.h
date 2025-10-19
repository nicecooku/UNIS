#if !defined(AFX_LOGADMINLOGONDLG_H__D5682B8A_0DCD_44F2_A665_C876A6DEDFA2__INCLUDED_)
#define AFX_LOGADMINLOGONDLG_H__D5682B8A_0DCD_44F2_A665_C876A6DEDFA2__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// LogAdminLogonDlg.h : header file
//
#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CLogAdminLogonDlg dialog

class CLogAdminLogonDlg : public CDialog
{
// Construction
public:
	CLogAdminLogonDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();
	void MakeConditionQuery(CString &strQuery);
	HWND				m_hWait;

public:
// Dialog Data
	//{{AFX_DATA(CLogAdminLogonDlg)
	enum { IDD = IDD_LOG_ADMINLOGON };
	CStatic	m_ctrlStatus;
	CColorButton	m_btnSearch;
	CColorButton	m_btnDelete;
	CColorButton	m_btnClose;
	CDateTimeCtrl	m_dttime2;
	CDateTimeCtrl	m_dttime1;
	CListCtrlEx	m_lclist;
	CTime	m_time1;
	CTime	m_time2;
	CString m_status;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CLogAdminLogonDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CLogAdminLogonDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtSearch();
	afx_msg void OnBtDelete();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGADMINLOGONDLG_H__D5682B8A_0DCD_44F2_A665_C876A6DEDFA2__INCLUDED_)

#if !defined(AFX_LOGAUDITSERVERDLG_H__C4FD854C_D6AE_4CB4_9255_60C735DD3F6D__INCLUDED_)
#define AFX_LOGAUDITSERVERDLG_H__C4FD854C_D6AE_4CB4_9255_60C735DD3F6D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// LogAuditServerDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CLogAuditServerDlg dialog

class CLogAuditServerDlg : public CDialog
{
// Construction
public:
	CLogAuditServerDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void AddSearchCondition(CString& strSql);
	void RefreshControls();	//by_sohn_20080714
	HWND				m_hWait;

// Dialog Data
	//{{AFX_DATA(CLogAuditServerDlg)
	enum { IDD = IDD_LOG_AUDITSERVER };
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
	//{{AFX_VIRTUAL(CLogAuditServerDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CLogAuditServerDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSearch();
	afx_msg void OnBtDelete();
	afx_msg void OnBtClose();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGAUDITSERVERDLG_H__C4FD854C_D6AE_4CB4_9255_60C735DD3F6D__INCLUDED_)

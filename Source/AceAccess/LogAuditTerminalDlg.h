#if !defined(AFX_LOGAUDITTERMINALDLG_H__E3176948_C484_435F_A415_9E85C9D53795__INCLUDED_)
#define AFX_LOGAUDITTERMINALDLG_H__E3176948_C484_435F_A415_9E85C9D53795__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// LogAuditTerminalDlg.h : header file
//
#include "ListCtrlView.h"
/////////////////////////////////////////////////////////////////////////////
// CLogAuditTerminalDlg dialog

class CLogAuditTerminalDlg : public CDialog
{
// Construction
public:
	CLogAuditTerminalDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void MakeConditionQuery(CString &strQuery);
	void AddSearchCondition(CString& strSql);
	void RefreshControls();
	HWND				m_hWait;
// Dialog Data
	//{{AFX_DATA(CLogAuditTerminalDlg)
	enum { IDD = IDD_LOG_AUDITTERMINAL };
	CStatic	m_ctrlStatus;
	CColorButton	m_btnSearch;
	CColorButton	m_btnDelete;
	CColorButton	m_btnClose;
//	CListCtrlView	m_lclist;
	CListCtrlEx	m_lclist;
	CDateTimeCtrl	m_dttime2;
	CDateTimeCtrl	m_dttime1;
	CTime			m_time1;
	CTime			m_time2;
	CString			m_status;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CLogAuditTerminalDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CLogAuditTerminalDlg)
	afx_msg void OnBtSearch();
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtClose();
	afx_msg void OnBtDelete();
	afx_msg void OnBtUploadLog();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGAUDITTERMINALDLG_H__E3176948_C484_435F_A415_9E85C9D53795__INCLUDED_)

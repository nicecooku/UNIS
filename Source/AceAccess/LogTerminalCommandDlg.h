#if !defined(AFX_LOGTERMINALCOMMANDDLG_H__C4FD854C_D6AE_4CB4_9255_60C735DD3F6D__INCLUDED_)
#define AFX_LOGTERMINALCOMMANDDLG_H__C4FD854C_D6AE_4CB4_9255_60C735DD3F6D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// LogTerminalCommandDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CLogTerminalCommandDlg dialog

class CLogTerminalCommandDlg : public CDialog
{
// Construction
public:
	CLogTerminalCommandDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();	//by_sohn_20080714

// Dialog Data
	//{{AFX_DATA(CLogTerminalCommandDlg)
	enum { IDD = IDD_LOG_TERMINAL_COMMAND };
	CColorButton	m_btResetColumn;
	CColorButton	m_btnSearch;
	CColorButton	m_btnDelete;
	CListCtrlEx	m_lclist;
	CString m_status;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CLogTerminalCommandDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CLogTerminalCommandDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSearch();
	afx_msg void OnBtDelete();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtResetColumn();
	afx_msg void OnDestroy();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGTERMINALCOMMANDDLG_H__C4FD854C_D6AE_4CB4_9255_60C735DD3F6D__INCLUDED_)

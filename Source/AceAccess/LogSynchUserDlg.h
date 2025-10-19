#if !defined(AFX_LOGSYNCHUSERDLG_H__0EFAA65A_3C07_4D5F_AE01_5FF397673793__INCLUDED_)
#define AFX_LOGSYNCHUSERDLG_H__0EFAA65A_3C07_4D5F_AE01_5FF397673793__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// LogSynchUserDlg.h : header file
//
#include "ListCtrlView.h"
/////////////////////////////////////////////////////////////////////////////
// CLogSynchUserDlg dialog

class CLogSynchUserDlg : public CDialog
{
// Construction
public:
	CLogSynchUserDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();	//by_sohn_20080714
	HWND				m_hWait;

// Dialog Data
	//{{AFX_DATA(CLogSynchUserDlg)
	enum { IDD = IDD_LOG_SYNCHUSER };
	CListCtrlView	m_lclist;
	CColorButton	m_btResetColumn;
	CColorButton	m_btnSearch;
	CColorButton	m_btnDelete;
	CString m_status;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CLogSynchUserDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CLogSynchUserDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSearch();
	afx_msg void OnBtDelete();
	afx_msg void OnBtResetColumn();
	afx_msg void OnDestroy();

	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGSYNCHUSERDLG_H__0EFAA65A_3C07_4D5F_AE01_5FF397673793__INCLUDED_)

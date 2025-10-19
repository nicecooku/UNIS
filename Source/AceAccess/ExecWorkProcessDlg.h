#if !defined(AFX_EXECWORKPROCESSDLG_H__61D980B8_24F5_4C67_96BE_B89019244684__INCLUDED_)
#define AFX_EXECWORKPROCESSDLG_H__61D980B8_24F5_4C67_96BE_B89019244684__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ExecWorkProcessDlg.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CExecWorkProcessDlg dialog

class CExecWorkProcessDlg : public CDialog
{
// Construction
public:
	CExecWorkProcessDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");

// Dialog Data
	//{{AFX_DATA(CExecWorkProcessDlg)
	enum { IDD = IDD_EXEC_WORK_PROCESS };
	CXPGroupBox	m_frSetPeriod;
	CListCtrlView	m_lcList;
	CColorButton	m_btProcess;
	CColorButton	m_btClose;
	COleDateTime	m_tPeriod1;
	COleDateTime	m_tPeriod2;
	BOOL	m_bIgnoreModify;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CExecWorkProcessDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CExecWorkProcessDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtProcess();
	afx_msg void OnBtClose();
	afx_msg void OnBtResetColumn();
	//}}AFX_MSG
	afx_msg void OnResetColumnSize(WPARAM wParam=0, LPARAM lParam=0);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_EXECWORKPROCESSDLG_H__61D980B8_24F5_4C67_96BE_B89019244684__INCLUDED_)

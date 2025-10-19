#if !defined(AFX_EXECWORKSUMMARYDLG_H__61D980B8_24F5_4C67_96BE_B89019244684__INCLUDED_)
#define AFX_EXECWORKSUMMARYDLG_H__61D980B8_24F5_4C67_96BE_B89019244684__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ExecWorkSummaryDlg.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CExecWorkSummaryDlg dialog

class CExecWorkSummaryDlg : public CDialog
{
// Construction
public:
	CExecWorkSummaryDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	void RefreshSummaryPeriod();

// Dialog Data
	//{{AFX_DATA(CExecWorkSummaryDlg)
	enum { IDD = IDD_EXEC_WORK_SUMMARY };
	CXPGroupBox	m_frSetPeriod;
	CListCtrlView	m_lcList;
	CColorButton	m_btProcess;
	CColorButton	m_btClose;
	COleDateTime	m_tPeriod1;
	COleDateTime	m_tPeriod2;
	BOOL	m_bIgnoreModify;
	COleDateTime	m_tDate;
	int		m_nWeek;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CExecWorkSummaryDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CExecWorkSummaryDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtProcess();
	afx_msg void OnBtClose();
	afx_msg void OnBtResetColumn();
	afx_msg void OnDatetimechangeDtDate(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnSelchangeCbWeek();
	//}}AFX_MSG
	afx_msg void OnResetColumnSize(WPARAM wParam=0, LPARAM lParam=0);
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_EXECWORKSUMMARYDLG_H__61D980B8_24F5_4C67_96BE_B89019244684__INCLUDED_)

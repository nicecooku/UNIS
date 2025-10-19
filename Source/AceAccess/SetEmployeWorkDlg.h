#if !defined(AFX_SETEMPLOYEWORKDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)
#define AFX_SETEMPLOYEWORKDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetEmployeWorkDlg.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CSetEmployeWorkDlg dialog

class CSetEmployeWorkDlg : public CDialog
{
// Construction
public:
	CSetEmployeWorkDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");

// Dialog Data
	//{{AFX_DATA(CSetEmployeWorkDlg)
	enum { IDD = IDD_SET_EMPLOYE_WORK };
	CColorButton	m_btClose;
	CListCtrlView	m_lcList;
	CColorButton	m_btSet;
	CString	m_sSetWork;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetEmployeWorkDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetEmployeWorkDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSet();
	afx_msg void OnBtClose();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETEMPLOYEWORKDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)

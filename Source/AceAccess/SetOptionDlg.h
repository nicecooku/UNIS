#if !defined(AFX_SETOPTIONDLG_H__A0E0B396_A297_4C04_AA34_487734E5F5D4__INCLUDED_)
#define AFX_SETOPTIONDLG_H__A0E0B396_A297_4C04_AA34_487734E5F5D4__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetOptionDlg.h : header file
//
#include "DlgTabCtrl.h"
/////////////////////////////////////////////////////////////////////////////
// CSetOptionDlg dialog

class CSetOptionDlg : public CDialog
{
// Construction
public:
	CSetOptionDlg(CWnd* pParent = NULL);   // standard constructor
	CDialog *pTabDlg[5];
// Dialog Data
	//{{AFX_DATA(CSetOptionDlg)
	enum { IDD = IDD_SET_OPTION };
	CDlgTabCtrl	m_TabCtrl;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetOptionDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetOptionDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETOPTIONDLG_H__A0E0B396_A297_4C04_AA34_487734E5F5D4__INCLUDED_)

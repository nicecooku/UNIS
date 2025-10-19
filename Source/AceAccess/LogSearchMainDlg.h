#if !defined(AFX_LOGSEARCHMAINDLG_H__F0C5DE24_C935_4230_9971_2AB0B9D9D44C__INCLUDED_)
#define AFX_LOGSEARCHMAINDLG_H__F0C5DE24_C935_4230_9971_2AB0B9D9D44C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// LogSearchMainDlg.h : header file
//
#include "DlgTabCtrl.h"
/////////////////////////////////////////////////////////////////////////////
// CLogSearchMainDlg dialog

enum {
	TAB_ACCESS_LOG=0,
	TAB_AUDIT_SERVER,
	TAB_AUDIT_TERMINAL,
	TAB_ADMIN_LOGON,
	TAB_MAP_EVENT
};

class CLogSearchMainDlg : public CDialog
{
// Construction
public:
	CLogSearchMainDlg(CWnd* pParent = NULL);   // standard constructor
	CDialog *pTabDlg[7];
	long m_BasicTabID;
// Dialog Data
	//{{AFX_DATA(CLogSearchMainDlg)
	enum { IDD = IDD_LOG_SEARCH };
	CDlgTabCtrl	m_TabCtrl;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CLogSearchMainDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CLogSearchMainDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnClickTbCtrl(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnFilePrint();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LOGSEARCHMAINDLG_H__F0C5DE24_C935_4230_9971_2AB0B9D9D44C__INCLUDED_)

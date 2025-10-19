#if !defined(AFX_OUTPUTWORKSTATEDLG_H__F0C5DE24_C935_4230_9971_2AB0B9D9D44C__INCLUDED_)
#define AFX_OUTPUTWORKSTATEDLG_H__F0C5DE24_C935_4230_9971_2AB0B9D9D44C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// OutputWorkStateDlg.h : header file
//
#include "DlgTabCtrl.h"
/////////////////////////////////////////////////////////////////////////////
// COutputWorkStateDlg dialog

enum {
	TAB_STATE_LATE = 0,
	TAB_STATE_LACK,
	TAB_STATE_ABSENT
};

class COutputWorkStateDlg : public CDialog
{
// Construction
public:
	COutputWorkStateDlg(CWnd* pParent = NULL);   // standard constructor
	CDialog *pTabDlg[3];
	long m_BasicTabID;
// Dialog Data
	//{{AFX_DATA(COutputWorkStateDlg)
	enum { IDD = IDD_OUTPUT_WORK_STATE };
	CDlgTabCtrl	m_TabCtrl;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(COutputWorkStateDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(COutputWorkStateDlg)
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

#endif // !defined(AFX_OUTPUTWORKSTATEDLG_H__F0C5DE24_C935_4230_9971_2AB0B9D9D44C__INCLUDED_)

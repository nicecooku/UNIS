#if !defined(AFX_SETOPTIONALARMDLG_H__F62FE3E8_07E4_4F33_9218_5C3E7DCE49FE__INCLUDED_)
#define AFX_SETOPTIONALARMDLG_H__F62FE3E8_07E4_4F33_9218_5C3E7DCE49FE__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetOptionAlarmDlg.h : header file
//
#include "DlgTabCtrl.h"

/////////////////////////////////////////////////////////////////////////////
// CSetOptionAlarmDlg dialog

enum {
	SET_OPTION_ALARM = 0,
	SET_OPTION_MAIL,
	SET_OPTION_ALARM_TABCOUNT,
};

class CSetOptionAlarmDlg : public CDialog
{
// Construction
public:
	CSetOptionAlarmDlg(CWnd* pParent = NULL);   // standard constructor
	CDialog *pTabDlg[SET_OPTION_ALARM_TABCOUNT];

// Dialog Data
	//{{AFX_DATA(CSetOptionAlarmDlg)
	enum { IDD = IDD_SET_OPTION_ALARM };
	CDlgTabCtrl	m_TabCtrl;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetOptionAlarmDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetOptionAlarmDlg)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETOPTIONALARMDLG_H__F62FE3E8_07E4_4F33_9218_5C3E7DCE49FE__INCLUDED_)

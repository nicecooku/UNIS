#if !defined(AFX_SETADMINRESTRICTDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)
#define AFX_SETADMINRESTRICTDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetAdminRestrictDlg.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CSetAdminRestrictDlg dialog

class CSetAdminRestrictDlg : public CDialog
{
// Construction
public:
	CSetAdminRestrictDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData();

// Dialog Data
	long	m_uid;
	CPtrList	*pUseAG;	// 사용가는한 Access Group
	
	//{{AFX_DATA(CSetAdminRestrictDlg)
	enum { IDD = IDD_SET_ADMIN_RESTRICT };
	CColorButton	m_btSave;
	CColorButton	m_btClose;
	CListCtrlView	m_lcList;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetAdminRestrictDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetAdminRestrictDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtClose();
	afx_msg void OnBtSave();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETADMINRESTRICTDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)

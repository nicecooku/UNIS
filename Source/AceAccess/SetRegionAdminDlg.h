#if !defined(AFX_SETREGIONADMINDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)
#define AFX_SETREGIONADMINDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetRegionAdminDlg.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CSetRegionAdminDlg dialog

class CSetRegionAdminDlg : public CDialog
{
// Construction
public:
	CSetRegionAdminDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData(LPCSTR code = "");
	bool FindListItem(long baseIndex, bool fDirection = true);

// Dialog Data
	CPtrList	lstAdmin;
	CString strFind;
	//{{AFX_DATA(CSetRegionAdminDlg)
	enum { IDD = IDD_SET_REGION_ADMIN };
	CColorButton	m_btClose;
	CListCtrlView	m_lcList;
	CColorButton	m_btSet;
	CString			m_admin;
	CString	m_authority;
	CString	m_employe;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetRegionAdminDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetRegionAdminDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSet();
	afx_msg void OnBtClose();
	afx_msg void OnSelchangeCbAdmin();
	afx_msg void OnSetfocusEditFind();
	afx_msg void OnBtFind();
	afx_msg void OnDropdownCbAdmin();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETREGIONADMINDLG_H__7890E5B9_47FA_4776_B233_3A4B52A63169__INCLUDED_)

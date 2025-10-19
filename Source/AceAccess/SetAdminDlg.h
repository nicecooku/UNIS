#if !defined(AFX_SETADMINDLG_H__9EC810F2_D20F_4735_81F6_7AC4F87E9026__INCLUDED_)
#define AFX_SETADMINDLG_H__9EC810F2_D20F_4735_81F6_7AC4F87E9026__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetAdminDlg.h : header file
//
#include "ListCtrlView.h"
#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CSetAdminDlg dialog

class CSetAdminDlg : public CDialog
{
// Construction
public:
	CSetAdminDlg(CWnd* pParent = NULL);   // standard constructor
	void SetColorButton();
	void RefreshData();
	void RefreshControls();	//by_sohn_20080710

// Dialog Data
	//{{AFX_DATA(CSetAdminDlg)
	enum { IDD = IDD_SET_ADMIN };
	CListCtrlView	m_select;
	CListCtrlView	m_able;
	CString	m_admin;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetAdminDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
//	CXPGroupBox		m_frmSetting;
	CColorButton m_btnSet;
	CColorButton m_btnClose;
	CColorButton m_btnAdd1;
	CColorButton m_btnDel1;
	CColorButton m_btnAdd2;
	CColorButton m_btnDel2;

	// Generated message map functions
	//{{AFX_MSG(CSetAdminDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSet();
	afx_msg void OnBtClose();
	afx_msg void OnBtListAdd1();
	afx_msg void OnBtListAdd2();
	afx_msg void OnBtListDel1();
	afx_msg void OnBtListDel2();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnSelchangeCbAdmin();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETADMINDLG_H__9EC810F2_D20F_4735_81F6_7AC4F87E9026__INCLUDED_)

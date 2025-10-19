#if !defined(AFX_REGAUTHORITYDLG_H__04F29B95_2AAF_4147_954B_2E836EECA46D__INCLUDED_)
#define AFX_REGAUTHORITYDLG_H__04F29B95_2AAF_4147_954B_2E836EECA46D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegAuthorityDlg.h : header file
//
#include "ListCtrlEx.h"

/////////////////////////////////////////////////////////////////////////////
// CRegAuthorityDlg dialog

class CRegAuthorityDlg : public CDialog
{
// Construction
public:
	CRegAuthorityDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshData();
	void GetAuthorityInfo();
	void SetAuthorityInfo();
	void RefreshControls();

// Dialog Data
	AUTHORITYITEM auth;
	//{{AFX_DATA(CRegAuthorityDlg)
	enum { IDD = IDD_REG_AUTHORITY };
	CListCtrlEx	m_lclist;
	CString	m_name;
	CString	m_code;
	BOOL	m_dataBackup;
	BOOL	m_delMeal;
	BOOL	m_delWork;
	BOOL	m_headUser;
	BOOL	m_headConfig;
	BOOL	m_headDelete;
	BOOL	m_headMeal;
	BOOL	m_headWork;
	BOOL	m_mgrTerminal;
	BOOL	m_modMeal;
	BOOL	m_modWork;
	BOOL	m_regMeal;
	BOOL	m_regMoney;
	BOOL	m_regWork;
	BOOL	m_setMeal;
	BOOL	m_setWork;
	BOOL	m_delResult;
	BOOL	m_modEmploye;
	BOOL	m_outEmploye;
	BOOL	m_outVisitor;
	BOOL	m_regEmploye;
	BOOL	m_regInfo;
	BOOL	m_regVisitor;
	BOOL	m_headAccess;
	BOOL	m_regControl;
	BOOL	m_setControl;
	BOOL	m_setLocal;
	int		m_mgrScope;
	BOOL	m_regAdmin;
	BOOL	m_modAdmin;
	BOOL	m_customized;
	BOOL	m_delBlacklist;
	BOOL	m_chgBlacklist;
	BOOL	m_headBlacklist;
	BOOL	m_modBlacklist;
	BOOL	m_relBlacklist;
	BOOL	m_setShutdown;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegAuthorityDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	CColorButton m_btnRegist;
	CColorButton m_btnModify;
	CColorButton m_btnDelete;
	CColorButton m_btnClose;	
	// Generated message map functions
	//{{AFX_MSG(CRegAuthorityDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtRegist();
	afx_msg void OnBtClose();
	afx_msg void OnBtDelete();
	afx_msg void OnBtModify();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnHeadUser();
	afx_msg void OnHeadConfig();
	afx_msg void OnHeadDelete();
	afx_msg void OnHeadMeal();
	afx_msg void OnHeadWork();
	afx_msg void OnHeadAccess();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnRbMgrScope();
	afx_msg void OnHeadBlacklist();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGAUTHORITYDLG_H__04F29B95_2AAF_4147_954B_2E836EECA46D__INCLUDED_)

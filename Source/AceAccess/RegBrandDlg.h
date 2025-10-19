#if !defined(AFX_REGBRANDDLG_H__E60196CA_04FF_42C8_82A6_9B6AD4712838__INCLUDED_)
#define AFX_REGBRANDDLG_H__E60196CA_04FF_42C8_82A6_9B6AD4712838__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegBrandDlg.h : header file
//
#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CRegBrandDlg dialog

class CRegBrandDlg : public CDialog
{
// Construction
public:
	CRegBrandDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();
	void RefreshData();

// Dialog Data
	char	defCode[SIZE_BRAND_CODE+1];
	long	defLen;
	//{{AFX_DATA(CRegBrandDlg)
	enum { IDD = IDD_REG_BRAND };
	CColorButton	m_btnRegist;
	CColorButton	m_btnModify;
	CColorButton	m_btnDelete;
	CColorButton	m_btnClose;
	CListCtrlEx	m_lclist;
	CString	m_code;
	CString	m_name;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegBrandDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CRegBrandDlg)
	afx_msg void OnBtRegist();
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtModify();
	afx_msg void OnBtDelete();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGBRANDDLG_H__E60196CA_04FF_42C8_82A6_9B6AD4712838__INCLUDED_)

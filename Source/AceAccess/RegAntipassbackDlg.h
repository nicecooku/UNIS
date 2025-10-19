#if !defined(AFX_REGANTIPASSBACKDLG_H__ACE8DCF6_3E49_4445_AD12_201459226E01__INCLUDED_)
#define AFX_REGANTIPASSBACKDLG_H__ACE8DCF6_3E49_4445_AD12_201459226E01__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegAntipassbackDlg.h : header file
//
#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CRegAntipassbackDlg dialog

class CRegAntipassbackDlg : public CDialog
{
// Construction
public:
	CRegAntipassbackDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshData();
	void RefreshControls();

// Dialog Data
	//{{AFX_DATA(CRegAntipassbackDlg)
	enum { IDD = IDD_REG_ANTIPASSBACK };
	CButton	m_chkZoneOut;
	CListCtrlEx	m_lclist;
	CString	m_code;
	CString	m_name;
	BOOL	m_bZoneOut;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegAntipassbackDlg)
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
	//{{AFX_MSG(CRegAntipassbackDlg)
		// NOTE: the ClassWizard will add member functions here
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtDelete();
	afx_msg void OnBtRegist();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtModify();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGANTIPASSBACKDLG_H__ACE8DCF6_3E49_4445_AD12_201459226E01__INCLUDED_)

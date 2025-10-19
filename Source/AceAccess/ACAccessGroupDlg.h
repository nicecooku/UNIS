#if !defined(AFX_ACACCESSGROUPDLG_H__B6536F92_26C4_4D54_B002_A5E0741E72A4__INCLUDED_)
#define AFX_ACACCESSGROUPDLG_H__B6536F92_26C4_4D54_B002_A5E0741E72A4__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ACAccessGroupDlg.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CACAccessGroupDlg dialog

class CACAccessGroupDlg : public CDialog
{
// Construction
public:
//	CXPGroupBox		m_frmSetTime;
//	CXPGroupBox		m_frmSetArea;
	CColorButton	m_btnOk;
	CColorButton	m_btnCancel;	
	BYTE			procType;
public:
	CACAccessGroupDlg(CWnd* pParent = NULL);   // standard constructor
	void SetColorButton();
	void RefreshControls();	//by_sohn_20080714
// Dialog Data
	//{{AFX_DATA(CSetAccessGroupDlg)
	enum { IDD = IDD_AC_ACCESSGROUP };
	CListCtrlView	m_lstTime;
	CListCtrlView	m_lstArea;
	CComboBox	m_cbCode;
	CString	m_strCode;
	CString	m_strCodeName;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetAccessGroupDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetAccessGroupDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnSelchangeCbCode();
	virtual void OnOK();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACACCESSGROUPDLG_H__B6536F92_26C4_4D54_B002_A5E0741E72A4__INCLUDED_)

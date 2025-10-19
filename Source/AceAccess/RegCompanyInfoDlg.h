#if !defined(AFX_REGCOMPANYINFO_H__77358A8E_CF1B_4504_A7BD_F24D24A78B89__INCLUDED_)
#define AFX_REGCOMPANYINFO_H__77358A8E_CF1B_4504_A7BD_F24D24A78B89__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegCompanyInfo.h : header file
//
#include "DlgTabCtrl.h"
/////////////////////////////////////////////////////////////////////////////
// CRegCompanyInfoDlg dialog

class CRegCompanyInfoDlg : public CDialog
{
// Construction
public:
	CRegCompanyInfoDlg(CWnd* pParent = NULL);   // standard constructor
	CDialog *pTabDlg[3];
// Dialog Data
	//{{AFX_DATA(CRegCompanyInfoDlg)
	enum { IDD = IDD_REG_COMPANY_INFO };
	CDlgTabCtrl	m_TabCtrl;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegCompanyInfoDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CRegCompanyInfoDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGCOMPANYINFO_H__77358A8E_CF1B_4504_A7BD_F24D24A78B89__INCLUDED_)

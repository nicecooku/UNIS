#if !defined(AFX_MOBILEKEYMANAGEDLG_H__2A09D154_CF45_4454_A23B_B80A4E5FBDB2__INCLUDED_)
#define AFX_MOBILEKEYMANAGEDLG_H__2A09D154_CF45_4454_A23B_B80A4E5FBDB2__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// MobileKeyManageDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CMobileKeyManageDlg dialog

#include "DlgTabCtrl.h"

class CMobileKeyManageDlg : public CDialog
{
// Construction
public:
	CMobileKeyManageDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CMobileKeyManageDlg)
	enum { IDD = IDD_MOBILEKEY_MANAGE_DLG };
	CDlgTabCtrl	m_TabManage;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMobileKeyManageDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CMobileKeyManageDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MOBILEKEYMANAGEDLG_H__2A09D154_CF45_4454_A23B_B80A4E5FBDB2__INCLUDED_)

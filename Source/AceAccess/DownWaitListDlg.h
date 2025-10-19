#if !defined(AFX_DOWNWAITLISTDLG_H__240A80A4_440C_11D4_A8F2_0010B541B2EB__INCLUDED_)
#define AFX_DOWNWAITLISTDLG_H__240A80A4_440C_11D4_A8F2_0010B541B2EB__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// DownWaitListDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CDownWaitListDlg dialog

class CDownWaitListDlg : public CDialog
{
// Construction
public:
	CDownWaitListDlg(CWnd* pParent = NULL);   // standard constructor
	void SetColorButton();
	void RefreshControls();	//by_sohn_20080714

	CString m_msg;
// Dialog Data
	//{{AFX_DATA(CDownWaitListDlg)
	enum { IDD = IDD_DOWN_WAITLIST };
	CEdit	m_ctmsg;
	CListCtrlEx	m_list;
	//}}AFX_DATA

	CColorButton m_btnSearch;
	CColorButton m_btnDeleteAll;
	CColorButton m_btnDelete;
	CColorButton m_btnClose;
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDownWaitListDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CDownWaitListDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtSearch();
	afx_msg void OnBtDelete();
	afx_msg void OnBtDeleteall();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DOWNWAITLISTDLG_H__240A80A4_440C_11D4_A8F2_0010B541B2EB__INCLUDED_)

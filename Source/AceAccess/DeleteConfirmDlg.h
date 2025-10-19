#if !defined(AFX_DELETECONFIRMDLG_H__0B2B11BF_FB13_4E38_81BD_AAC6A4A86E94__INCLUDED_)
#define AFX_DELETECONFIRMDLG_H__0B2B11BF_FB13_4E38_81BD_AAC6A4A86E94__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// DeleteConfirmDlg.h : header file
//
#include "ListCtrlView.h"

/////////////////////////////////////////////////////////////////////////////
// CDeleteConfirmDlg dialog


class CDeleteConfirmDlg : public CDialog
{
// Construction
public:
	CDeleteConfirmDlg(CWnd* pParent = NULL);   // standard constructor
	void DisplayTerminalDeleteList();
	void DisplayEmployeDeleteList();
	void DisplayVisitorDeleteList();
	void DisplayBlacklistDeleteList();

	// Dialog Data
	long	jobType;
	CListCtrlView *pViewList;
	//{{AFX_DATA(CDeleteConfirmDlg)
	enum { IDD = IDD_DELETE_CONFIRM };
	CColorButton	m_btDelete;
	CColorButton	m_btCancel;
	CListCtrlEx	m_lclist;
	CString	m_strCount;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CDeleteConfirmDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CDeleteConfirmDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg void OnBtDelete();
	afx_msg void OnBtCancel();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DELETECONFIRMDLG_H__0B2B11BF_FB13_4E38_81BD_AAC6A4A86E94__INCLUDED_)

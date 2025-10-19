#if !defined(AFX_SEARCHUSERDLG_H__30DBD5E6_A5E1_4C1F_AD93_289BC078C549__INCLUDED_)
#define AFX_SEARCHUSERDLG_H__30DBD5E6_A5E1_4C1F_AD93_289BC078C549__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SearchUserDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CSearchUserDlg dialog

class CSearchUserDlg : public CDialog
{
// Construction
public:
	CSearchUserDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool DisplayUserInfomation(long uid);
// Dialog Data
	//{{AFX_DATA(CSearchUserDlg)
	enum { IDD = IDD_SEARCH_USER };
	CColorButton	m_btnSearchFP;
	CColorButton	m_btnSearchCard;
	CColorButton	m_btnCardRead;
	CListCtrlEx	m_lclist;
	CString	m_CardNum;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSearchUserDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSearchUserDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtCardRead();
	afx_msg void OnBtSearchCard();
	afx_msg void OnBtSearchFP();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SEARCHUSERDLG_H__30DBD5E6_A5E1_4C1F_AD93_289BC078C549__INCLUDED_)

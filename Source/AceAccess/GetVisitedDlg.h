#if !defined(AFX_GETVISITEDDLG_H__30DBD5E6_A5E1_4C1F_AD93_289BC078C549__INCLUDED_)
#define AFX_GETVISITEDDLG_H__30DBD5E6_A5E1_4C1F_AD93_289BC078C549__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// GetVisitedDlg.h : header file
//

#include "ListCtrlEx.h"
/////////////////////////////////////////////////////////////////////////////
// CGetVisitedDlg dialog

class CGetVisitedDlg : public CDialog
{
// Construction
public:
	CGetVisitedDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	bool RefreshData();
// Dialog Data
	CListCtrlEx		*m_plist;
	//{{AFX_DATA(CGetVisitedDlg)
	enum { IDD = IDD_GET_VISITED };
	CListCtrlEx	m_lclist;
	//}}AFX_DATA

	char	d_name[SIZE_NAME+1];			long l_name;
	char	d_unique[SIZE_UNIQUEID+1];		long l_unique;
	char    d_regdate[SIZE_DATETIME+1];		long l_regdate;
	char    d_lastdate[SIZE_DATEONLY+1];	long l_lastdate;
	char    d_company[SIZE_COMPANY+1];		long l_company;
	char    d_info[SIZE_INFO+1];			long l_info;
	char    d_phone[SIZE_PHONE+1];			long l_phone;
	char    d_email[SIZE_EMAIL+1];			long l_email;
	char    d_address[SIZE_ADDRESS+1];		long l_address;
	char    d_remark[SIZE_REMARK+1];		long l_remark;

	CColorButton m_btnSelect;
	CColorButton m_btnDelete;
	CColorButton m_btnClose;
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CGetVisitedDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CGetVisitedDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnDblclkLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtDelete();
	afx_msg void OnBtSelect();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_GETVISITEDDLG_H__30DBD5E6_A5E1_4C1F_AD93_289BC078C549__INCLUDED_)

#if !defined(AFX_REGHOLIDAYDLG_H__04F29B95_2AAF_4147_954B_2E836EECA46D__INCLUDED_)
#define AFX_REGHOLIDAYDLG_H__04F29B95_2AAF_4147_954B_2E836EECA46D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegHolidayDlg.h : header file
//
#include "ListCtrlEx.h"

/////////////////////////////////////////////////////////////////////////////
// CRegHolidayDlg dialog

class CRegHolidayDlg : public CDialog
{
// Construction
public:
	bool CheckValidInput(BYTE type);
	CRegHolidayDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshData();
	void RefreshControls();

// Dialog Data
	//{{AFX_DATA(CRegHolidayDlg)
	enum { IDD = IDD_REG_HOLIDAY };
//	CXPGroupBox	m_frInputInfo;
	CListCtrlEx	m_lcday;
	CListCtrlEx	m_lclist;
	CString	m_name;
	COleDateTime	m_date;
	CString	m_datename;
	CString	m_code;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegHolidayDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	CColorButton m_btnRegist;
	CColorButton m_btnModify;
	CColorButton m_btnDelete;
	CColorButton m_btnClose;
	CColorButton m_btnAddDate;
	CColorButton m_btnDelDate;	
	
	// Generated message map functions
	//{{AFX_MSG(CRegHolidayDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtRegist();
	afx_msg void OnBtClose();
	afx_msg void OnBtDelete();
	afx_msg void OnBtAddDate();
	afx_msg void OnBtDelDate();
	afx_msg void OnBtModify();
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnItemchangedLcDay(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtModifydate();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGHOLIDAYDLG_H__04F29B95_2AAF_4147_954B_2E836EECA46D__INCLUDED_)

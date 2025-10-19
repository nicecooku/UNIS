#if !defined(AFX_REGPAYMONEYDLG_H__32695CDE_1A16_40E7_8277_5E5B300B88DE__INCLUDED_)
#define AFX_REGPAYMONEYDLG_H__32695CDE_1A16_40E7_8277_5E5B300B88DE__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// RegPayMoneyDlg.h : header file
//

#include "EditFloat.h"

/////////////////////////////////////////////////////////////////////////////
// CRegPayMoneyDlg dialog

class CRegPayMoneyDlg : public CDialog
{
// Construction
public:
	CRegPayMoneyDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void RefreshData();
	bool GetMoneyInfoValue();
	bool IsRightFloatDigit(CWnd *pWnd, long digitPoint, LPCSTR strName);

// Dialog Data
	stMoneyInfo		mi;
	//{{AFX_DATA(CRegPayMoneyDlg)
	enum { IDD = IDD_REG_PAY_MONEY };
	CEditFloat	m_edMoney6;
	CEditFloat	m_edMoney5;
	CListCtrlEx	m_lclist;
	CXPGroupBox	m_frPayUnit;
	CXPGroupBox	m_frMoney;
	CXPGroupBox	m_frInputInfo;
	CColorButton	m_btRegist;
	CColorButton	m_btModify;
	CColorButton	m_btDelete;
	CColorButton	m_btClose;
	CEditFloat	m_edMoney4;
	CEditFloat	m_edMoney3;
	CEditFloat	m_edMoney2;
	CEditFloat	m_edMoney1;
	int		m_nPayUnit;
	double	m_dMoney1;
	double	m_dMoney2;
	double	m_dMoney3;
	double	m_dMoney4;
	CString	m_code;
	CString	m_name;
	double	m_dMoney6;
	double	m_dMoney5;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CRegPayMoneyDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CRegPayMoneyDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtClose();
	afx_msg void OnBtRegist();
	afx_msg void OnBtModify();
	afx_msg void OnBtDelete();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnItemchangedLcList(NMHDR* pNMHDR, LRESULT* pResult);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};
//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_REGPAYMONEYDLG_H__32695CDE_1A16_40E7_8277_5E5B300B88DE__INCLUDED_)

#if !defined(AFX_SETTAB4_H__9A07A31A_3B30_465F_A142_A10141B770C3__INCLUDED_)
#define AFX_SETTAB4_H__9A07A31A_3B30_465F_A142_A10141B770C3__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "colorbutton.h"
#include "XPGroupBox.h"
// SetTab4.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetTab4 dialog

class CSetTab4 : public CDialog
{
// Construction
public:
	CSetTab4(CWnd* pParent = NULL);   // standard constructor
	void ChangeControlStatus(BOOL status);
	void RefreshControls();
	void SetColorButton();
	void UpdateTab();
	void SetHoliday();

//	CXPGroupBox		m_frame1;
	CColorButton	m_btnSave;
	CColorButton	m_btnDelete;
	BYTE			m_holidaytmp[300];
// Dialog Data
	//{{AFX_DATA(CSetTab4)
	enum { IDD = IDD_SET_TERMINAL_CFG4 };
	CMonthCalCtrl	m_mcCalendar;
	CComboBox		m_cbHoliday;
	CListCtrl		m_lcHoliday;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetTab4)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetTab4)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnBtHolidaysave();
	afx_msg void OnItemchangedLcHoliday(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnBtHolidaydelete();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETTAB4_H__9A07A31A_3B30_465F_A142_A10141B770C3__INCLUDED_)

#if !defined(AFX_ACACCESSTIMEDLG_H__E6D53BA0_12C3_4A95_8A26_6081F76FB6C8__INCLUDED_)
#define AFX_ACACCESSTIMEDLG_H__E6D53BA0_12C3_4A95_8A26_6081F76FB6C8__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetAccessTimeDlg.h : header file
//
#include "ListCtrlView.h"
#include "RulerDayEx.h"

/////////////////////////////////////////////////////////////////////////////
// CSetAccessTimeDlg dialog

class CACAccessTimeDlg : public CDialog
{
// Construction
public:
	BYTE			m_Timezone[60*8];
//	CXPGroupBox		m_frmSchedule;
//	CXPGroupBox		m_frmHoliday;
	BYTE			procType;

	CColorButton	m_btnOk;
	CColorButton	m_btnCancel;	
public:
	CACAccessTimeDlg(CWnd* pParent = NULL);   // standard constructor
	void SetColorButton();
	void RefreshControls();	//by_sohn_20080714
// Dialog Data
	
	CRulerDayEx	m_rDay[10];
	//{{AFX_DATA(CSetAccessTimeDlg)
	enum { IDD = IDD_AC_ACCESSTIME };
	CComboBox	m_cbCode;
	CString	m_strCode;
	CString	m_strCodeName;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetAccessTimeDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetAccessTimeDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnSelchangeCbCode();	
	afx_msg void OnSelchangeCbTimezone(WPARAM wParam);
	virtual void OnOK();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_ACACCESSTIMEDLG_H__E6D53BA0_12C3_4A95_8A26_6081F76FB6C8__INCLUDED_)

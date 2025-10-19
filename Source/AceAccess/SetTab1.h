#if !defined(AFX_SETTAB1_H__A1809567_E5EE_4A75_A211_EB951E9011DB__INCLUDED_)
#define AFX_SETTAB1_H__A1809567_E5EE_4A75_A211_EB951E9011DB__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetTab1.h : header file
//
#include "XPGroupBox.h"
#include "colorbutton.h"

/////////////////////////////////////////////////////////////////////////////
// CSetTab1 dialog

class CSetTab1 : public CDialog
{
// Construction
public:
	CSetTab1(CWnd* pParent = NULL);   // standard constructor
	void ChangeControlStatus(BOOL status);
	void RefreshControls();
	void EnableSchedule(BOOL bEnable);
// Dialog Data
	//{{AFX_DATA(CSetTab1)
	enum { IDD = IDD_SET_TERMINAL_CFG1 };
	int		m_ilevel;
	int		m_vlevel;
	BOOL	m_autoenter;
	int		m_passback;
	int		m_idgubun;
	int		m_iLimitedLevel;
	int		m_volume;
	UINT	m_nIDSize;
	//}}AFX_DATA
//	CXPGroupBox		m_frmLevel;
//	CXPGroupBox		m_frmPassback;
//	CXPGroupBox		m_frmEtc;
// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetTab1)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetTab1)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETTAB1_H__A1809567_E5EE_4A75_A211_EB951E9011DB__INCLUDED_)

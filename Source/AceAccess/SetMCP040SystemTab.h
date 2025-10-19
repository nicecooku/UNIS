#if !defined(AFX_SETMCP040SYSTEMTAB_H__0A064D17_0C8F_4D6B_AE96_AE79AEAC5A23__INCLUDED_)
#define AFX_SETMCP040SYSTEMTAB_H__0A064D17_0C8F_4D6B_AE96_AE79AEAC5A23__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040SystemTab.h : header file
//
#include "MCP040Define.h"
/////////////////////////////////////////////////////////////////////////////
// CSetMCP040SystemTab dialog

class CSetMCP040SystemTab : public CDialog
{
// Construction
public:
	CSetMCP040SystemTab(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void ChangeControlStatus(BOOL status);
	void UpdateTab();

// Dialog Data 
	//{{AFX_DATA(CSetMCP040SystemTab)
	enum { IDD = IDD_SET_MCP040_CFG7 };
	BOOL	m_forceArm;
	BOOL	m_timeSync;
	BOOL	m_zoneReg;
	int		m_tid;
	int		m_lineTime;
	BOOL	m_insoplog;
	int		m_ConnectMode;
	BOOL	m_serverPassback;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040SystemTab)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040SystemTab)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040SYSTEMTAB_H__0A064D17_0C8F_4D6B_AE96_AE79AEAC5A23__INCLUDED_)

#if !defined(AFX_SETMCP040ZONETAB_H__0794272E_D01F_45E0_8C3E_B20C51A86541__INCLUDED_)
#define AFX_SETMCP040ZONETAB_H__0794272E_D01F_45E0_8C3E_B20C51A86541__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040ZoneTab.h : header file
//
#include "MCP040Define.h"
/////////////////////////////////////////////////////////////////////////////
// CSetMCP040ZoneTab dialog

class CSetMCP040ZoneTab : public CDialog
{
// Construction
public:
	CSetMCP040ZoneTab(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void ChangeControlStatus(BOOL status);
	void UpdateTab();


	int m_zoneIndex;
    __zoneconfig__               m_zone[8];


// Dialog Data
	//{{AFX_DATA(CSetMCP040ZoneTab)
	enum { IDD = IDD_SET_MCP040_CFG3 };
	int		m_znNum;
	CString	m_znName;
	int		m_znType;
	BOOL	m_znResp;
	BOOL	m_znDble;
	BOOL	m_bPartition1;
	BOOL	m_bPartition2;
	BOOL	m_bPartition3;
	BOOL	m_bPartition4;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040ZoneTab)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040ZoneTab)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtZNApply();
	afx_msg void OnSelchangeCbZoneIndex();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040ZONETAB_H__0794272E_D01F_45E0_8C3E_B20C51A86541__INCLUDED_)

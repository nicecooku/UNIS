#if !defined(AFX_SETMCP040DOORTAB_H__198BBCD2_2FD6_42CE_90D4_981954C8D942__INCLUDED_)
#define AFX_SETMCP040DOORTAB_H__198BBCD2_2FD6_42CE_90D4_981954C8D942__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040DoorTab.h : header file
//
#include "MCP040Define.h"
/////////////////////////////////////////////////////////////////////////////
// CSetMCP040DoorTab dialog

class CSetMCP040DoorTab : public CDialog
{
// Construction
public:
	CSetMCP040DoorTab(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void ChangeControlStatus(BOOL status); 
	void UpdateTab();

	int m_doorIndex;
    __doorOptions__              m_door[4]; 


// Dialog Data
	//{{AFX_DATA(CSetMCP040DoorTab)
	enum { IDD = IDD_SET_MCP040_CFG5 };
	int		m_drZone;
	BOOL	m_forcedEnabled;
	int		m_otlWarn;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040DoorTab)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040DoorTab)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtDoorApply();
	afx_msg void OnSelchangeCbDoorIndex();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040DOORTAB_H__198BBCD2_2FD6_42CE_90D4_981954C8D942__INCLUDED_)

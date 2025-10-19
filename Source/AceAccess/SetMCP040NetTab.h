#if !defined(AFX_SETMCP040NETTAB_H__F157A330_C4F5_4930_AA62_1AD4ABCEBC3C__INCLUDED_)
#define AFX_SETMCP040NETTAB_H__F157A330_C4F5_4930_AA62_1AD4ABCEBC3C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMCP040NetTab.h : header file
//
#include "MCP040Define.h"
/////////////////////////////////////////////////////////////////////////////
// CSetMCP040NetTab dialog

class CSetMCP040NetTab : public CDialog
{
// Construction
public:
	CSetMCP040NetTab(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
	void ChangeControlStatus(BOOL status);
	void UpdateTab();
	void OnNetworkMode();
	void ChangeNetworkMode();

	//netInfo  m_netinfo;
// Dialog Data
	//{{AFX_DATA(CSetMCP040NetTab)
	enum { IDD = IDD_SET_MCP040_CFG6 };
	CIPAddressCtrl	m_dhcpSubnet;
	CIPAddressCtrl	m_dhcpGw;
	CIPAddressCtrl	m_dhcpCip;
	CIPAddressCtrl	m_subnet; 
	CIPAddressCtrl	m_sip;
	CIPAddressCtrl	m_gw;
	CIPAddressCtrl	m_cip;
	int		m_sport;
	int		m_staticip;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMCP040NetTab)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMCP040NetTab)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMCP040NETTAB_H__F157A330_C4F5_4930_AA62_1AD4ABCEBC3C__INCLUDED_)

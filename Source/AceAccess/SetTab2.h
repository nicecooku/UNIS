#if !defined(AFX_SETTAB2_H__9EB27A07_0AC4_4BBE_9BFF_DE95D1AA1B1B__INCLUDED_)
#define AFX_SETTAB2_H__9EB27A07_0AC4_4BBE_9BFF_DE95D1AA1B1B__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "XPGroupBox.h"
// SetTab2.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetTab2 dialog

class CSetTab2 : public CDialog
{
// Construction
public:
	CSetTab2(CWnd* pParent = NULL);   // standard constructor
	void ChangeControlStatus(BOOL status);
	void RefreshControls();
	void UpdateTab();
	
//	CXPGroupBox		m_frame1;
//	CXPGroupBox		m_frame2;
//	CXPGroupBox		m_frame3;
	
// Dialog Data
	//{{AFX_DATA(CSetTab2)
	enum { IDD = IDD_SET_TERMINAL_CFG2 };
	CComboBox	m_cbConnect;
	CComboBox	m_cbWork;
	CIPAddressCtrl	m_ctlSIP;
	CIPAddressCtrl	m_ctlTIP;
	CIPAddressCtrl	m_ctlTGateway;
	CIPAddressCtrl	m_ctlTSubnet;
	int		m_staticip;
	UINT	m_nPort;
	CString	m_strName;
	int				m_Connect;
	int				m_Work;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetTab2)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetTab2)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	afx_msg void OnNetworkMode();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETTAB2_H__9EB27A07_0AC4_4BBE_9BFF_DE95D1AA1B1B__INCLUDED_)

#if !defined(AFX_CCTVLOGONDLG_H__3B8B041B_BF1C_43EA_A8AE_1F01AF17972C__INCLUDED_)
#define AFX_CCTVLOGONDLG_H__3B8B041B_BF1C_43EA_A8AE_1F01AF17972C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// CCTVLogonDlg.h : header file
//

#include "CCTVConfigDlg.h"
class CCCTVConfigDlg;
/////////////////////////////////////////////////////////////////////////////
// CCCTVLogonDlg dialog

class CCCTVLogonDlg : public CDialog
{
// Construction
public:
	CCCTVLogonDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();
// Dialog Data
	//{{AFX_DATA(CCCTVLogonDlg)
	enum { IDD = IDD_CCTV_LOGON };
	CIPAddressCtrl	m_ctrlIPAddr;
	CString	m_strConnectID;
	CString	m_strConnectPort;
	CString	m_strConnectPwd;
	//}}AFX_DATA

	CString m_strConnectIP;

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CCCTVLogonDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CCCTVLogonDlg)
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	virtual BOOL OnInitDialog();
	virtual void OnOK();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CCTVLOGONDLG_H__3B8B041B_BF1C_43EA_A8AE_1F01AF17972C__INCLUDED_)

#if !defined(AFX_CONNECTSERVERDLG_H__A7695406_AF75_45D1_9F3A_6B6AC098E0C3__INCLUDED_)
#define AFX_CONNECTSERVERDLG_H__A7695406_AF75_45D1_9F3A_6B6AC098E0C3__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ConnectServerDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CConnectServerDlg dialog

class CConnectServerDlg : public CDialog
{
// Construction
public:
	CString m_ipStr;
	CConnectServerDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();	//by_sohn_20080714

// Dialog Data
	//{{AFX_DATA(CConnectServerDlg)
	enum { IDD = IDD_CONNECT_SERVER };
	CIPAddressCtrl	m_ip;
	CEdit	m_ctlmsg;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CConnectServerDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CConnectServerDlg)
	virtual BOOL OnInitDialog();
	virtual void OnOK();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CONNECTSERVERDLG_H__A7695406_AF75_45D1_9F3A_6B6AC098E0C3__INCLUDED_)

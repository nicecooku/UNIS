#if !defined(AFX_CONNECTDATABASEDLG_H__F79C22DC_E740_4226_9ED1_03EBD757F673__INCLUDED_)
#define AFX_CONNECTDATABASEDLG_H__F79C22DC_E740_4226_9ED1_03EBD757F673__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ConnectDatabaseDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CConnectDatabaseDlg dialog

class CConnectDatabaseDlg : public CDialog
{
// Construction
public:
	CConnectDatabaseDlg(CWnd* pParent = NULL);   // standard constructor
	void RefreshControls();


// Dialog Data
	//{{AFX_DATA(CConnectDatabaseDlg)
	enum { IDD = IDD_CONNECT_DATABASE };
	CIPAddressCtrl	m_aceServerIP;
	CIPAddressCtrl	m_udbServerIP;
	long	m_udbServerPort;
	long	m_aceServerPort;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CConnectDatabaseDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CConnectDatabaseDlg)
	virtual BOOL OnInitDialog();
	virtual void OnCancel();
	virtual void OnOK();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CONNECTDATABASEDLG_H__F79C22DC_E740_4226_9ED1_03EBD757F673__INCLUDED_)

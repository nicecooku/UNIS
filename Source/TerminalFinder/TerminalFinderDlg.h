// TerminalFinderDlg.h : header file
//

#if !defined(AFX_TERMINALFINDERDLG_H__6DCE0CCA_8BA8_489B_9617_F74A35AC46A7__INCLUDED_)
#define AFX_TERMINALFINDERDLG_H__6DCE0CCA_8BA8_489B_9617_F74A35AC46A7__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CTerminalFinderDlg dialog
#include "ListCtrlEx.h"
#include "UDPSock.h"	// Added by ClassView
#include "PreDef.h"

class CTerminalFinderDlg : public CDialog
{
// Construction
public:
	TERMINAL_BASIC_INFO* GetTerminalInfo(long TerminalID);
	void ProcessReceiveData(BYTE* pRecvData, int RecvLen);
	void InsertTerminalToList(TERMINAL_BASIC_INFO* pBasic);
	CPtrList			m_lstTerminal;
	CUDPSock			m_udpSendAll;
	CUDPSock			m_udpSend;
	CUDPSock			m_udpRecv;
	long				m_selTerminal;
	CTerminalFinderDlg(CWnd* pParent = NULL);	// standard constructor

// Dialog Data
	//{{AFX_DATA(CTerminalFinderDlg)
	enum { IDD = IDD_TERMINALFINDER_DIALOG };
	CButton	m_chkLocking;
	CButton	m_chkNewPassword;
	CStatic	m_ctlMsg;
	CIPAddressCtrl	m_ctlServerIP;
	CIPAddressCtrl	m_ctlGateway;
	CIPAddressCtrl	m_ctlSubnetmask;
	CIPAddressCtrl	m_ctlTerminalIP;
	CListCtrlEx	m_lcTerminal;
	int		m_ipType;
	CString	m_strTerminalID;
	CString	m_strPort;
	CString	m_strSiteKey;
	CString	m_strPassword;
	CString	m_strNewPassword;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CTerminalFinderDlg)
	public:
	virtual BOOL DestroyWindow();
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CTerminalFinderDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnBtSearch();
	afx_msg void OnClickListTerminal(NMHDR* pNMHDR, LRESULT* pResult);
	afx_msg void OnNetworkMode();
	afx_msg void OnBtApply();
	afx_msg void OnChkLocking();
	afx_msg void OnChkNewPwd();
	//}}AFX_MSG
	afx_msg LRESULT OnUDPSocketRecv(WPARAM wParam, LPARAM lParam);

	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_TERMINALFINDERDLG_H__6DCE0CCA_8BA8_489B_9617_F74A35AC46A7__INCLUDED_)

#if !defined(AFX_SETDDNSDLG_H__1E7CAA02_9523_4BD4_85B5_3608A35F3855__INCLUDED_)
#define AFX_SETDDNSDLG_H__1E7CAA02_9523_4BD4_85B5_3608A35F3855__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetDDNSDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetDDNSDlg dialog

class CSetDDNSDlg : public CDialog
{
// Construction
public:
	CSetDDNSDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CSetDDNSDlg)
	enum { IDD = IDD_SET_DDNS };
	CStatic	m_ctlMsg;
	CButton	m_chkIsUse;
	CComboBox	m_cbUpdate;
	CString	m_strContractNo;
	CString	m_strUpdateTerm;
	CString	m_strHostName;
	//}}AFX_DATA

public:

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetDDNSDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetDDNSDlg)
	afx_msg void OnApply();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	virtual BOOL OnInitDialog();
	afx_msg void OnTimer(UINT nIDEvent);
	afx_msg void OnChUse();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnInitialize();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETDDNSDLG_H__1E7CAA02_9523_4BD4_85B5_3608A35F3855__INCLUDED_)

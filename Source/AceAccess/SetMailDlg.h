#if !defined(AFX_SETMAILDLG_H__98900325_C398_476B_89BA_B8B2F2C18ECA__INCLUDED_)
#define AFX_SETMAILDLG_H__98900325_C398_476B_89BA_B8B2F2C18ECA__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMailDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetMailDlg dialog

class CSetMailDlg : public CDialog
{
// Construction
public:
	CSetMailDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void RefreshControls();	
	bool GetMailConfig();
	bool SetMailConfig();
// Dialog Data
	//{{AFX_DATA(CSetMailDlg)
	enum { IDD = IDD_SET_MAIL };
	CXPGroupBox	m_frMailSelect;
	CXPGroupBox	m_frMailConfig;
	CColorButton	m_btnModify;
	BOOL	m_bDoorPick;
	BOOL	m_bLockError;
	BOOL	m_bNotClose;
	BOOL	m_bDisconnect;
	BOOL	m_bEmergency;
	BOOL	m_bExternal;
	BOOL	m_bMailFlag;
	CString	m_sBCC;
	CString	m_sCC;
	CString	m_sFROM;
	CString	m_sID;
	UINT	m_nPort;
	CString	m_sPWD;
	CString	m_sSender;
	CString	m_sServer;
	CString	m_sTO;
	BOOL	m_bCoverOpen;
	BOOL	m_bBlacklist;
	BOOL	m_bCounterError;
	BOOL	m_bTailGate;
	BOOL	m_bMatchingFail;
	BOOL	m_bAttachPicture;
	UINT	m_nSecurity;
	BOOL	m_bDuressFinger;
	//}}AFX_DATA

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMailDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMailDlg)
	virtual BOOL OnInitDialog();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);	
	afx_msg void OnBtModify();
	afx_msg void OnChMailFlag();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMAILDLG_H__98900325_C398_476B_89BA_B8B2F2C18ECA__INCLUDED_)

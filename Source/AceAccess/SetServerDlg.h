#if !defined(AFX_SETSERVERDLG_H__49013868_7D2F_46F4_B351_F1DC8BBE0E2C__INCLUDED_)
#define AFX_SETSERVERDLG_H__49013868_7D2F_46F4_B351_F1DC8BBE0E2C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

// SetServerDlg.h : header file
//

bool DBGetServerConfig();
bool DBSetServerConfig();
/////////////////////////////////////////////////////////////////////////////
// CSetServerDlg dialog

struct stUserinfo
{
	long	id;
	char	remotePwd[64+1];	
};


class CSetServerDlg : public CDialog
{ 
// Construction
public:
	CSetServerDlg(CWnd* pParent = NULL);   // standard constructor
	CWnd	*pDlg; // Parent Dlg
	void SetColorButton();
	void RefreshControls();	//by_sohn_20080714

	CString m_strInitDir;
	CString m_strFingerOrder;

	BOOL	m_origEncryptedUserinfo;

// Dialog Data
	//{{AFX_DATA(CSetServerDlg)
	enum { IDD = IDD_SET_SERVER };
	CComboBox	m_cbTemplateFormat;
	CString	m_regFpNum;
	UINT	m_PollTime;
	UINT	m_tSockPort;
	long	m_tidCipher;
	long	m_uidCipher;
	long	m_uniqueCipher;
	BOOL	m_savemode;
	BOOL	m_autoup;
	BOOL	m_uniqueType;
	BOOL	m_regSameFp;
	CString	m_strPicPath;
	CString	m_strPicPath2;
	BOOL	m_doorevent;
	BOOL	m_chkSaveAuthorizedFinger;
	BOOL	m_chkSaveUnauthorizedFinger;
	CString	m_strFingerPath;
	BOOL	m_chkIsUserOverwrite;
	BOOL	m_transPicture;
	BOOL	m_bAutoUserDown;
	BOOL	m_autodown;
	BOOL	m_blacklist;
	UINT	m_accessLogDays;
	UINT	m_eventLogDays;
	UINT	m_cmdDownDays;
	BOOL	m_authData;
	BOOL	m_fillFingerEmploye;
	CString	m_downFpNum;
	UINT	m_blockingTime;
	BOOL	m_encryptedPacket;
	UINT	m_minVid;
	UINT	m_maxVid;
	BOOL	m_bUseVID;
	BOOL	m_encryptedUserinfo;
	BOOL	m_adminRestrict;
	BOOL	m_defaultNotAccess;
	//}}AFX_DATA
	CColorButton m_btnModify;
	CColorButton m_btnCancel;

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetServerDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	
	// Generated message map functions
	//{{AFX_MSG(CSetServerDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnBtModify();
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtPicturePathFind();
	afx_msg void OnBtPicturePathFind2();
	afx_msg void OnBtFingerprintFind();
	afx_msg void OnBtResetServerConnect();
	afx_msg void OnBtSetFingerOrder();
	afx_msg void OnBtSetDdns();
	afx_msg void OnChVidRange();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETSERVERDLG_H__49013868_7D2F_46F4_B351_F1DC8BBE0E2C__INCLUDED_)

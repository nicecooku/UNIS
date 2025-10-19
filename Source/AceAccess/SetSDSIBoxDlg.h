#if !defined(AFX_SETSDSIBOXDLG_H__594AF44C_ED2D_4843_B13E_6CE3DF98DDFE__INCLUDED_)
#define AFX_SETSDSIBOXDLG_H__594AF44C_ED2D_4843_B13E_6CE3DF98DDFE__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetSDSIBoxDlg.h : header file
//

/////////////////////////////////////////////////////////////////////////////
// CSetSDSIBoxDlg dialog

typedef struct pk_ini_keyinfo
{
	char AppName[64];
	char KeyName[64];
	char KeyValue[64];
	BYTE Reserved[64];
} PK_INI_KEYINFO;

typedef struct pk_sds_ibox_config
{
	long KeyInfoNum;
	BYTE Reserved[4];
	PK_INI_KEYINFO KeyInfo[24];
	
} PK_SDS_IBOX_CONFIG;


typedef struct sds_monitering_data
{
	BYTE IsChanged;
	BYTE udbState;
	BYTE extState;
	BYTE svrState;
	BYTE pcState;
	BYTE Reserved[23];
} SDS_MONITORING_DATA;

#define CMD_SDS_IBOX_INFO				0xDE
#define CMD_SDS_MONITORING				0xDD

class CSetSDSIBoxDlg : public CDialog
{
// Construction
public:
	void SetIBoxConfig(PK_SDS_IBOX_CONFIG* pKeyInfo);
	void GetIBoxConfig(void);
	CSetSDSIBoxDlg(CWnd* pParent = NULL);   // standard constructor
	CString m_strTerminal;
	long	m_TerminalID;
	short	m_ClientID;
	BYTE	m_cmdType;
	BYTE	m_cmdPara;

// Dialog Data
	//{{AFX_DATA(CSetSDSIBoxDlg)
	enum { IDD = IDD_SET_IBOX_SDS };
	CStatic	m_ctmsg;
	CComboBox	m_cbVoice;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetSDSIBoxDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetSDSIBoxDlg)
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg HBRUSH OnCtlColor(CDC* pDC, CWnd* pWnd, UINT nCtlColor);
	afx_msg void OnBtSetVoice();
	afx_msg void OnBtSetS1();
	afx_msg void OnBtSetRfid();
	virtual BOOL OnInitDialog();
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETSDSIBOXDLG_H__594AF44C_ED2D_4843_B13E_6CE3DF98DDFE__INCLUDED_)

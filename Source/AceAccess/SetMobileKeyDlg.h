#if !defined(AFX_SETMOBILEKEYDLG_H__FF8AC406_D032_4DF3_B5E7_CF58DAB24F86__INCLUDED_)
#define AFX_SETMOBILEKEYDLG_H__FF8AC406_D032_4DF3_B5E7_CF58DAB24F86__INCLUDED_

#include "..\COMMON\CRYPTOGRAPHY\SEED256\SEED256.h"	// Added by ClassView
#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SetMobileKeyDlg.h : header file
//


#include "../Common/TimeZoneInformation/TimeZoneInformation.h"

/////////////////////////////////////////////////////////////////////////////
// CSetMobileKeyDlg dialog

//-- Status
#define		STATUS_MOBILE_KEY_NORMAL						0
#define		STATUS_MOBILE_KEY_NOT_LOGIN						(0x00000001)
#define		STATUS_MOBILE_KEY_FAIL_LOGIN					(0x00000002)
#define		STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO			(0x00000004)
#define		STATUS_MOBILE_KEY_NOT_GET_SERVERKEY				(0x00000008)
#define		STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY			(0x00000010)
#define		STATUS_MOBILE_KEY_NOT_REGIST					(0xF0000000)

#define		ACSERVER_ERROR_NONE								0
#define		ACSERVER_ERROR_MOBILEKEY_NOT_SUPPORT			1
#define		ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL			2
#define		ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL				3
#define		ACSERVER_ERROR_MOBILEKEY						4
#define		ACSERVER_ERROR_MOBILEKEY_INIT_FAIL				5

class CSetMobileKeyDlg : public CDialog
{
	char d_serverdns[ACDB_MAX_DNS_NAME_LEN + 1];				long l_serverdns;
	char d_clientID[ACDB_MAX_MOBILEKEY_CLIENT_ID_LEN + 1];		long l_clientID;
	char d_secret[ACDB_MAX_MOBILEKEY_CLIENT_SECRET_LEN + 1];	long l_secret;
	char d_email[ACDB_MAX_MOBILEKEY_USER_EMAIL_LEN + 1];		long l_email;
//	char d_username[ACDB_MAX_MOBILEKEY_USER_NAME_LEN + 1];		long l_username;
	char d_password[ACDB_MAX_MOBILEKEY_USER_PASSWORD_LEN + 1];	long l_password;
	char d_countrycode[SIZE_COUNTRYCODE + 1];					long l_countrycode;
	char d_phone[ACDB_MAX_MOBILEKEY_PHONE_LEN + 1];				long l_phone;
//	char d_servername[ACDB_MAX_MOBILEKEY_SERVER_NAME_LEN + 1];	long l_servername;
	char d_macaddr[SIZE_MAC_ADDR + 1];							long l_macaddr;
	char d_timezone[SIZE_UTCZONE + 1];							long l_timezone;
	char d_sitecode[SIZE_SITECODE + 1];							long l_sitecode;

	long    d_tzBias;						long l_tzBias;
	long    d_tzIndex;						long l_tzIndex;
	char	d_tzKeyName[100];				long l_tzKeyName;

// Construction
	MOBILE_KEY_SETUP mks;
public:

	CTimeZoneInformation m_objTzi;
	TIME_ZONE_INFORMATION m_tziNative;

	void RequestStatus();
	BOOL CheckValidation();
	void RefreshControls();
	void GetDataFromDB();
	void GetAdminInfo();
	BYTE UpdateDBMobileKeyRegAdmin();
	void InitData();
	CSetMobileKeyDlg(CWnd* pParent = NULL);   // standard constructor

// Dialog Data
	//{{AFX_DATA(CSetMobileKeyDlg)
	enum { IDD = IDD_SET_MOBILEKEY };
	CComboBox	m_cbTimeZone;
	CString	m_CountryCode;
	CString	m_EMail;
	CString	m_Name;
	CString	m_Password;
	CString	m_Phone;
	CString	m_ServerDNS;
	CString	m_SiteCode;
	CString	m_Secret;
	//}}AFX_DATA


// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CSetMobileKeyDlg)
	public:
	virtual BOOL PreTranslateMessage(MSG* pMsg);
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:

	// Generated message map functions
	//{{AFX_MSG(CSetMobileKeyDlg)
	afx_msg void OnBtnReq();
	virtual BOOL OnInitDialog();
	afx_msg void OnDestroy();
	afx_msg LRESULT OnSocketReceive(BYTE* rcvBuf, long rcvLen);
	afx_msg void OnBtnClose();
	afx_msg void OnBtnUnregist();
	afx_msg void OnBtnRetry();
	afx_msg void OnSelchangeCbTimezone();
	afx_msg void OnBtnRenewalList();
	afx_msg void OnBtnMod();
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SETMOBILEKEYDLG_H__FF8AC406_D032_4DF3_B5E7_CF58DAB24F86__INCLUDED_)

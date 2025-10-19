// MobileKeyProcessor.h: interface for the CMobileKeyProcessor class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_MOBILEKEYPROCESSOR_H__61FEE770_A72F_4C48_9771_25D49E7AD371__INCLUDED_)
#define AFX_MOBILEKEYPROCESSOR_H__61FEE770_A72F_4C48_9771_25D49E7AD371__INCLUDED_

#include "..\COMMON\CRYPTOGRAPHY\SEED256\SEED256.h"	// Added by ClassView
#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


//-- Status
#define		STATUS_MOBILE_KEY_NORMAL						0
#define		STATUS_MOBILE_KEY_NOT_LOGIN						(0x00000001)
#define		STATUS_MOBILE_KEY_NOT_GET_SERVERKEY				(0x00000002)
//#define		STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY			(0x00000010)
//#define		STATUS_MOBILE_KEY_NOT_REGIST					(0xF0000000)


#define		ACSERVER_ERROR_NONE								0
#define		ACSERVER_ERROR_MOBILEKEY_NOT_SUPPORT			1
#define		ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL			4
#define		ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL				5
#define		ACSERVER_ERROR_MOBILEKEY_INIT_FAIL				6


#define		ACDBSVR_ERR_NONE 0

#include "HttpManagerEx.h"

#include "./JSon/JSon/json.h"



class CMobileKeyProcessor  
{
	CString m_strUrlPath;
	char m_ServerDNS[ACDB_MAX_DNS_NAME_LEN + 1];					//서버 주소
	char m_ClientID[ACDB_MAX_MOBILEKEY_CLIENT_ID_LEN + 1];			//클라이언트 ID
	char m_ClientSecret[ACDB_MAX_MOBILEKEY_CLIENT_SECRET_LEN + 1];	//클라이언트 비밀키값
	char m_UserEMail[ACDB_MAX_MOBILEKEY_USER_EMAIL_LEN + 1];		//관리자 이메일	
	char m_UserPassword[ACDB_MAX_MOBILEKEY_USER_PASSWORD_LEN + 1];	//관리자패스워드
	char m_CountryCode[SIZE_COUNTRYCODE + 1];						//국가코드
	char m_PhoneNo[ACDB_MAX_MOBILEKEY_PHONE_LEN + 1];				//전화번호
	char m_SiteCode[SIZE_SITECODE];								//사이트코드
	char m_TimeZone[SIZE_UTCZONE];								//단말기 타임존(UNIS 서버)
	char m_Company[100 + 1];									//고객사명
	char m_Country[SIZE_CODE4 + 1];								//국가코드명(KR)
	long m_nSiteCode;	

public:
	void UpdateAdminInfo();
	DWORD GetAdminInfo(const char * userno);
	void UpdateSiteCode(LPCTSTR sitecode);
	void SetLoginAccount(char * email, char * password);
	DWORD RegSales(char * serial);
	void SetAdminInfo(MOBILE_KEY_SETUP *pAdminInfo);
	void GetLogonInfo(MOBILE_KEY_SETUP *pAdminInfo);
	DWORD CheckValidateMobileKey(LPCTSTR keyno);
	PK_MKEY_ISSUELOG * GetIssueLog(LPCTSTR sUUID, PK_MKEY_ISSUELOG *pIssueLog, int *nSize);
	DWORD CompareSynch(LPCTSTR keycode, PK_MKEY_MANUAL_UPDATE *pImkeyInfo);
	DWORD GetStatus();
	DWORD ManualRenewal(PK_MKEY_MANUAL_UPDATE mkey_manual_update);
	DWORD AutoUpdateSet(CString strList);
	CString m_strAutoUpdateList;
	const char * GetSiteCode();
	const char * GetTerminalName();
	DWORD GetAutoRenewList(long nClientID, PK_MKEY_AUTORENEW_SEARCH mkey_autorenew_search);
	DWORD MobileKeyDiscard(LPCTSTR sMobileKey);
	const char * GetSendServerKey();
	void SendStatus();	
	DWORD UnregAdmin(MOBILE_KEY_SETUP *pMobileKeySetup);
	DWORD DeleteTerminal();
	DWORD MobileKeyDownloadByNo(char *szUserID, char *szPhoneNo, const char *szAuthNo);
	DWORD RegTerminal(MOBILE_KEY_SETUP * pMobileKeySetup);
	//BYTE UpdateUserMobileKeyInfo(char *pUserID, int nIssueCount, const char* key);
	BYTE UpdateUserMobileKeyInfo(USER_DATA *pUserData, long nUserID, int nIssueCount, const char *keyCode, const char *keyno);
	void DBSaveUserMobileKeyInfo(USER_MOBILE_KEY_INFO *pUserMobileKeyInfo);
	DATE GetDateFromString( const char* szDate, bool bHour, bool bMinute, bool bSecond );
	void MakeDBUserMobileKeyInfo( Json::Value* pValue, USER_MOBILE_KEY_INFO* pMobileKeyInfo );
	DWORD SendMobileKeyToUser(USER_DATA *pUserdata, SEND_MOBILEKEY_TO_USER_INFO *pSendInfo);
	BYTE ASCII2HEX(const char *str);
	DWORD CheckStatus();
	DWORD MakeTerminalMobileKey();
	DWORD GetServerKey();
	DWORD GetTerminalInfo();
	DWORD LoginAdmin();
	DWORD LogOutAdmin();
	BYTE GetMobileKeySetting();	

	DWORD GetErrorCode(Json::Value *pRoot, std::string *strDescription);
	DWORD RegAdmin(MOBILE_KEY_SETUP *pMobileKeySetup);
	DWORD ChangeAdmin(MOBILE_KEY_SETUP *pMobileKeySetup);
	DWORD DeleteAdmin();
	void MakeDefaultHeader(UINT nParamSize, BOOL bAccessToken = TRUE );
	DWORD RefreshAccessToken(BOOL bIgnore = FALSE);
	DWORD GetAccessToken();
	void ReqProc();
	void StartThread();
	BOOL Initialize();
	CMobileKeyProcessor(CMainFrame& rMain);
	virtual ~CMobileKeyProcessor();
	
	int m_nRetryCount;
	long			m_nClientID;

	BOOL			m_bManualLogOut;
	
	std::string m_RefreshToken;
private:

	CMainFrame&			m_rMain;

	std::string m_LogonDt;
	
//	std::string m_SiteCode;
	std::string m_UserNo;
	std::string m_TerminalNo;
	std::string m_Timezone;

	std::string m_ServerKey;
	std::string m_SignKey;

	std::string m_RegSales;

//	MOBILE_KEY_SETUP m_stMobileKeySetupInfo;
	PK_MKEY_INFO m_stTerminalMobileKeyInfo;

	std::string m_AccessToken;
//	std::string m_RefreshToken;

	CHttpManagerEx m_httpManager;
	time_t m_timeAccessTokenExpire;
	BOOL m_bMakeTerminalMobileKey;
	BOOL m_bReady;
	DWORD m_dwStatus;
	BOOL m_bInit;
	HANDLE m_hReqThread;
	BOOL m_bThreadRun;
	CRITICAL_SECTION		m_cs;
};

//extern CMobileKeyProcessor *g_pMobileKeyProcessor;

#endif // !defined(AFX_MOBILEKEYPROCESSOR_H__61FEE770_A72F_4C48_9771_25D49E7AD371__INCLUDED_)

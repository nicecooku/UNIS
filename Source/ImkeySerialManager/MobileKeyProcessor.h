// MobileKeyProcessor.h: interface for the CMobileKeyProcessor class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_MOBILEKEYPROCESSOR_H__F2867F86_F44C_4F56_93A0_DA7F787039B6__INCLUDED_)
#define AFX_MOBILEKEYPROCESSOR_H__F2867F86_F44C_4F56_93A0_DA7F787039B6__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000


//-- Status
#define		STATUS_MOBILE_KEY_NORMAL						0
#define		STATUS_MOBILE_KEY_NOT_LOGIN						(0x00000001)
//#define		STATUS_MOBILE_KEY_FAIL_LOGIN					(0x00000002)
//#define		STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO			(0x00000004)
//#define		STATUS_MOBILE_KEY_NOT_GET_SERVERKEY				(0x00000008)
//#define		STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY			(0x00000010)
//#define		STATUS_MOBILE_KEY_NOT_REGIST					(0xF0000000)

#define		ACSERVER_ERROR_NONE								0
#define		ACSERVER_ERROR_MOBILEKEY_NOT_SUPPORT			1
#define		ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL			2
#define		ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL				3
//#define		ACSERVER_ERROR_MOBILEKEY						4
#define		ACSERVER_ERROR_MOBILEKEY_INIT_FAIL				5

#define		ACDBSVR_ERR_NONE 0


#include "HttpManagerEx.h"
#include "./Json/Json/json.h"
#include "..\COMMON\CRYPTOGRAPHY\SEED256\SEED256.h"	// Added by ClassView

class CMobileKeyProcessor  
{


	CHttpManagerEx m_httpManager;
	CRITICAL_SECTION		m_cs;
	CMainFrame &		m_rMain;
	BOOL m_bThreadRun;
	int m_nRetryCount;
	HANDLE m_hReqThread;
	DWORD m_dwStatus;
	BOOL m_bInit;
	time_t m_timeAccessTokenExpire;

	CString m_strUrlPath;
	char m_ServerDNS[ACDB_MAX_DNS_NAME_LEN + 1];					//서버 주소
	char m_ClientID[ACDB_MAX_MOBILEKEY_CLIENT_ID_LEN + 1];			//클라이언트 ID
	char m_ClientSecret[ACDB_MAX_MOBILEKEY_CLIENT_SECRET_LEN + 1];	//클라이언트 비밀키값
	char m_UserEMail[ACDB_MAX_MOBILEKEY_USER_EMAIL_LEN + 1];		//관리자 이메일
	char m_UserPassword[ACDB_MAX_MOBILEKEY_USER_PASSWORD_LEN + 1];	//관리자패스워드
	char m_CountryCode[SIZE_COUNTRYCODE + 1];						//국가코드
	char m_PhoneNo[ACDB_MAX_MOBILEKEY_PHONE_LEN + 1];				//전화번호
	char m_SiteCode[SIZE_SITECODE + 1];								//사이트코드
	char m_TimeZone[SIZE_UTCZONE];								//단말기 타임존(UNIS 서버)
	
	std::string m_UserNo;
	std::string m_AdminEmail;
	std::string m_LogonDt;
	std::string m_RegSales;

public:
	std::string m_AccessToken;
	std::string m_RefreshToken;

	DWORD GetStatus();
	DWORD LoginAdmin();
	void GetMobileKeySetting();
	DWORD UploadOrderList(char *pOrderList);
	DWORD GetErrorCode(Json::Value *pRoot, std::string *strDescription);
	DWORD UploadPartnerList(char *pPartnerList);
	void MakeDefaultHeader(UINT nParamSize, BOOL bAccessToken = TRUE);
	BOOL RefreshAccessToken();
	BOOL Initialize();
	void ReqProc();
	void StartThread();
	CMobileKeyProcessor(CMainFrame& rMain);
	virtual ~CMobileKeyProcessor();

};

#endif // !defined(AFX_MOBILEKEYPROCESSOR_H__F2867F86_F44C_4F56_93A0_DA7F787039B6__INCLUDED_)

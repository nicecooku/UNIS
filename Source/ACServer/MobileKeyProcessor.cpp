	// MobileKeyProcessor.cpp: implementation of the CMobileKeyProcessor class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "ACServer.h"
#include "MobileKeyProcessor.h"
#include "../Common/UCSocketClient/UCSocketClientType.h"
#include "Util.h"
#include "User.h"

#include "TerminalSocketPool.h"
//CMobileKeyProcessor *g_pMobileKeyProcessor;

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CMobileKeyProcessor::CMobileKeyProcessor(CMainFrame& rMain): m_rMain(rMain)
{
	InitializeCriticalSection(&m_cs);
	m_bInit = FALSE;
	m_bReady = FALSE;
	m_bMakeTerminalMobileKey = FALSE;
	m_timeAccessTokenExpire = 0;
	m_bThreadRun = FALSE;
	m_hReqThread = NULL;
	m_AccessToken = "";
	m_nRetryCount = 0;
	m_nClientID = 0;

//	m_strUrlPath = "";
	m_strUrlPath = theApp.szMobileKeyUrl;

//	memset(&m_stMobileKeySetupInfo, 0x00, sizeof(m_stMobileKeySetupInfo));
	memset(&m_ServerDNS, 0x00, sizeof(m_ServerDNS));
	memset(&m_ClientID, 0x00, sizeof(m_ClientID));
	memset(&m_ClientSecret, 0x00, sizeof(m_ClientSecret));
	memset(&m_UserEMail, 0x00, sizeof(m_UserEMail));
	memset(&m_UserPassword, 0x00, sizeof(m_UserPassword));
	memset(&m_CountryCode, 0x00, sizeof(m_CountryCode));
	memset(&m_PhoneNo, 0x00, sizeof(m_PhoneNo));
	memset(&m_SiteCode, 0x00, sizeof(m_SiteCode));
	memset(&m_TimeZone, 0x00, sizeof(m_TimeZone));

	m_dwStatus = STATUS_MOBILE_KEY_NOT_LOGIN | /*STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO | */ STATUS_MOBILE_KEY_NOT_GET_SERVERKEY /*| STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY*/;

	m_bManualLogOut = FALSE;

	StartThread();
}

CMobileKeyProcessor::~CMobileKeyProcessor()
{	
	m_bThreadRun = FALSE;
	m_httpManager.Close();
	DeleteCriticalSection(&m_cs);
}

BOOL CMobileKeyProcessor::Initialize()
{
	DWORD dwRet = ACDBSVR_ERR_NONE;

	// DB로 부터 Mobile Setup 정보를 가져옴
	
// 	dwRet = g_pDataManager->GetMobileKeySetting( &m_stMobileKeySetupInfo );
// 	if ( ACDBSVR_ERR_NODATA == dwRet )
// 	{
// 		memset( &m_stMobileKeySetupInfo, 0, sizeof( AC_DB_MOBILE_KEY_SETUP ) );
// 		sprintf_s( m_stMobileKeySetupInfo.szServerDNS, ACDB_MAX_DNS_NAME_LEN, "www.mobilekeyservice.com" );
// 		
// 		dwRet = g_pDataManager->SetMobileKeySetting( &m_stMobileKeySetupInfo );
// 	}

	if(GetMobileKeySetting() == RSP_ERROR)
	{
		return FALSE;
	}

#ifdef _DEBUG
// 	strcpy(m_stMobileKeySetupInfo.szServerDNS , "www.mobilekeyservice.com");
// 	//strcpy(m_stMobileKeySetupInfo.szServerDNS , "192.168.1.31");
// 	strcpy(m_stMobileKeySetupInfo.szClientID, "unistest");
// 	strcpy(m_stMobileKeySetupInfo.szClientSecret, "22652132BA184FBFB1F3E24CB8FC8122");
// 	strcpy(m_stMobileKeySetupInfo.szUserEMail, "hsee11@nate.com");
// 	strcpy(m_stMobileKeySetupInfo.szUserPassword, "1111");
// 	strcpy(m_stMobileKeySetupInfo.szRegServerName, "hwang");
// 	strcpy(m_stMobileKeySetupInfo.szCountryCode, "82");
// 	strcpy(m_stMobileKeySetupInfo.szUserName, "황덕하");
// 	strcpy(m_stMobileKeySetupInfo.szMacAddress, "1C6F65D777F7");
#endif
	
	BOOL bRet = FALSE;
	if ( dwRet == ACDBSVR_ERR_NONE )
	{
		int nPort = CHttpManagerEx::https;
		CString strProtocol;
		strProtocol = m_ServerDNS;
		int nIdx = strProtocol.Find(":");
		if(nIdx > 0)
		{
			CString strPort = strProtocol.Mid(nIdx + 1);
			if(atol(strPort) == 80)
			{
				nPort = CHttpManagerEx::http;
			}
		}
		
		bRet = m_httpManager.Open(nPort, ""/*"MOBILE/KEY"*/, m_ServerDNS );

		if(bRet == 0)
		{
			if(theApp.m_bDebugMessage) message_output("<<<<<<<<<<<<<<<<<<<<    Http Open Fail    >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
		}

	}
	
// 	int a,b,c,d;
// 	a = strlen( m_ClientID );
// 	b = strlen( m_ClientSecret );
// 	c = strlen( m_UserEMail );
// 	d = strlen( m_UserPassword );
// 	if ( a == 0 || b == 0 || c == 0 || d == 0 )
// 		m_dwStatus |= STATUS_MOBILE_KEY_NOT_REGIST;
	

		if(theApp.m_bDebugMessage)  message_output("CMobileKeyProcessor::Initialize() OK");
	
	return dwRet == ACDBSVR_ERR_NONE;
}

UINT WINAPI ReqProcStart(LPVOID pParam)
{
	CMobileKeyProcessor *pProcessor = (CMobileKeyProcessor *)pParam;
	if(pProcessor)
	{
		pProcessor->ReqProc();
	}
	return 0;
}

void CMobileKeyProcessor::StartThread()
{
 //	if ( g_pServerOption->IsUseMobileKey() == FALSE ) return;
 	
 	m_bThreadRun = TRUE;
 	
 	unsigned int dummy;
 	m_hReqThread = (HANDLE) _beginthreadex( 0, 0, ReqProcStart, this, 0, &dummy );
}


void CMobileKeyProcessor::ReqProc()
{	
	while(m_bThreadRun)
	{
		if(m_bInit == FALSE)
		{
			m_bInit = Initialize();
			if (strlen(m_UserEMail) > 0 && strlen(m_UserPassword) > 0) RefreshAccessToken(TRUE);  //2019.08.22
		}
		else if(m_dwStatus != ACSERVER_ERROR_NONE && strlen(m_RefreshToken.c_str()) > 0 && m_bManualLogOut == false)
		{
			DWORD dwRet = ACSERVER_ERROR_NONE;
			
			//if(m_nRetryCount > 5)	//재시도가 5번 이상이면 refreshtoken 처리하지 않음
			//{
			//	continue;
			//}

			if ( m_dwStatus & STATUS_MOBILE_KEY_NOT_LOGIN )
			{
				/*if( strlen(m_UserEMail) <= 0 || strlen(m_UserPassword) <= 0 )
				{
					m_nRetryCount++;
					continue;
				}*/
				if (strlen(m_UserEMail) > 0 || strlen(m_UserPassword) > 0)
				{
					if (LoginAdmin() != ACSERVER_ERROR_NONE)
					{
						m_nRetryCount++;
					}
				}
							
			}

			if ( m_dwStatus & STATUS_MOBILE_KEY_NOT_GET_SERVERKEY )
			{
				if(GetServerKey() != ACSERVER_ERROR_NONE)
				{
					m_nRetryCount++;
				}
			}
		}		
		else if( strlen(m_RefreshToken.c_str()) <= 0)
		{
			
		}
		else
		{
			//로그인 및 서비키 정보 까지 성공하였다면 판매처 체크를 함.
			if(strcmp(m_RegSales.c_str(), "N") == 0 && m_rMain.m_nFirstLogonTerminal == 0)	//판매처가 등록된 것이 없다면
			{				
				m_rMain.SetTimer(TIMER_ID_IMKEY_SERIAL, 100, NULL);	// 다음10초
			}
		}

		if(m_nRetryCount > 5)	//재시도가 5번 이상이면 refreshtoken 처리하지 않음
		{
			m_dwStatus = STATUS_MOBILE_KEY_NOT_LOGIN | /*STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO | */ STATUS_MOBILE_KEY_NOT_GET_SERVERKEY /*| STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY*/;
			m_timeAccessTokenExpire = 0;
			m_nRetryCount = 0;   
			m_AccessToken = "";
			m_RefreshToken = "";
			m_ServerKey = "";
			m_SignKey = "";
			m_UserNo = "";			
			memset(&m_UserEMail, 0x00, sizeof(m_UserEMail));			//2019.08.22
			memset(&m_UserPassword, 0x00, sizeof(m_UserPassword));
			//continue;
		}

// 		if(m_nRetryCount > 5)
// 		{			
// 			m_nRetryCount++;
// 			SendStatus();	//상태 확인: 처음 혹은 상태재시도 요청시만 전송함.
// 		}

TOKEN:
		if (strlen(m_RefreshToken.c_str()) > 0)
		{
			if(RefreshAccessToken() != ACSERVER_ERROR_NONE)
			{
				m_RefreshToken = "";
				m_nRetryCount++;
			}
		}
		Sleep(1000);
	}
}

//4.1.1 토큰 발급
DWORD CMobileKeyProcessor::RefreshAccessToken(BOOL bIgnore)
{	
	DWORD dwRet = ACSERVER_ERROR_NONE;

	if(bIgnore == TRUE)
	{
		goto JUMP;
	}

	if( m_timeAccessTokenExpire != 0 )
	{
		time_t timeCur = time(NULL);
		time_t timeRemain = m_timeAccessTokenExpire - timeCur;

		//만료 시간이 20초 이상이 남았으면 기존것을 그대로 사용
		if (timeRemain >= 20 )
		{
			return dwRet;
		}
	}

	if( strlen(m_UserEMail) <= 0 || strlen(m_UserPassword) <= 0)
	{
 		return -1;
 	}

	if(m_bManualLogOut)
	{
		return m_dwStatus;
	}

	if(theApp.m_bDebugMessage)  message_output("CMobileKeyProcessor::RefreshAccessToken() ");

	m_httpManager.ClearParameter();
	m_httpManager.ClearHeader();

// 2000(timeRemain)초마다 기존 토큰이 있다면 재발급 했던 부분을 신규발급으로 새로 가져오기
// 	if( m_AccessToken.length() == 0 || m_RefreshToken.length() == 0 )
// 	{
JUMP:	
		m_httpManager.AppendParameter("grant_type","password");
		m_httpManager.AppendParameter("client_id", m_ClientID);
		m_httpManager.AppendParameter("client_secret", m_ClientSecret );
		m_httpManager.AppendParameter("username", m_UserEMail );
		m_httpManager.AppendParameter("password", m_UserPassword );
// 	}
// 	else
// 	{
// 		m_httpManager.AppendParameter( "grant_type", "refresh_token" );
// 		m_httpManager.AppendParameter( "client_id", m_ClientID );
// 		m_httpManager.AppendParameter( "client_secret", m_ClientSecret );
// 		m_httpManager.AppendParameter( "refresh_token", m_RefreshToken.c_str() );
// 	}

	m_httpManager.MakeParameter(CHttpManagerEx::url_encode);

	MakeDefaultHeader(m_httpManager.GetParamLength(), FALSE);

	CString strMsg;
	std::string strResult = "";
	std::string message = "";


	try
	{		
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/oauth/token");
		BOOL bRet = m_httpManager.Request(OrgPath, CHttpManagerEx::req_post);
		strResult = m_httpManager.GetResultString();			

		if(bRet/* == 1 || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0*/)
		{			
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				dwRet = GetErrorCode( &root, &message);
				m_AccessToken = root.get("access_token", "").asString();
				m_RefreshToken = root.get("refresh_token", "").asString();
				
				int expires_in = root.get("expires_in", 0).asInt();
				if (expires_in > 0) // modify 2019.06.12
					m_timeAccessTokenExpire = time(NULL) + (time_t)expires_in;
				
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] RefreshAccessToken Parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] RefreshAccessToken request fail");
			if(theApp.m_bDebugMessage) message_output(strMsg);
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("RefreshAccessToken() Request Exception Error!");
		dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
	}

	return dwRet;	
}

DWORD CMobileKeyProcessor::GetAccessToken()
{
	DWORD dwRet = ACSERVER_ERROR_NONE;

	m_httpManager.ClearParameter();
	m_httpManager.ClearHeader();

	m_httpManager.AppendParameter("grant_type", "password");
	m_httpManager.AppendParameter("client_id", m_ClientID);
	m_httpManager.AppendParameter("client_secret", m_ClientSecret);
	m_httpManager.AppendParameter("username", "guest@mobilekey");
	m_httpManager.AppendParameter("password", "357A024B47B24");
	
	m_httpManager.MakeParameter(CHttpManagerEx::url_encode);

	MakeDefaultHeader(m_httpManager.GetParamLength(), FALSE);

	CString strMsg;
	std::string strResult = "";
	std::string message = "";

	try
	{
		char OrgPath[1024] = { 0, };
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/oauth/token");
		BOOL bRet = m_httpManager.Request(OrgPath, CHttpManagerEx::req_post);
		strResult = m_httpManager.GetResultString();

		if (bRet/* == 1 || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0*/)
		{
			Json::Value root;
			Json::Reader reader;

			bRet = reader.parse(strResult, root);
			if (bRet)
			{
				dwRet = GetErrorCode(&root, &message);
				m_AccessToken = root.get("access_token", "").asString();
				m_RefreshToken = root.get("refresh_token", "").asString();

				int expires_in = root.get("expires_in", 0).asInt();
				if (expires_in > 0) // modify 2019.06.12
					m_timeAccessTokenExpire = time(NULL) + (time_t)expires_in;

			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] AccessToken Parse fail [%s]", strResult.c_str());
				if (theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] AccessToken request fail");
			if (theApp.m_bDebugMessage) message_output(strMsg);
		}
	}
	catch (...)
	{
		if (theApp.m_bDebugMessage) message_output("AccessToken() Request Exception Error!");
		dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
	}

	return dwRet;
}

void CMobileKeyProcessor::MakeDefaultHeader(UINT nParamSize, BOOL bAccessToken /*= TRUE */)
{
	m_httpManager.ClearHeader();
	m_httpManager.AppendHeader( "Accept: */*" );
	m_httpManager.AppendHeader( "User-Agent: Mozilla/4.0 (compatible; MSIE 6.0;* Windows NT)" );
	m_httpManager.AppendHeader( "Content-type: application/x-www-form-urlencoded;charset=UTF-8" );
	//m_httpManager.AppendHeader( "Content-type: application/x-www-form-urlencoded" );
	if ( bAccessToken )
		m_httpManager.AppendHeader( "Authorization: Bearer %s", m_AccessToken.c_str() );
	m_httpManager.AppendHeader( "Content-length: %d", nParamSize );
	m_httpManager.MakeHeader();
}

//4.2.1 관리자 등록
DWORD CMobileKeyProcessor::RegAdmin(MOBILE_KEY_SETUP *pMobileKeySetup)
{
	DWORD dwRet = 0;
	
	//로그인 상태를 초기화 한다.
	m_dwStatus = STATUS_MOBILE_KEY_NOT_LOGIN /*| STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO */| STATUS_MOBILE_KEY_NOT_GET_SERVERKEY  /*| STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY*/;

	try
	{
		if(m_bInit)
		{
			m_httpManager.Close();
			m_timeAccessTokenExpire = 0;
			m_AccessToken = "";
			m_RefreshToken = "";
		}

		if(m_dwStatus != STATUS_MOBILE_KEY_NORMAL)
		{
			m_bInit = Initialize();
		}


		m_ServerKey = "";
		
		m_httpManager.ClearHeader();
		m_httpManager.ClearParameter();
		
//		m_httpManager.AppendParameter("client_id", pMobileKeySetup->szClientID);
//		m_httpManager.AppendParameter("client_secret", pMobileKeySetup->szClientSecret);

		if(m_nSiteCode == 1)
		{
			m_httpManager.AppendParameter("sitecode", (char *)pMobileKeySetup->szSiteCode);
		}
		else
		{
			m_httpManager.AppendParameter("compname", (char *)pMobileKeySetup->szCompany);
			m_httpManager.AppendParameter("cntrycode", (char *)pMobileKeySetup->szCountry);
		}


		m_httpManager.AppendParameter("email", (char *)pMobileKeySetup->szUserEMail);
		m_httpManager.AppendParameter("username", ""/*pMobileKeySetup->szUserName*/);
		m_httpManager.AppendParameter("passwd", (char *)pMobileKeySetup->szUserPassword);
		m_httpManager.AppendParameter("country", (char *)pMobileKeySetup->szCountryCode);
		m_httpManager.AppendParameter("mobile", (char *)pMobileKeySetup->szPhoneNo);
		m_httpManager.AppendParameter("timezone", m_TimeZone);
		m_httpManager.MakeParameter(CHttpManagerEx::url_encode);
		
		MakeDefaultHeader(m_httpManager.GetParamLength(), FALSE);
		
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/managers.json");
		BOOL bRet = m_httpManager.Request(OrgPath , CHttpManagerEx::req_post);

		std::string errcode, message;
		
		CString strMsg;
		std::string strResult;
		
		strResult = m_httpManager.GetResultString();
		
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{
			Json::Value root;
			Json::Reader reader;
			bool bParse = reader.parse(strResult, root);
			
			if(bParse)
			{
				dwRet = GetErrorCode( &root, &message);
				
				//등록된 사용자일 경우 정상처리,  시연후 수정해야 함.
				if(dwRet == 202)
					dwRet = 0;
				
				//GetMobileKeySetting();		//DB의 관리자 정보를 다시 읽어옴.
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] RegAdmin parse fail [%s]", strResult.c_str());
				message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] RegAdmin request fail [%s]", strResult.c_str());
			message_output(strMsg);
		}
		
//		if(dwRet == 0)	//에러가 없으면 DB에 설정정보 저장
//		{
//			RefreshAccessToken();			
//		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("RegAdmin() Request Exception Error!");
	}

	return dwRet;
}

DWORD CMobileKeyProcessor::ChangeAdmin(MOBILE_KEY_SETUP *pMobileKeySetup)
{
	DWORD dwRet = CheckStatus();
	if(dwRet)	return dwRet;
	CString strMsg;
	
	//int n = m_dwStatus & STATUS_MOBILE_KEY_NOT_LOGIN;
	if( (m_dwStatus & STATUS_MOBILE_KEY_NOT_LOGIN) == 0)	//관리자가 로그인상태
	{		
		try
		{
			m_httpManager.ClearParameter();
			m_httpManager.ClearHeader();		


			m_httpManager.AppendParameter("email", (char *)pMobileKeySetup->szUserEMail);
			m_httpManager.AppendParameter("passwd", (char *)pMobileKeySetup->szUserPassword);
			m_httpManager.AppendParameter("country", (char *)pMobileKeySetup->szCountryCode);
			m_httpManager.AppendParameter("mobile", (char *)pMobileKeySetup->szPhoneNo);			
			m_httpManager.MakeParameter(CHttpManagerEx::url_encode);
			
			MakeDefaultHeader(m_httpManager.GetParamLength());			
			

			CString strPath;
			//strPath.Format("/managers/change.json", m_UserNo.c_str());
			strPath.Format("/managers/change.json");
			char OrgPath[1024] = {0,};			
			sprintf(OrgPath, "%s%s", m_strUrlPath, strPath);

			
			//BOOL bRet = m_httpManager.Request(OrgPath, CHttpManagerEx::req_put);			
			BOOL bRet = m_httpManager.Request(OrgPath, CHttpManagerEx::req_post);			
			std::string strResult = m_httpManager.GetResultString();

			if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
			{
				Json::Value root;
				Json::Reader reader;
				
				bRet = reader.parse(strResult, root);
				if(bRet)
				{
					dwRet = GetErrorCode(&root, NULL);
					if(dwRet == ACSERVER_ERROR_NONE)
					{
// 						Json::Value user = root["user"];
// 						m_UserNo = user.get( "userno", "" ).asString();						
					}
				}
				else
				{
					dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
					strMsg.Format("[MOBILEKEY] ModifyAdmin Parse fail [%s]", strResult.c_str());
					if(theApp.m_bDebugMessage)	message_output(strMsg);
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] ModifyAdmin request fail");
				if(theApp.m_bDebugMessage)	message_output(strMsg);
			}
		}
		catch(...)
		{
			if(theApp.m_bDebugMessage) message_output("ModifyAdmin() Request Exception Error!");
		}
	}
	
	return dwRet;
}

DWORD CMobileKeyProcessor::DeleteAdmin()
{
	DWORD dwRet = CheckStatus();
	if(dwRet)	return dwRet;
	CString strMsg;

	if(!LogOutAdmin())
	{
		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		MakeDefaultHeader(m_httpManager.GetParamLength());		
		
		CString strPath;
		strPath.Format("/managers/%s.json", m_UserNo.c_str());
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, strPath);
		
		try
		{
			BOOL bRet = m_httpManager.Request(OrgPath, CHttpManagerEx::req_delete);
			
			std::string strResult = m_httpManager.GetResultString();
			if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
			{
				Json::Value root;
				Json::Reader reader;
				
				bRet = reader.parse(strResult, root);
				if(bRet)
				{
					dwRet = GetErrorCode(&root, NULL);
					if(dwRet == ACSERVER_ERROR_NONE)
					{
						
					}
				}
				else
				{
					dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
					strMsg.Format("[MOBILEKEY] DeleteAdmin Parse fail [%s]", strResult.c_str());
					if(theApp.m_bDebugMessage)	message_output(strMsg);
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] DeleteAdmin request fail");
				if(theApp.m_bDebugMessage)	message_output(strMsg);
			}
		}
		catch(...)
		{
			if(theApp.m_bDebugMessage) message_output("DeleteAdmin() Request Exception Error!");
		}
	}
	
	return dwRet;
}

DWORD CMobileKeyProcessor::UnregAdmin(MOBILE_KEY_SETUP *pMobileKeySetup)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;


	try
	{
//		dwRet = DeleteTerminal();	
//		if(dwRet)	throw dwRet;

		dwRet = DeleteAdmin();
		if(dwRet)	throw dwRet;

		//m_dwStatus = STATUS_MOBILE_KEY_NOT_REGIST | STATUS_MOBILE_KEY_NOT_LOGIN;
		m_UserNo = "";
		m_TerminalNo = "";
	}
	catch (DWORD dwError)
	{
		dwRet = dwError;
	}

	return dwRet;
}

DWORD CMobileKeyProcessor::GetErrorCode(Json::Value *pRoot, std::string *strDescription)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;
	std::string strMessage;
	
	std::string errcode = pRoot->get( "errcode", "0" ).asString();
	dwRet = atoi( errcode.c_str() );
	
	if ( dwRet && strDescription )
		strMessage = pRoot->get( "message", "" ).asString();
	
	if ( strDescription )
		*strDescription = strMessage;
	
	if ( dwRet )
	{
		//g_log.WriteLog( LOG_WARNING, 0, "[MOBILEKEY] %s fail ERRCODE[%d] DESC[%s]\n", szFuncName, dwRet, strMessage.c_str() );
//		CString strMsg;
//		strMsg.Format("[MOBILEKEY] fail ERRCODE[%d] DESC[%s]\n", dwRet, strMessage.c_str());
//		if(theApp.m_bDebugMessage) message_output(strMsg);
	}
	
	return dwRet;
}

BYTE CMobileKeyProcessor::GetMobileKeySetting()
{
	long l_Len;

	BYTE retVal = theApp.udbMain.dbRecordRead("iMobileKeyAdmin", 12, "",
		"C_ServerDNS", COL_VCHAR, m_ServerDNS, sizeof(m_ServerDNS), &l_Len,
		"C_ClientID", COL_VCHAR, m_ClientID, sizeof(m_ClientID), &l_Len,
		"C_Secret", COL_VCHAR, m_ClientSecret, sizeof(m_ClientSecret), &l_Len,
		"C_EMail", COL_VCHAR, m_UserEMail, sizeof(m_UserEMail), &l_Len,
		"C_Password", COL_VCHAR, m_UserPassword, sizeof(m_UserPassword), &l_Len,
		"C_CountryCode", COL_VCHAR, m_CountryCode, sizeof(m_CountryCode), &l_Len,
		"C_PhoneNo", COL_VCHAR, m_PhoneNo, sizeof(m_PhoneNo), &l_Len,
		"C_SiteCode", COL_VCHAR, m_SiteCode, sizeof(m_SiteCode), &l_Len,
		"C_TimeZone", COL_VCHAR, m_TimeZone, sizeof(m_TimeZone), &l_Len,
		"C_Company", COL_VCHAR, m_Company, sizeof(m_Company), &l_Len,
		"C_Country", COL_VCHAR, m_Country, sizeof(m_Country), &l_Len,
		"L_SiteCode", COL_LONG, &m_nSiteCode, sizeof(LONG), &l_Len);

	if(retVal == RSP_OK)
	{
		//
		CString strTimeZone;
		strTimeZone = m_TimeZone;
		strTimeZone.Replace("UTC", "GMT");
		strcpy(m_TimeZone, strTimeZone);
	}
	else if(retVal == RSP_NODATA)	//기본 연결정보를 설정해준다. (DB 초기화 일 경우를 대비해서)
	{
		strcpy(m_ServerDNS, "www.mobilekeyservice.com");
		strcpy(m_ClientID, "unis");
		strcpy(m_ClientSecret, "22652132BA184FBFB1F3E24CB8FC8122");

	}

	return retVal;
}

DWORD CMobileKeyProcessor::LoginAdmin()
{
	CString strMsg;
	std::string strResult;

	DWORD dwRet = CheckStatus();
	if ( dwRet ) return dwRet;

	try
	{		
		/*if(m_bInit == FALSE)
		{
			m_bInit = Initialize();			
		}*/

		m_dwStatus = STATUS_MOBILE_KEY_NOT_LOGIN | /*STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO | */ STATUS_MOBILE_KEY_NOT_GET_SERVERKEY /*| STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY*/;

		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		m_httpManager.AppendParameter( "email", m_UserEMail );
		m_httpManager.AppendParameter( "passwd", m_UserPassword );
		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
		
		MakeDefaultHeader( m_httpManager.GetParamLength() );

		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/managers/login.json");

		BOOL bRet = m_httpManager.Request(OrgPath , CHttpManagerEx::req_post );
		

		
		strResult = m_httpManager.GetResultString();
		
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{		
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse( strResult, root );
			if ( bRet )
			{
				dwRet = GetErrorCode( &root , &strResult);
				
				if ( dwRet == 0 )
				{
					Json::Value user = root["user"];
					m_UserNo = user.get( "userno", "" ).asString();
					
					strcpy(m_UserEMail , user.get("email", "").asString().c_str());
					m_LogonDt = user.get("logondt", "").asString();

					strcpy(m_SiteCode, user.get("sitecode", "").asString().c_str());

					if( strlen(user.get("timezone", "").asString().c_str()) > 0)
						strcpy(m_TimeZone , user.get("timezone", "").asString().c_str());

					m_RegSales = user.get("regsales", "").asString();					
					
					m_dwStatus &= ~STATUS_MOBILE_KEY_NOT_LOGIN;

					GetAdminInfo(m_UserNo.c_str());

					//단말기 시리얼을 처음부터 검색함.
					m_rMain.m_nFirstLogonTerminal = 0;
					m_nRetryCount = 0;
				}
				else
				{
					m_dwStatus &= ~STATUS_MOBILE_KEY_NOT_LOGIN;
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] LoginAdmin parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] LoginAdmin request fail [%s]", strResult.c_str());
			if(theApp.m_bDebugMessage) message_output(strMsg);
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("LoginAdmin() Request Exception Error!");
	}

	return dwRet;
}


DWORD CMobileKeyProcessor::LogOutAdmin()
{
	DWORD dwRet = CheckStatus();
	if ( dwRet ) return dwRet;
	CString strMsg;
	
	try
	{		
		m_httpManager.ClearParameter();
		
		
		m_httpManager.AppendParameter( "userno", m_UserNo.c_str() );
		
		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
		
		MakeDefaultHeader( m_httpManager.GetParamLength() );

		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/managers/logout.json");

		BOOL bRet = m_httpManager.Request(OrgPath , CHttpManagerEx::req_post );
		
		std::string strResult;
		
		strResult = m_httpManager.GetResultString();
		
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{		
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse( strResult, root );
			if ( bRet )
			{
				dwRet = GetErrorCode( &root , &strResult);
				
				if ( dwRet == 0 )
				{					
					//m_dwStatus &= STATUS_MOBILE_KEY_NOT_LOGIN;
					m_dwStatus = STATUS_MOBILE_KEY_NOT_LOGIN | /*STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO | */ STATUS_MOBILE_KEY_NOT_GET_SERVERKEY /*| STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY*/;
					m_timeAccessTokenExpire = 0;
					m_nRetryCount = 0;
					m_AccessToken = "";
					m_RefreshToken = "";
					m_ServerKey = "";
					m_SignKey = "";
					m_UserNo = "";					
					m_bManualLogOut = true;
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] LogOutAdmin parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] LogOutAdmin request fail [%s]", strResult.c_str());
			if(theApp.m_bDebugMessage) message_output(strMsg);
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("LogOutAdmin() Request Exception Error!");
	}
	
	return dwRet;
}


DWORD CMobileKeyProcessor::GetTerminalInfo()
{
	DWORD dwRet = CheckStatus();
// 	if ( dwRet ) return dwRet;
// 	
// 	m_httpManager.ClearParameter();
// 	m_httpManager.ClearHeader();
// 	
// 	//m_httpManager.AppendParameter( "q", "" );
// 	m_httpManager.AppendParameter( "userno", m_UserNo.c_str() );
// 	m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
// 	
// 	MakeDefaultHeader( m_httpManager.GetParamLength() );
// 	
// 	try
// 	{
// 		BOOL bRet = m_httpManager.Request( "/terminals.json", CHttpManagerEx::req_get );
// 		
// 		CString strMsg;
// 		std::string strResult;
// 		if ( bRet )
// 		{
// 			strResult = m_httpManager.GetResultString();
// 			
// 			Json::Value root;
// 			Json::Reader reader;
// 			
// 			bRet = reader.parse( strResult, root );
// 			if ( bRet )
// 			{
// 				dwRet = atoi( root.get("errcode", "").asString().c_str() );
// 				if ( dwRet == 0 )
// 				{
// 					Json::Value terminals = root["terminals"];
// 					m_TerminalNo = terminals[0].get( "terminalno", "" ).asString();
// 					
// 					string m_TName = terminals[0].get("terminalname", "").asString();
// 					string m_TMac = terminals[0].get("mac", "").asString();
// 					string regdt = terminals[0].get("regdt", "").asString();
// 					
// 					m_dwStatus &= ~STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO;
// 				}
// 			}
// 			else
// 			{
// 				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
// 				strMsg.Format("[MOBILEKEY] GetTerminalInfo parse fail [%s]", strResult.c_str());
// 				if(theApp.m_bDebugMessage) message_output(strMsg);
// 			}
// 		}
// 		else
// 		{
// 			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
// 			strMsg.Format("[MOBILEKEY] GetTerminalInfo request fail");
// 			if(theApp.m_bDebugMessage) message_output(strMsg);
// 		}
// 	}
// 	catch(...)
// 	{
// 		if(theApp.m_bDebugMessage) message_output("GetTerminalInfo() Request Exception Error!");
// 	}

	return dwRet;
}

DWORD CMobileKeyProcessor::GetServerKey()
{
	DWORD dwRet = CheckStatus();
	if ( dwRet ) return dwRet;
	

	if(strlen(m_SiteCode) <= 0)
	{
		return dwRet;
	}

	m_httpManager.ClearParameter();
	m_httpManager.ClearHeader();
	
	MakeDefaultHeader( 0 );
	
	CString strPath;
	strPath.Format("/managers/%s/cipherkey.json", m_SiteCode);
	char OrgPath[1024] = {0,};
	sprintf(OrgPath, "%s%s", m_strUrlPath, strPath);

	//sprintf( szObj, "/terminals/%s/cipherkey.json", m_TerminalNo.c_str() );
		
	try
	{
		BOOL bRet = m_httpManager.Request( OrgPath, CHttpManagerEx::req_get );
		
		CString strMsg;
		std::string strResult;
		strResult = m_httpManager.GetResultString();

		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{			
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse( strResult, root );
			if ( bRet )
			{
				dwRet = atoi( root.get("errcode", "").asString().c_str() );
				if ( dwRet == 0 )
				{
				//	Json::Value terminal = root["terminal"];
					
					m_ServerKey = root.get( "cipherkey", "" ).asString();					
					m_SignKey = root.get( "signkey", "" ).asString();				

					m_dwStatus &= ~STATUS_MOBILE_KEY_NOT_GET_SERVERKEY;

					strMsg.Format("[MOBILEKEY] GetServerKey : [%s]", m_ServerKey.c_str());
					if(theApp.m_bDebugMessage) message_output(strMsg);

					m_rMain.m_pTerminalPool->SendToAllTerminalServerKey();	//모든 단말기에게 서버키를 전송
				}
				
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] GetServerKey parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] GetServerKey request fail");
			if(theApp.m_bDebugMessage) message_output(strMsg);
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("GetServerKey() Request Exception Error!");
	}
	
	return dwRet;
}

DWORD CMobileKeyProcessor::MakeTerminalMobileKey()
{
//	int i, nSize = 0;
//
// 	memset( &m_stTerminalMobileKeyInfo, 0, sizeof(TERMINAL_MOBILE_KEY_INFO) );
// 	
// 	// Terminal Name
// 	strcpy( m_stTerminalMobileKeyInfo.szTerminalName, m_stMobileKeySetupInfo.szRegServerName);
// 	
// 	// Mac Address
// 	nSize = strlen( m_stMobileKeySetupInfo.szMacAddress ) / 2;
// 	for ( i = 0 ; i < nSize ; i++ )
// 		m_stTerminalMobileKeyInfo.MacAddress[i] = ASCII2HEX( &m_stMobileKeySetupInfo.szMacAddress[i * 2] );
// 	
// 	// uuid
// 	for ( i = 0 ; i < 32 ; i++ )
// 		m_stTerminalMobileKeyInfo.KeyUUID[i] = (m_TerminalNo.c_str())[i];
// 	
// 	// Server Key
// 	for ( i = 0 ; i < 16 ; i++ )
// 		m_stTerminalMobileKeyInfo.ServerKey[i] = ASCII2HEX( &(m_ServerKey.c_str()[i * 2]) );
// 	
// 	m_dwStatus &= ~STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY;
	
	
	return TRUE;
}

DWORD CMobileKeyProcessor::CheckStatus()
{
	if ( !m_bInit ) return ACSERVER_ERROR_MOBILEKEY_INIT_FAIL;
	
	return ACSERVER_ERROR_NONE;
}

BYTE CMobileKeyProcessor::ASCII2HEX(const char *str)
{
	BYTE temp;
	BYTE a[3];
	
	memcpy(a, str, 2);
	
	if((a[0]>='0') && (a[0] <= '9')) 		temp = (a[0]-'0');
	else if((a[0]>='a') && (a[0] <= 'f')) 	temp = (a[0]-'W');	//Capital
	else 									temp = (a[0]-'7');	//small
	temp <<= 4;
	if((a[1]>='0') && (a[1] <= '9')) 		temp |= (a[1]-'0');
	else if((a[1]>='a') && (a[1] <= 'f')) 	temp |= (a[1]-'W');	//Capital
	else									temp |= (a[1]-'7');	//small
	
	return(temp);
}

DWORD CMobileKeyProcessor::SendMobileKeyToUser(USER_DATA *pUserData, SEND_MOBILEKEY_TO_USER_INFO *pSendInfo)
{
	DWORD dwRet = CheckStatus();
	if(dwRet)
		return dwRet;

	dwRet = 900;	

	try
	{
		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		m_httpManager.AppendParameter("userno", m_UserNo.c_str());									//관리자번호
		if(pSendInfo->nType == 0)	//임시키라면
		{
			m_httpManager.AppendParameter("terminalno", m_TerminalNo.c_str());				//단말기번호 : 임시키만 셋팅
		}
		m_httpManager.AppendParameter("country", pSendInfo->szCountryCode);					//국가코드 
		m_httpManager.AppendParameter("mobile", pSendInfo->szPhoneNo);						//수신자 전화번호
		m_httpManager.AppendParameter("keytype", pSendInfo->nType);							//키타입
		m_httpManager.AppendParameter("timezone", m_TimeZone);		//타임존
		m_httpManager.AppendParameter("bvaliddt", pSendInfo->szStartDay);					//출입 시작일시
		m_httpManager.AppendParameter("evaliddt", pSendInfo->szEndDay);					//출입 종료일시
		
		char sUID[9] = {0,};
		sprintf(sUID, "%08s", pSendInfo->szUserid);			//8자리로 강제로 처리함(2015/11/13 스펙협의)
		m_httpManager.AppendParameter("userid", sUID);						//User ID
		
		//	m_httpManager.AppendParameter("issuer", m_stMobileKeySetupInfo.szUserEMail);	
		//	m_httpManager.AppendParameter("uname", pSendInfo->szUserName);
		
		m_httpManager.MakeParameter(CHttpManagerEx::url_encode);
		
		MakeDefaultHeader(m_httpManager.GetParamLength());

		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/keys.json");
		
		BOOL bRet = m_httpManager.Request(OrgPath, CHttpManagerEx::req_post);
		
		CString strMsg;
		std::string strResult;
		
//		strMsg.Format("issuer : [%s] , terminalno : [%s] , uname:[%s] , country :[%s] , uphone :[%s] , keytype :[%d] , bvalid_dt :[%s], evalid_dt  :[%s], userid  :[%s] \n", m_stMobileKeySetupInfo.szUserEMail, m_TerminalNo.c_str(), pSendInfo->szUserName, pSendInfo->szCountryCode,	 pSendInfo->szPhoneNo, pSendInfo->nType, pSendInfo->szStartDay,	 pSendInfo->szEndDay, pSendInfo->szUserid);
//		if(theApp.%m_bDebugMessage) message_output(strMsg);
		
		strResult = m_httpManager.GetResultString();
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{			
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				std::string strDescription;
				dwRet = GetErrorCode(&root, &strDescription); 
				
				if(dwRet == ACSERVER_ERROR_NONE)
				{
					string issuecnt = root.get("issuecnt", "").asString();
					string keycode = root.get("keycode", "").asString();		//UUID
					string keyno = root.get("keyno", "").asString();			//18 자리


// 					std::string authno = "465624";	//현재 고정값
// 					
// 					USER_MOBILE_KEY_INFO	stUserMobileKeyInfo;
// 					memset(&stUserMobileKeyInfo, 0x00, sizeof(USER_MOBILE_KEY_INFO));
// 					
// 					MakeDBUserMobileKeyInfo(&root, &stUserMobileKeyInfo);
// 					
// 					// ID는 리턴되지 않으므로 여기서 넣어준다
// 					strcpy(stUserMobileKeyInfo.szUserID, pSendInfo->szUserid);
// 					
// 					//		dwRet = UpdateUserIssueCount(pSendInfo->szUserid, nIssueCount, authno.c_str());
// 					
// 					//모바일키 발급
// 					MobileKeyDownloadByNo(pSendInfo->szUserid, pSendInfo->szPhoneNo, authno.c_str());

					//모바일키 발급정보 갱신
					UpdateUserMobileKeyInfo(pUserData, atoi(pSendInfo->szUserid), atoi(issuecnt.c_str()), keycode.c_str(), keyno.c_str());
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] SendMobileKeyToUser parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] SendMobileKeyToUser request fail");
			if(theApp.m_bDebugMessage) message_output(strMsg);
			// 
			// 		strMsg.Format("issuer : [%s] , terminalno : [%s] \n", m_stMobileKeySetupInfo.szUserEMail, m_TerminalNo.c_str());
			// 		if(theApp.m_bDebugMessage) message_output(strMsg);
			// 		strMsg.Format("name : [%s] , country : [%s] \n", pSendInfo->szUserName, pSendInfo->szCountryCode);
			// 		if(theApp.m_bDebugMessage) message_output(strMsg);		
			// 		strMsg.Format("uphone : [%s] , keytype : [%s] \n", pSendInfo->szPhoneNo, pSendInfo->szCountryCode);
			// 		if(theApp.m_bDebugMessage) message_output(strMsg);		
			// 
			// 
			// 		m_httpManager.AppendParameter("uphone", pSendInfo->szPhoneNo);
			// 		m_httpManager.AppendParameter("keytype", pSendInfo->nType);
			// 		m_httpManager.AppendParameter("bvalid_dt", pSendInfo->szStartDay);
			// 		m_httpManager.AppendParameter("evalid_dt", pSendInfo->szEndDay);
			// 	m_httpManager.AppendParameter("userid", pSendInfo->szUserid);
			
			
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("SendMobileKeyToUser() Request Exception Error!");
	}
	return dwRet;
}

void CMobileKeyProcessor::MakeDBUserMobileKeyInfo( Json::Value* pValue, USER_MOBILE_KEY_INFO* pMobileKeyInfo )
{
	//memset( pMobileKeyInfo, 0, sizeof(AC_DB_USER_MOBILE_KEY_INFO) );
	
	std::string strTemp;
	
	strTemp = pValue->get( "uname", "" ).asString();
	strcpy( pMobileKeyInfo->szUserName, strTemp.c_str());
	
	strTemp = pValue->get( "issue_dt", "" ).asString();
	pMobileKeyInfo->dtIssueDate = GetDateFromString( strTemp.c_str(), true, true, true );
	
	strTemp = pValue->get( "bvalid_dt", "" ).asString();
	pMobileKeyInfo->dtStartDate = GetDateFromString( strTemp.c_str(), true, true, true );
	
	strTemp = pValue->get( "evalid_dt", "" ).asString();
	pMobileKeyInfo->dtEndDate = GetDateFromString( strTemp.c_str(), true, true, true );
	
	strTemp = pValue->get( "issuer", "" ).asString();
	strcpy( pMobileKeyInfo->szIssuer, strTemp.c_str());
	
	strTemp = pValue->get( "issuecount", "" ).asString();
	pMobileKeyInfo->nIssueCount = atoi( strTemp.c_str() );
	
	strTemp = pValue->get( "keytype", "" ).asString();
	pMobileKeyInfo->nKeyType = atoi( strTemp.c_str() );
	
	strTemp = pValue->get( "authno", "" ).asString();
	strcpy( pMobileKeyInfo->szAuthNo, strTemp.c_str());
}

DATE CMobileKeyProcessor::GetDateFromString( const char* szDate, bool bHour, bool bMinute, bool bSecond )
{
	// 최소 연월일이 YYYYMMDD 형식으로 들어와야 함
	if ( strlen( szDate ) <= 8 ) 
		return 0;
	
	COleDateTime dtReturn;
	
	char szYear[5] = {0, };
	char szMonth[3] = {0, };
	char szDay[3] = {0, };
	char szHour[3] = {0, };
	char szMinute[3] = {0, };
	char szSecond[3] = {0, };
	
	int nYear = 0;
	int nMonth = 0;
	int nDay = 0;
	int nHour = 0;
	int nMinute = 0;
	int nSecond = 0;
	
	int	 nIndex = 0;	
	memcpy( szYear, szDate, 4 );
	nYear = atoi( szYear );
	
	nIndex += 4;
	memcpy( szMonth, szDate + nIndex, 2 );
	nMonth = atoi( szMonth );
	
	nIndex += 2;
	memcpy( szDay, szDate + nIndex, 2 );
	nDay = atoi( szDay );
	
	nIndex += 2;
	if ( bHour )
	{
		memcpy( szHour, szDate + nIndex, 2 );
		nHour = atoi( szHour );
	}
	
	nIndex += 2;
	if ( bMinute )
	{
		memcpy( szMinute, szDate + nIndex, 2 );
		nMinute = atoi( szMinute );
	}
	
	nIndex += 2;
	if ( bSecond )
	{
		memcpy( szSecond, szDate + nIndex, 2 );
		nSecond = atoi( szSecond );
	}
	
	dtReturn.SetDateTime( nYear, nMonth, nDay, nHour, nMinute, nSecond );
	
	return dtReturn;
}

void CMobileKeyProcessor::DBSaveUserMobileKeyInfo(USER_MOBILE_KEY_INFO *pUserMobileKeyInfo)
{

}

//BYTE CMobileKeyProcessor::UpdateUserMobileKeyInfo(char *pUserID, int nIssueCount, const char* base64)
BYTE CMobileKeyProcessor::UpdateUserMobileKeyInfo(USER_DATA *pUserData, long nUserID, int nIssueCount, const char *keyCode, const char *keyno)
{
	//해당 모바일키 DB에 저장함.			
	byte d_uuid[SIZE_UUID];
	memset(&d_uuid, 0x00, sizeof(d_uuid));
	char d_keyno[18 + 1] = {0,};

	strcpy(d_keyno, keyno);

	StrToHex((byte *)keyCode, d_uuid, 32);
	
	CString strQ;
	strQ.Format("where L_UID = %d", nUserID);
	BYTE retVal = theApp.udbMain.dbRecordUpdate("iUserMobileKey", 3, strQ,
 		"L_issuecount", COL_LONG, &nIssueCount, sizeof(LONG),
		"B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid),				
		"C_KeyNo", COL_VCHAR, d_keyno, strlen(d_keyno));

	if(retVal == RSP_OK)
	{			
		if(pUserData != NULL)
		{
			pUserData->UserInfo.ImkeyInfo.IssueCount = nIssueCount;
			strcpy(pUserData->UserInfo.ImkeyInfo.KeyNo, d_keyno);
			memcpy(pUserData->UserInfo.ImkeyInfo.UUID, d_uuid, SIZE_UUID);
		}
		else
		{
			message_output("CMobileKeyProcessor::UpdateUserMobileKeyInfo() Not Found User!", nUserID);
		}
	}
	else
	{
		if(theApp.m_bDebugMessage) message_output("CMobileKeyProcessor::UpdateUserMobileKeyInfo() Update Fail!");
	}
	
	return retVal;
}

DWORD CMobileKeyProcessor::RegTerminal(MOBILE_KEY_SETUP *pMobileKeySetup)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;
	
// 	if ( m_UserNo.length() == 0 )
// 		dwRet = LoginAdmin();
// 	
// 	m_httpManager.ClearParameter();
// 	m_httpManager.ClearHeader();
// 	
// 	m_httpManager.AppendParameter( "sitecode", pMobileKeySetup->szSiteCode );
// 	m_httpManager.AppendParameter( "terminalname", pMobileKeySetup->szRegServerName );
// 	m_httpManager.AppendParameter( "mac", pMobileKeySetup->szMacAddress );
// 	m_httpManager.AppendParameter( "timezone", pMobileKeySetup->szTimeZone );
// 	m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
// 	
// 	MakeDefaultHeader( m_httpManager.GetParamLength() );
// 	
// 	try
// 	{
// 		BOOL bRet = m_httpManager.Request( "/terminals.json", CHttpManagerEx::req_post );
// 		
// 		CString strMsg;
// 		std::string strResult;
// 		
// 		strResult = m_httpManager.GetResultString();
// 		
// 		if ( bRet )
// 		{		
// 			Json::Value root;
// 			Json::Reader reader;
// 			
// 			bRet = reader.parse( strResult, root );
// 			if ( bRet )
// 			{
// 				dwRet = GetErrorCode(&root , &strResult);
// 				if ( dwRet == 302 ) // 이미 등록된 단말기 이면 정상 처리하고 단말기 번호를 가져온다.
// 				{
// 					dwRet = GetTerminalInfo();					
// 				}
// 				else
// 				{
// 					m_TerminalNo = root.get( "terminalno", "" ).asString();
// 
// 					m_ServerKey = root.get( "cipherkey", "").asString();	//
// 				}
// 			}
// 			else
// 			{
// 				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
// 				strMsg.Format("[MOBILEKEY] RegTerminal() Parse Fail [%s]", strResult.c_str());
// 				if(theApp.m_bDebugMessage) message_output(strMsg);			
// 			}
// 		}
// 		else
// 		{
// 			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
// 			strMsg.Format("[MOBILEKEY] RegTerminal() Request Fail");
// 			if(theApp.m_bDebugMessage) message_output(strMsg);	
// 		}
// 	}
// 	catch(...)
// 	{
// 		if(theApp.m_bDebugMessage) message_output("RegTerminal() Request Exception Error!");
// 	}	
	
	return dwRet;	
}

DWORD CMobileKeyProcessor::DeleteTerminal()
{
	DWORD dwRet = CheckStatus();

	if(dwRet)	return dwRet;

	m_httpManager.ClearParameter();
	m_httpManager.ClearHeader();

	MakeDefaultHeader(0, TRUE);

	CString strPath;
	strPath.Format("/terminals/%s.json", m_TerminalNo.c_str());
	char OrgPath[1024] = {0,};
	sprintf(OrgPath, "%s%s", m_strUrlPath, strPath);
	
	CString strMsg;

	try
	{
		BOOL bRet = m_httpManager.Request(OrgPath, CHttpManagerEx::req_delete);
		std::string strResult = m_httpManager.GetResultString();

		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{
			
			
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				dwRet = GetErrorCode(&root, NULL);
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] DeleteTerminal parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage)	message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] DeleteTerminal parse fail");
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("DeleteTerminal() Request Exception Error!");
	}

	return dwRet;
}

DWORD CMobileKeyProcessor::MobileKeyDownloadByNo(char *szUserID, char *szPhoneNo, const char *szAuthNo)
{
	DWORD dwRet = CheckStatus();
	if ( dwRet ) return dwRet;
	
// 	RefreshAccessToken();
// 	
// 	m_httpManager.ClearParameter();
// 	m_httpManager.ClearHeader();
// 	
// 	m_httpManager.AppendParameter( "mobile", szPhoneNo );			//수신자 전화번호
// 	m_httpManager.AppendParameter( "authno", szAuthNo );			//인증번호
// 	m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
// 	
// 	MakeDefaultHeader( m_httpManager.GetParamLength() );
// 		
// 	try
// 	{		
// 		BOOL bRet = m_httpManager.Request( "/keys/download.json", CHttpManagerEx::req_get );
// 		
// 		CString strMsg;
// 		std::string strResult;
// 		if ( bRet )
// 		{
// 			strResult = m_httpManager.GetResultString();
// 			
// 			Json::Value root;
// 			Json::Reader reader;
// 			
// 			bRet = reader.parse( strResult, root );
// 			if ( bRet )
// 			{
// 				std::string strResult = m_httpManager.GetResultString();
// 				
// 				Json::Value root;
// 				Json::Reader reader;
// 				
// 				reader.parse( strResult, root );
// 				Json::Value valkey = root["key"];				
// 				
// 				std::string keyno = valkey.get("keyno", "").asString();				//모바일키 번호	
// 				std::string key = valkey.get( "key", "" ).asString();				//모바일키	
// 				std::string base64 = base64_decode(key);				
// 				std::string tname = valkey.get("terminalname", "").asString();		//단말기명칭							
// 				std::string mac = valkey.get("mac", "").asString();					//맥주소
// 				std::string u_uid = valkey.get("userid", "").asString();			//사용자ID
// 				std::string issuecount = valkey.get("issuecount", "0").asString();	//발급회차				
// 				
// 				UpdateUserMobileKeyInfo(szUserID, atoi(issuecount.c_str()), base64.c_str());
// 			}
// 			else
// 			{
// 				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
// 				strMsg.Format("[MOBILEKEY] MobileKeyDownloadByNo parse fail [%s]", strResult.c_str());
// 				if(theApp.m_bDebugMessage) message_output(strMsg);
// 			}
// 		}
// 		else
// 		{
// 			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;	
// 			strMsg.Format("[MOBILEKEY] MobileKeyDownloadByNo request fail");
// 			if(theApp.m_bDebugMessage) message_output(strMsg);
// 		}
// 	}
// 	catch(...)
// 	{
// 		if(theApp.m_bDebugMessage) message_output("MobileKeyDownloadByNo() Request Exception Error!");
// 	}	
	
	return dwRet;
}

void CMobileKeyProcessor::SendStatus()
{
	if(m_nClientID > 0)
	{		
		PACKET_HEADER ph;
		memset(&ph, 0x00, sizeof(PACKET_HEADER));
		
		ph.Start = START_MARK;
		ph.Command = CMD_MOBILEKEY_STATUS;
		ph.ClientID = m_nClientID;
		ph.Param3[0] = m_dwStatus;
		ph.ExtraDataLen = 0;
		ph.ExtraCheckSum = 0;
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);			
		m_rMain.m_pClientPool->SendPacketToClientWithID(ph.ClientID, ph, NULL);
	}
}

const char * CMobileKeyProcessor::GetSendServerKey()
{
	return m_ServerKey.c_str();
}

DWORD CMobileKeyProcessor::MobileKeyDiscard(LPCTSTR sMobileKey)
{
	if(theApp.m_bDebugMessage)	message_output("CMobileKeyProcessor::MobileKeyDiscard()");

	CString strMsg;
	DWORD dwRet = ACSERVER_ERROR_NONE;

	try
	{

		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
		
		MakeDefaultHeader( m_httpManager.GetParamLength() );
		
		CString strPath;
		strPath.Format("/keys/%s/expire.json", sMobileKey);
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, strPath);

		BOOL bRet = m_httpManager.Request( OrgPath, CHttpManagerEx::req_delete );
		
		std::string strResult;
		
		strResult = m_httpManager.GetResultString();
				
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{		
			std::string strResult = m_httpManager.GetResultString();
			
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				dwRet = GetErrorCode(&root, NULL);
				strMsg.Format("[MOBILEKEY] MobileKeyDiscard ResultCode:[%d]!!", dwRet);
				if(theApp.m_bDebugMessage)	message_output(strMsg);
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] MobileKeyDiscard parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage)	message_output(strMsg);
			}		
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] MobileKeyDiscard() Request Fail");
			if(theApp.m_bDebugMessage) message_output(strMsg);	
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("MobileKeyDiscard() Request Exception Error!");
	}
	
	
	return dwRet;	
}

DWORD CMobileKeyProcessor::GetAutoRenewList(long nClientID, PK_MKEY_AUTORENEW_SEARCH mkey_autorenew_search)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;


	m_httpManager.ClearParameter();
	m_httpManager.ClearHeader();
	

	//관리자 번호 설정
	CString strTemp;
	strTemp.Format("%s", m_TimeZone);
//	strTemp.Replace("+", "%2B");	
	
	m_httpManager.AppendParameter( "mobile", mkey_autorenew_search.phone );
	m_httpManager.AppendParameter( "date", mkey_autorenew_search.period );
	m_httpManager.AppendParameter( "timezone", strTemp );
	m_httpManager.AppendParameter( "autorenew", mkey_autorenew_search.autorenew );
	m_httpManager.AppendParameter( "userno", m_UserNo.c_str() );
	m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
	
	MakeDefaultHeader( m_httpManager.GetParamLength() );
	
	try
	{
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/keys/renewal.json");

		BOOL bRet = m_httpManager.Request(OrgPath , CHttpManagerEx::req_get );
		
		CString strMsg;
		std::string strResult;		

		strResult = m_httpManager.GetResultString();
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				std::string strDescription;
				dwRet = GetErrorCode(&root, &strDescription);
				
				if(dwRet == ACSERVER_ERROR_NONE)
				{
					PK_MKEY_AUTORENEW_LIST mkey_autorenew_list;
					PACKET_HEADER ph;

					Json::Value keys = root["keys"];		

					if(keys.size() > 0)
					{					
						for(unsigned int i = 0; i < keys.size(); i++)
						{									
							memset(&mkey_autorenew_list, 0x00, sizeof(mkey_autorenew_list));
							
							memcpy(&mkey_autorenew_list.keyno, keys[i].get("keyno", "").asString().c_str(), strlen(keys[i].get("keyno", "").asString().c_str()));
							memcpy(&mkey_autorenew_list.keycode, keys[i].get("keycode", "").asString().c_str(), strlen(keys[i].get("keycode", "").asString().c_str()));
							mkey_autorenew_list.issuecnt = atoi(keys[i].get("issuecnt", "").asString().c_str());
							memcpy(&mkey_autorenew_list.country, keys[i].get("country", "").asString().c_str(), strlen(keys[i].get("country", "").asString().c_str()));
							memcpy(&mkey_autorenew_list.mobile, keys[i].get("mobile", "").asString().c_str(), strlen(keys[i].get("mobile", "").asString().c_str()));
							memcpy(&mkey_autorenew_list.time_zone, keys[i].get("timezone", "").asString().c_str(), strlen(keys[i].get("timezone", "").asString().c_str()));
							memcpy(&mkey_autorenew_list.bvaliddt, keys[i].get("bvaliddt", "").asString().c_str(), strlen(keys[i].get("bvaliddt", "").asString().c_str()));
							memcpy(&mkey_autorenew_list.evaliddt, keys[i].get("evaliddt", "").asString().c_str(), strlen(keys[i].get("evaliddt", "").asString().c_str()));
							memcpy(&mkey_autorenew_list.autorenew, keys[i].get("autorenew", "").asString().c_str(), strlen(keys[i].get("autorenew", "").asString().c_str()));						
							memcpy(&mkey_autorenew_list.expired, keys[i].get("expired", "").asString().c_str(), strlen(keys[i].get("expired", "").asString().c_str()));						
							mkey_autorenew_list.userid = atoi(keys[i].get("userid", "").asString().c_str());
							
							// 						//해당 사용자를 한명씩 전송한다.						
							//    						BYTE extData[18];			memset(&extData, 0x00, sizeof(extData));
							//    						memcpy(&extData[0], &mkey_autorenew_list.keyno, 18);					
							
							memset(&ph, 0, sizeof(PACKET_HEADER));						
							ph.Start = START_MARK;
							ph.Command = CMD_MOBILEKEY_AUTORENEW_LIST;
							ph.TerminalID = 0;
							ph.ClientID = nClientID;
							ph.Param1 = keys.size();
							ph.Param2 = i;						
							ph.ExtraDataLen = sizeof(PK_MKEY_AUTORENEW_LIST);
							ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
							ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&mkey_autorenew_list, ph.ExtraDataLen);			
							m_rMain.m_pClientPool->SendPacketToClientWithID(nClientID, ph, (BYTE*)&mkey_autorenew_list);
							// 						ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&mkey_autorenew_list, ph.ExtraDataLen);			
							//   						m_rMain.m_pClientPool->SendPacketToClientWithID(nClientID, ph, (BYTE*)&mkey_autorenew_list);
						}
					}
					else
					{
						memset(&ph, 0, sizeof(PACKET_HEADER));						
						ph.Start = START_MARK;
						ph.Command = CMD_MOBILEKEY_AUTORENEW_LIST;
						ph.TerminalID = 0;
						ph.ClientID = nClientID;
						ph.Param1 = 0;		//전체 0개
						ph.Param2 = 0;		//현재 0개		
						ph.ExtraDataLen = sizeof(PK_MKEY_AUTORENEW_LIST);
						ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
						ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&mkey_autorenew_list, ph.ExtraDataLen);			
						m_rMain.m_pClientPool->SendPacketToClientWithID(nClientID, ph, (BYTE*)&mkey_autorenew_list);
					}
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] SendMobileKeyToUser parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{

		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("GetAutoRenewList() Request Exception Error!");
	}

	return dwRet;
}

const char * CMobileKeyProcessor::GetTerminalName()
{
	return m_TerminalNo.c_str();
}

const char * CMobileKeyProcessor::GetSiteCode()
{
	return m_SiteCode;
}

DWORD CMobileKeyProcessor::AutoUpdateSet(CString strList)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;

	m_httpManager.ClearParameter();
	m_httpManager.ClearHeader();
	
	m_httpManager.AppendParameter( "list", strList );
	m_httpManager.AppendParameter( "userno", m_UserNo.c_str() );
	m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
	
	MakeDefaultHeader( m_httpManager.GetParamLength() );
	
	try
	{
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/keys/renew.json");

		BOOL bRet = m_httpManager.Request(OrgPath , CHttpManagerEx::req_put );
		
		CString strMsg;
		std::string strResult;		
		
		strResult = m_httpManager.GetResultString();
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				std::string strDescription;
				dwRet = GetErrorCode(&root, &strDescription);
				
				if(dwRet != ACSERVER_ERROR_NONE)
				{
					strMsg.Format("[MOBILEKEY] AutoUpdateSet GerErrorCode [%d]", dwRet);
					if(theApp.m_bDebugMessage) message_output(strMsg);					
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] AutoUpdateSet parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("AutoUpdateSet() Request Exception Error!");
	}
	
	return dwRet;
}

DWORD CMobileKeyProcessor::ManualRenewal(PK_MKEY_MANUAL_UPDATE mkey_manual_update)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;

	
	char sStartDate[12 + 1] = {0,};
	char sEndDate[12 + 1] = {0,};
	char sKeyNo[18 + 1] = {0,};

	memcpy(&sStartDate, &mkey_manual_update.bvaliddt, sizeof(mkey_manual_update.bvaliddt));
	memcpy(&sEndDate, &mkey_manual_update.evaliddt, sizeof(mkey_manual_update.evaliddt));
	memcpy(&sKeyNo, mkey_manual_update.keyno, sizeof(mkey_manual_update.keyno));

	try
	{		
		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		m_httpManager.AppendParameter( "bvaliddt", sStartDate );
		m_httpManager.AppendParameter( "evaliddt", sEndDate );
		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
		
		MakeDefaultHeader( m_httpManager.GetParamLength() );
		
		CString strPath;
		strPath.Format("/keys/%s/renew.json", sKeyNo);
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, strPath);

		BOOL bRet = m_httpManager.Request( OrgPath, CHttpManagerEx::req_put );
		
		CString strMsg;
		std::string strResult;		
		
		strResult = m_httpManager.GetResultString();
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				std::string strDescription;
				dwRet = GetErrorCode(&root, &strDescription);
				
				if(dwRet != ACSERVER_ERROR_NONE)
				{				
					strMsg.Format("[MOBILEKEY] ManualRenewal GerErrorCode [%d]", dwRet);
					if(theApp.m_bDebugMessage) message_output(strMsg);					
				}
				else	//Success
				{
					string keyno = root.get("keyno", "").asString();
					string keycode = root.get("keycode", "").asString();
					int issuecnt = root.get("issuecnt", "").asUInt();

					//사용자 DB와 메모리를 갱신처리 해야 함.
					USER_DATA *pUserData = m_rMain.m_pUser->GetUserWithID(mkey_manual_update.uid);					
					UpdateUserMobileKeyInfo(pUserData, mkey_manual_update.uid, issuecnt, keyno.c_str(), keyno.c_str());
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] ManualRenewal parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("ManualRenewal() Request Exception Error!");
	}
	
	return dwRet;
}

DWORD CMobileKeyProcessor::GetStatus()
{
	return m_dwStatus;
}

DWORD CMobileKeyProcessor::CompareSynch(LPCTSTR keycode, PK_MKEY_MANUAL_UPDATE *pImkeyInfo)
{
 	DWORD dwRet = ACSERVER_ERROR_NONE;


	char sKeyCode[100] = {0,};

	sprintf(sKeyCode, "[{\"%s\":\"%s\"}]", "keycode", keycode);
	
	try
	{			
		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		m_httpManager.AppendParameter( "list", sKeyCode);
		m_httpManager.AppendParameter( "userno", m_UserNo.c_str() );
		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
		
		MakeDefaultHeader( m_httpManager.GetParamLength() );
		
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/keys/validperiod.json");
		
		BOOL bRet = m_httpManager.Request( OrgPath, CHttpManagerEx::req_get );
		
		CString strMsg;
		std::string strResult;		
		
		strResult = m_httpManager.GetResultString();
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				std::string strDescription;
				dwRet = GetErrorCode(&root, &strDescription);
				
				if(dwRet != ACSERVER_ERROR_NONE)
				{				
					strMsg.Format("[MOBILEKEY] CompareSynch GerErrorCode [%d]", dwRet);
					if(theApp.m_bDebugMessage) message_output(strMsg);					
				}
				else	//Success
				{
					Json::Value keys = root["list"];		
					
					keys[0].get("keycode", "").asString().c_str();
					memcpy(&pImkeyInfo->keyno, keys[0].get("keyno", "").asString().c_str(), 18);						
					memcpy(&pImkeyInfo->bvaliddt, keys[0].get("bvaliddt", "").asString().c_str(), 12);
					memcpy(&pImkeyInfo->evaliddt, keys[0].get("evaliddt", "").asString().c_str(), 12);					
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] CompareSynch parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("CompareSynch() Request Exception Error!");
	}
	
	return dwRet;
}

PK_MKEY_ISSUELOG* CMobileKeyProcessor::GetIssueLog(LPCTSTR sUUID, PK_MKEY_ISSUELOG *pIssueLog, int *nSize)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;
	

	char sKeyCode[100] = {0,};
	
	//sprintf(sKeyCode, "[{\"%s\":\"%s\"}]", "keycode", keycode);
	
	try
	{			
		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		m_httpManager.AppendParameter( "code", sUUID);
		m_httpManager.AppendParameter( "type", "2");
		m_httpManager.AppendParameter( "userno", m_UserNo.c_str() );
		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
		
		MakeDefaultHeader( m_httpManager.GetParamLength() );
		

		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/keys/history.json");
		
		BOOL bRet = m_httpManager.Request( OrgPath, CHttpManagerEx::req_get );
		
		CString strMsg;
		std::string strResult;				
		strResult = m_httpManager.GetResultString();

		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{
			
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				std::string strDescription;
				dwRet = GetErrorCode(&root, &strDescription);
				
				if(dwRet != ACSERVER_ERROR_NONE)
				{				
					strMsg.Format("[MOBILEKEY] GetIssueLog GerErrorCode [%d]", dwRet);
					if(theApp.m_bDebugMessage) message_output(strMsg);					
				}
				else	//Success
				{
					Json::Value keys = root["list"];		
					
					char sTemp[100];
					pIssueLog = new PK_MKEY_ISSUELOG[keys.size()];
					*nSize = keys.size();
					for(unsigned int i = 0; i < keys.size(); i++)
					{
						strcpy(pIssueLog[i].eventdt, keys[i].get("eventdt", "").asString().c_str());
						strcpy(pIssueLog[i].email, keys[i].get("email", "").asString().c_str());						
						strcpy(pIssueLog[i].action, keys[i].get("acttype", "").asString().c_str());
						
						sprintf(sTemp, "%s", keys[i].get("userid", "").asString().c_str());
						pIssueLog[i].uid = atoi(sTemp);
					}


				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] GetIssueLog parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("GetIssueLog() Request Exception Error!");
	}
	
	return pIssueLog;	
}

//모바일키 유효성 검사
DWORD CMobileKeyProcessor::CheckValidateMobileKey(LPCTSTR keyno)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;
	
	try
	{			
		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
		
		MakeDefaultHeader( m_httpManager.GetParamLength() );
		
		CString strPath;
		strPath.Format("/keys/%s/validate.json", keyno);
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, strPath);
		
		BOOL bRet = m_httpManager.Request( OrgPath, CHttpManagerEx::req_get );
		
		CString strMsg;
		std::string strResult;				
		strResult = m_httpManager.GetResultString();
		
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{			
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				std::string strDescription;
				dwRet = GetErrorCode(&root, &strDescription);
				
				if(dwRet != ACSERVER_ERROR_NONE)
				{				
					strMsg.Format("[MOBILEKEY] CheckValidateMobileKey GerErrorCode [%d]", dwRet);
					if(theApp.m_bDebugMessage) message_output(strMsg);					
				}
				else	//Success
				{						
					string expired = root.get("expired", "").asString();
					string bvaliddt = root.get("bvaliddt", "").asString();
					string evaliddt = root.get("evaliddt", "").asString();
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] CheckValidateMobileKey parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("CheckValidateMobileKey() Request Exception Error!");
	}
	
	return dwRet;	
}

void CMobileKeyProcessor::GetLogonInfo(MOBILE_KEY_SETUP *pAdminInfo)
{
	memcpy(pAdminInfo->szUserEMail, m_UserEMail, strlen(m_UserEMail));
	memcpy(pAdminInfo->szUserPassword, m_UserPassword, strlen(m_UserPassword));
}

void CMobileKeyProcessor::SetAdminInfo(MOBILE_KEY_SETUP *pAdminInfo)
{
	memcpy(&m_ServerDNS, pAdminInfo->szServerDNS, ACDB_MAX_DNS_NAME_LEN);
	memcpy(&m_ClientID, pAdminInfo->szClientID, ACDB_MAX_MOBILEKEY_CLIENT_ID_LEN);
	memcpy(&m_ClientSecret, pAdminInfo->szUserEMail, ACDB_MAX_MOBILEKEY_USER_EMAIL_LEN);
	memcpy(&m_UserPassword, pAdminInfo->szUserPassword, ACDB_MAX_MOBILEKEY_USER_PASSWORD_LEN);
	memcpy(&m_CountryCode, pAdminInfo->szCountryCode, SIZE_COUNTRYCODE);
	memcpy(&m_PhoneNo, pAdminInfo->szPhoneNo, ACDB_MAX_MOBILEKEY_PHONE_LEN);
	memcpy(&m_SiteCode, pAdminInfo->szSiteCode, SIZE_SITECODE);
	memcpy(&m_TimeZone, pAdminInfo->szTimeZone, SIZE_UTCZONE);
}

DWORD CMobileKeyProcessor::RegSales(char * serial)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;


	char sKeyCode[100] = {0,};	
	
	try
	{			
		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();

		m_httpManager.AppendParameter("userno", m_UserNo.c_str());
		m_httpManager.AppendParameter("serialno", serial);

		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
		
		MakeDefaultHeader( m_httpManager.GetParamLength() );
		
		
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/managers/sales.json");
		
		BOOL bRet = m_httpManager.Request( OrgPath, CHttpManagerEx::req_post );
		
		CString strMsg;
		std::string strResult;				
		strResult = m_httpManager.GetResultString();
		
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{			
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse(strResult, root);
			if(bRet)
			{
				std::string strDescription;
				dwRet = GetErrorCode(&root, &strDescription);
				
				if(dwRet != ACSERVER_ERROR_NONE)
				{				
					strMsg.Format("[MOBILEKEY] RegSales GerErrorCode [%d]", dwRet);
					if(theApp.m_bDebugMessage) message_output(strMsg);					
				}
				else	//Success
				{
					message_output("RegSales Request Success! => ", serial);	
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] RegSales parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("RegSales() Request Exception Error!");
	}
	

	return dwRet;
}

void CMobileKeyProcessor::SetLoginAccount(char * email, char * password)
{
	strcpy(m_UserEMail, email);
	strcpy(m_UserPassword, password);
}

void CMobileKeyProcessor::UpdateSiteCode(LPCTSTR sitecode)
{	
	BYTE retVal = theApp.udbMain.dbRecordUpdate("iMobileKeyAdmin", 1, "",
		"C_SiteCode", COL_VCHAR, sitecode, strlen(sitecode));

	if(retVal != RSP_OK)
	{
		message_output("iMobileKeyAdmin SiteCode Update Fail", sitecode);
	}
}

DWORD CMobileKeyProcessor::GetAdminInfo(const char * userno)
{
	CString strMsg;
	std::string strResult;
	
	DWORD dwRet = CheckStatus();
	if ( dwRet ) return dwRet;
	
	try
	{		
		if(m_bInit == FALSE)
		{
			m_bInit = Initialize();			
		}
		
		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );		
		MakeDefaultHeader( m_httpManager.GetParamLength() );
		

		CString strPath;
		strPath.Format("/managers/%s.json", userno);
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, strPath);		
		
		BOOL bRet = m_httpManager.Request(OrgPath , CHttpManagerEx::req_get );	
		
		
		strResult = m_httpManager.GetResultString();
		
		if(bRet == 1)// || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
		{		
			Json::Value root;
			Json::Reader reader;
			
			bRet = reader.parse( strResult, root );
			if ( bRet )
			{
				dwRet = GetErrorCode( &root , &strResult);			

				if ( dwRet == 0 )
				{
					Json::Value user = root["user"];

					m_UserNo = root.get( "userno", "" ).asString();	
					
					strcpy(m_UserEMail,  root.get("email", "").asString().c_str());
					
					strcpy(m_PhoneNo , root.get("mobile", "").asString().c_str());
					
					strcpy(m_SiteCode, root.get("sitecode", "").asString().c_str());
					
					strcpy(m_Company , root.get("compname", "").asString().c_str());
					
					UpdateAdminInfo();					
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] GetAdminInfo parse fail [%s]", strResult.c_str());
				if(theApp.m_bDebugMessage) message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] GetAdminInfo request fail [%s]", strResult.c_str());
			if(theApp.m_bDebugMessage) message_output(strMsg);
		}
	}
	catch(...)
	{
		if(theApp.m_bDebugMessage) message_output("GetAdminInfo() Request Exception Error!");
	}
	
	return dwRet;
}


void CMobileKeyProcessor::UpdateAdminInfo()
{
	BYTE retVal = theApp.udbMain.dbRecordUpdate("iMobileKeyAdmin", 5, "",
		"C_Email", COL_VCHAR, m_UserEMail, strlen(m_UserEMail),
		"C_Password", COL_VCHAR, m_UserPassword, strlen(m_UserPassword),
		"C_PhoneNo", COL_VCHAR, m_PhoneNo, strlen(m_PhoneNo),
		"C_SiteCode", COL_VCHAR, m_SiteCode, strlen(m_SiteCode),
		"C_Company", COL_VCHAR, m_Company, strlen(m_Company));

	if(retVal != RSP_OK)
	{
		message_output("CMobileKeyProcessor::UpdateAdminInfo() update fail!");
	}
}

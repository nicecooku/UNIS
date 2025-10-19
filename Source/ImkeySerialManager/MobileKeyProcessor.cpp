// MobileKeyProcessor.cpp: implementation of the CMobileKeyProcessor class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "ImkeySerialManager.h"
#include "MobileKeyProcessor.h"
#include <PROCESS.H>


#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

UINT WINAPI ReqProcStart(LPVOID pParam)
{
	CMobileKeyProcessor *pProcessor = (CMobileKeyProcessor *)pParam;
	if(pProcessor)
	{
		pProcessor->ReqProc();
	}
	return 0;
}


CMobileKeyProcessor::CMobileKeyProcessor(CMainFrame& rMain): m_rMain(rMain)
{
	InitializeCriticalSection(&m_cs);

	m_bThreadRun = FALSE;
	m_AccessToken = "";
	m_nRetryCount = 0;
	m_hReqThread = NULL;
	m_bInit = FALSE;
	m_timeAccessTokenExpire = 0;

	m_dwStatus = STATUS_MOBILE_KEY_NOT_LOGIN /*| STATUS_MOBILE_KEY_NOT_GET_TERMINALINFO | STATUS_MOBILE_KEY_NOT_GET_SERVERKEY | STATUS_MOBILE_KEY_NOT_MAKE_MOBILEKEY*/;

	StartThread();
}

CMobileKeyProcessor::~CMobileKeyProcessor()
{
	m_bThreadRun = FALSE;
	m_httpManager.Close();
	DeleteCriticalSection(&m_cs);
}

void CMobileKeyProcessor::StartThread()
{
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
			//	RefreshAccessToken();
		}
		//else if( m_dwStatus & STATUS_MOBILE_KEY_NOT_LOGIN == 1 && m_RefreshToken.length() > 0 )
// 		else if(m_dwStatus != ACSERVER_ERROR_NONE && strlen(m_RefreshToken.c_str()) > 0)
// 		{
// 			if(m_nRetryCount  > 5)
// 			{
// 				continue;
// 			}
// 			
// 			
// 			if ( m_dwStatus & STATUS_MOBILE_KEY_NOT_LOGIN )
// 			{
// 				if( strlen(m_UserEMail) <= 0 || strlen(m_UserPassword) <= 0 )
// 				{
// 					m_nRetryCount++;
// 					continue;
// 				}
// 				if(LoginAdmin() != ACSERVER_ERROR_NONE)
// 				{
// 					m_nRetryCount++;			
// 				}				
// 			}
// 		}	
// 		else if( strlen(m_RefreshToken.c_str()) <= 0)
// 		{
// 			
// 		}
// 		
// 		if(m_nRetryCount > 5)	//재시도가 5번 이상이면 refreshtoken 처리하지 않음
// 		{
// 			continue;
// 		}
		
		
TOKEN:
		//if(m_bInit == TRUE && strlen(m_UserNo.c_str()) > 0)
		if(m_bInit == TRUE)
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

BOOL CMobileKeyProcessor::Initialize()
{
	DWORD dwRet = ACDBSVR_ERR_NONE;
	
	// DB로 부터 Mobile Setup 정보를 가져옴
	
	GetMobileKeySetting();
	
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
				strcpy(m_ServerDNS, strProtocol.Left(nIdx));
			}
		}
		
		bRet = m_httpManager.Open(nPort, ""/*"MOBILE/KEY"*/, m_ServerDNS );
		
		if(bRet == 0)
		{
			message_output("<<<<<<<<<<<<<<<<<<<<    Http Open Fail    >>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>");
		}
		
	}
	
	int a,b,c,d;
	a = strlen( m_ClientID );
	b = strlen( m_ClientSecret );
	c = strlen( m_UserEMail );
	d = strlen( m_UserPassword );
	if ( a == 0 || b == 0 || c == 0 || d == 0 )
		m_dwStatus |= STATUS_MOBILE_KEY_NOT_LOGIN;
	
	
	message_output("CMobileKeyProcessor::Initialize() OK");
	
	return dwRet == ACDBSVR_ERR_NONE;
}

BOOL CMobileKeyProcessor::RefreshAccessToken()
{
	DWORD dwRet = ACSERVER_ERROR_NONE;

	if( m_timeAccessTokenExpire != 0 )
	{
		time_t timeCur = time(NULL);
		time_t timeRemain = m_timeAccessTokenExpire - timeCur;
		
		//만료 시간이 20초 이상이 남았으면 기존것을 그대로 사용
		if (timeRemain >= 20 )
		{
			return TRUE;
		}
	}
	
	message_output("CMobileKeyProcessor::RefreshAccessToken() ");
	
	if( strlen(m_UserEMail) <= 0 || strlen(m_UserPassword) <= 0)
	{
		return FALSE;
 	}

	
	m_httpManager.ClearParameter();
	m_httpManager.ClearHeader();
	
	if( m_AccessToken.length() == 0 || m_RefreshToken.length() == 0 )
	{
		m_httpManager.AppendParameter("grant_type","password");
		m_httpManager.AppendParameter("client_id", m_ClientID);
		m_httpManager.AppendParameter("client_secret", m_ClientSecret );
		m_httpManager.AppendParameter("username", m_UserEMail );
		m_httpManager.AppendParameter("password", m_UserPassword );
	}
	else
	{
		m_httpManager.AppendParameter( "grant_type", "refresh_token" );
		m_httpManager.AppendParameter( "client_id", m_ClientID );
		m_httpManager.AppendParameter( "client_secret", m_ClientSecret );
		m_httpManager.AppendParameter( "refresh_token", m_RefreshToken.c_str() );
	}
	
	m_httpManager.MakeParameter(CHttpManagerEx::url_encode);
	
	MakeDefaultHeader(m_httpManager.GetParamLength(), FALSE);
	
	CString strMsg;
	std::string strResult = "";

	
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
				m_AccessToken = root.get("access_token", "").asString();
				m_RefreshToken = root.get("refresh_token", "").asString();
				
				int expires_in = root.get("expires_in", 0).asInt();
				
				m_timeAccessTokenExpire = time(NULL) + (time_t)expires_in;
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] RefreshAccessToken Parse fail [%s]", strResult.c_str());
				message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] RefreshAccessToken request fail");
			message_output(strMsg);
		}
	}
	catch(...)
	{
		message_output("RefreshAccessToken() Request Exception Error!");
	}
	
	return dwRet;
}

void CMobileKeyProcessor::MakeDefaultHeader(UINT nParamSize, BOOL bAccessToken)
{
	m_httpManager.ClearHeader();
	m_httpManager.AppendHeader( "Accept: */*" );
	m_httpManager.AppendHeader( "User-Agent: Mozilla/4.0 (compatible; MSIE 6.0;* Windows NT)" );
	m_httpManager.AppendHeader( "Content-type: application/x-www-form-urlencoded;charset=UTF-8" );
	if ( bAccessToken )
		m_httpManager.AppendHeader( "Authorization: Bearer %s", m_AccessToken.c_str() );
	m_httpManager.AppendHeader( "Content-length: %d", nParamSize );
	m_httpManager.MakeHeader();
}

DWORD CMobileKeyProcessor::UploadPartnerList(char *pPartnerList)
{
 	DWORD dwRet = ACSERVER_ERROR_NONE;
	
// 	if ( m_UserNo.length() == 0 )
// 		dwRet = LoginAdmin();
	
	m_httpManager.ClearParameter();
	m_httpManager.ClearHeader();
	
	m_httpManager.AppendParameter( "list", pPartnerList );	
	m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
	
	MakeDefaultHeader( m_httpManager.GetParamLength() );
	
	try
	{
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/data/partner.json");
		
		BOOL bRet = m_httpManager.Request(OrgPath , CHttpManagerEx::req_post);
		
		CString strMsg;
		std::string strResult;		
		
		strResult = m_httpManager.GetResultString();
		if(bRet == 1 || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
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
					strMsg.Format("[MOBILEKEY] UploadPartnerList GerErrorCode [%d]", dwRet);
					message_output(strMsg);					
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] UploadPartnerList parse fail [%s]", strResult.c_str());
				message_output(strMsg);
			}
		}
		else
		{
			
		}
	}
	catch(...)
	{
		message_output("UploadPartnerList() Request Exception Error!");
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

DWORD CMobileKeyProcessor::UploadOrderList(char *pOrderList)
{
	DWORD dwRet = ACSERVER_ERROR_NONE;
	
// 	if ( m_UserNo.length() == 0 )
// 		dwRet = LoginAdmin();
	
	m_httpManager.ClearParameter();
	m_httpManager.ClearHeader();
	
	m_httpManager.AppendParameter( "list", pOrderList );	
	m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
	
	MakeDefaultHeader( m_httpManager.GetParamLength() );
	
	try
	{
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/data/orderlist.json");
		
		BOOL bRet = m_httpManager.Request(OrgPath , CHttpManagerEx::req_post);
		
		CString strMsg;
		std::string strResult;		
		
		strResult = m_httpManager.GetResultString();
		if(bRet == 1 || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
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
					strMsg.Format("[MOBILEKEY] UploadOrderList GerErrorCode [%d]", dwRet);
					message_output(strMsg);					
				}
			}
			else
			{
				dwRet = ACSERVER_ERROR_MOBILEKEY_PARSE_FAIL;
				strMsg.Format("[MOBILEKEY] UploadOrderList parse fail [%s]", strResult.c_str());
				message_output(strMsg);
			}
		}
		else
		{
			
		}
	}
	catch(...)
	{
		message_output("UploadOrderList() Request Exception Error!");
	}
	
	return dwRet;
}

void CMobileKeyProcessor::GetMobileKeySetting()
{
	strcpy(m_ServerDNS, theApp.szServerDNS);
	m_strUrlPath = theApp.szMobileKeyUrl;

	//모바일키 계정
	GetPrivateProfileString("MobileKey", "clientid", "unis", m_ClientID, sizeof(m_ClientID), theApp.m_szINIPath);	
	GetPrivateProfileString("MobileKey", "secret", "22652132BA184FBFB1F3E24CB8FC8122", m_ClientSecret, sizeof(m_ClientSecret), theApp.m_szINIPath);	
	GetPrivateProfileString("MobileKey", "useremail", "admin@unioncomm.co.kr", m_UserEMail, sizeof(m_UserEMail), theApp.m_szINIPath);	
	GetPrivateProfileString("MobileKey", "userpassword", "1", m_UserPassword, sizeof(m_UserPassword), theApp.m_szINIPath);	
}

DWORD CMobileKeyProcessor::LoginAdmin()
{
// 	DWORD dwRet = CheckStatus();
// 	if ( dwRet ) return dwRet;
	DWORD dwRet;

	try
	{		
		m_httpManager.ClearParameter();
		m_httpManager.ClearHeader();
		
		m_httpManager.AppendParameter( "email", m_UserEMail );
		m_httpManager.AppendParameter( "passwd", m_UserPassword );
		m_httpManager.MakeParameter( CHttpManagerEx::url_encode );
		
		MakeDefaultHeader( m_httpManager.GetParamLength() );
		
		char OrgPath[1024] = {0,};
		sprintf(OrgPath, "%s%s", m_strUrlPath, "/managers/login.json");
		//sprintf(OrgPath, "%s%s", m_strUrlPath, "/users/login.json");
		
		BOOL bRet = m_httpManager.Request(OrgPath , CHttpManagerEx::req_post );
		
		CString strMsg;
		std::string strResult;
		
		strResult = m_httpManager.GetResultString();
		
		if(bRet == 1 || strncmp(strResult.c_str(), "{\"errcode\":\"000\"", 16) == 0)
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
					
					m_AdminEmail = user.get("email", "").asString();
					m_LogonDt = user.get("logondt", "").asString();
					
					strcpy(m_SiteCode, user.get("sitecode", "").asString().c_str());
					
					strcpy(m_TimeZone , user.get("timezone", "").asString().c_str());
					m_RegSales = user.get("regsales", "").asString();
					
					m_dwStatus &= ~STATUS_MOBILE_KEY_NOT_LOGIN;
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
				message_output(strMsg);
			}
		}
		else
		{
			dwRet = ACSERVER_ERROR_MOBILEKEY_REQUEST_FAIL;
			strMsg.Format("[MOBILEKEY] LoginAdmin request fail [%s]", strResult.c_str());
			message_output(strMsg);
		}
	}
	catch(...)
	{
		message_output("LoginAdmin() Request Exception Error!");
	}
	
	return dwRet;
}


DWORD CMobileKeyProcessor::GetStatus()
{
	return m_dwStatus;
}

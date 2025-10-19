#include "StdAfx.h"
#include "HttpManagerEx.h"

const char HEX2DEC[256] = 
{
	/*       0  1  2  3   4  5  6  7   8  9  A  B   C  D  E  F */
	/* 0 */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* 1 */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* 2 */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* 3 */  0, 1, 2, 3,  4, 5, 6, 7,  8, 9,-1,-1, -1,-1,-1,-1,

	/* 4 */ -1,10,11,12, 13,14,15,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* 5 */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* 6 */ -1,10,11,12, 13,14,15,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* 7 */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,

	/* 8 */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* 9 */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* A */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* B */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,

	/* C */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* D */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* E */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1,
	/* F */ -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1, -1,-1,-1,-1
};

std::string UriDecode(const std::string & sSrc)
{
	// Note from RFC1630:  "Sequences which start with a percent sign
	// but are not followed by two hexadecimal characters (0-9, A-F) are reserved
	// for future extension"

	const unsigned char * pSrc = (const unsigned char *)sSrc.c_str();
	const int SRC_LEN = sSrc.length();
	const unsigned char * const SRC_END = pSrc + SRC_LEN;
	const unsigned char * const SRC_LAST_DEC = SRC_END - 2;   // last decodable '%' 

	char * const pStart = new char[SRC_LEN];
	char * pEnd = pStart;

	while (pSrc < SRC_LAST_DEC)
	{
		if (*pSrc == '%')
		{
			char dec1, dec2;
			if (-1 != (dec1 = HEX2DEC[*(pSrc + 1)])
				&& -1 != (dec2 = HEX2DEC[*(pSrc + 2)]))
			{
				*pEnd++ = (dec1 << 4) + dec2;
				pSrc += 3;
				continue;
			}
		}

		*pEnd++ = *pSrc++;
	}

	// the last 2- chars
	while (pSrc < SRC_END)
		*pEnd++ = *pSrc++;

	std::string sResult(pStart, pEnd);
	delete [] pStart;
	return sResult;
}

// Only alphanum is safe.
const char SAFE[256] =
{
	/*      0 1 2 3  4 5 6 7  8 9 A B  C D E F */
	/* 0 */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,
	/* 1 */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,
	/* 2 */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,
	/* 3 */ 1,1,1,1, 1,1,1,1, 1,1,0,0, 0,0,0,0,

	/* 4 */ 0,1,1,1, 1,1,1,1, 1,1,1,1, 1,1,1,1,
	/* 5 */ 1,1,1,1, 1,1,1,1, 1,1,1,0, 0,0,0,0,
	/* 6 */ 0,1,1,1, 1,1,1,1, 1,1,1,1, 1,1,1,1,
	/* 7 */ 1,1,1,1, 1,1,1,1, 1,1,1,0, 0,0,0,0,

	/* 8 */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,
	/* 9 */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,
	/* A */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,
	/* B */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,

	/* C */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,
	/* D */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,
	/* E */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0,
	/* F */ 0,0,0,0, 0,0,0,0, 0,0,0,0, 0,0,0,0
};

std::string UriEncode(const std::string & sSrc)
{
	const char DEC2HEX[16 + 1] = "0123456789ABCDEF";
	const unsigned char * pSrc = (const unsigned char *)sSrc.c_str();
	const int SRC_LEN = sSrc.length();
	unsigned char * const pStart = new unsigned char[SRC_LEN * 3];
	unsigned char * pEnd = pStart;
	const unsigned char * const SRC_END = pSrc + SRC_LEN;

	for (; pSrc < SRC_END; ++pSrc)
	{
		if (SAFE[*pSrc]) 
			*pEnd++ = *pSrc;
		else
		{
			// escape this char
			*pEnd++ = '%';
			*pEnd++ = DEC2HEX[*pSrc >> 4];
			*pEnd++ = DEC2HEX[*pSrc & 0x0F];
		}
	}

	std::string sResult((char *)pStart, (char *)pEnd);
	delete [] pStart;
	return sResult;
}

CHttpManagerEx::CHttpManagerEx(void)
{
	m_hInternet = NULL;
	m_hConnect = NULL;
	m_hRequest = NULL;
	m_port = CHttpManagerEx::none;
	m_canRead = 0;

	m_bMakeHeader = FALSE;
	m_bMakeParameter = FALSE;

	memset( m_tszAgent, 0, sizeof(m_tszAgent) );
	memset( m_tszDomain, 0, sizeof(m_tszDomain) );
	
	memset(m_szEncodingType, 0, sizeof(m_szEncodingType));
	memset(m_szCharset, 0, sizeof(m_szCharset));
	memset(m_szContentType, 0, sizeof(m_szContentType));
	memset(m_szBuffer, 0, sizeof(m_szBuffer));
	memset(m_szResult, 0, sizeof(m_szResult));
}

CHttpManagerEx::~CHttpManagerEx(void)
{
	Close();
}

//BOOL CHttpManagerEx::Open( iPort port, CHAR* tszAgent, CHAR* tszDomain )
BOOL CHttpManagerEx::Open( int port, CHAR* tszAgent, CHAR* tszDomain )
{
	if ( tszDomain == NULL ) return FALSE;

	Close();

	m_port = port;

	if ( tszAgent )
		strcpy( m_tszAgent, tszAgent );

	if ( tszDomain )
		strcpy( m_tszDomain, tszDomain );

	m_hInternet = InternetOpenA( tszAgent ? tszAgent : DEFAULT_AGENT, INTERNET_OPEN_TYPE_PRECONFIG, NULL, NULL, 0 );
	if ( m_hInternet == NULL ) 
	{
//		g_log.WriteLog( LOG_WARNING, 0, "[MOBILEKEY] open fail. hInternet is null\n" );
		return FALSE;
	}

	return TRUE;
}

BOOL CHttpManagerEx::Connect( CHAR* szServerName )
{
	if ( m_hInternet == NULL )
	{
		// todo. write log
		return FALSE;
	}

	//hwang
	int nPort = 80;
	CString strServerName;
	strServerName.Format("%s", szServerName);
	int nIdx = strServerName.Find(":");
	if(nIdx >= 0)
	{
		nPort = atol(strServerName.Mid(nIdx + 1));
		strServerName = strServerName.Left(nIdx);
	}

	if(m_port == CHttpManagerEx::https)
	{
		nPort = 443;
	}

	m_hConnect = InternetConnectA( m_hInternet, strServerName, nPort/*GetPortVal()*/, NULL, NULL, INTERNET_SERVICE_HTTP, 0, 0 );
	return TRUE;
}

void CHttpManagerEx::Close()
{
	if ( m_hConnect )
	{
		InternetCloseHandle( m_hConnect );
		m_hConnect = NULL;
	}

	if ( m_hInternet )
	{
		InternetCloseHandle( m_hInternet );
		m_hInternet = NULL;
	}

	m_port = CHttpManagerEx::none;
	memset( m_tszAgent, 0, sizeof(m_tszAgent) );
}

INTERNET_PORT CHttpManagerEx::GetPortVal()
{
	INTERNET_PORT retPort;

	switch ( m_port )
	{
	case http:
		retPort = INTERNET_DEFAULT_HTTP_PORT;
		break;

	case https:
		retPort = INTERNET_DEFAULT_HTTPS_PORT;
		break;

	default:
		retPort = INTERNET_DEFAULT_HTTP_PORT;
		break;
	}

	return retPort;
}

// header
void CHttpManagerEx::ClearHeader()
{
	m_listHeader.clear();
	m_strHeader = "";
	m_bMakeHeader = FALSE;
}

void CHttpManagerEx::AppendHeader( char* szHeader, ... )
{
	char buffer[10240] = {'\0',};
	memset( buffer, 0, sizeof( buffer ) );
	va_list vlArgList;		
	va_start( vlArgList, szHeader );
	vsprintf( buffer, szHeader, vlArgList );
	//sprintf( buffer, "%s", szHeader);
	va_end( vlArgList );

	m_listHeader.push_back( buffer );
}

BOOL CHttpManagerEx::MakeHeader()
{
	if ( m_listHeader.size() == 0 ) return FALSE;

	m_strHeader = "";
	std::list<std::string>::iterator iterHeader = m_listHeader.begin();
	for( ; iterHeader != m_listHeader.end() ; iterHeader++ )
	{
		m_strHeader.append( *iterHeader );
		m_strHeader.append( "\r\n" );
	}

	m_bMakeHeader = TRUE;

	return TRUE;
}

BOOL CHttpManagerEx::CheckStatus()
{
	if ( m_hInternet == NULL ) return FALSE;
	if ( m_bMakeHeader == FALSE ) return FALSE;
	if ( m_bMakeParameter == FALSE ) return FALSE;

	return TRUE;
}

// parameter
void CHttpManagerEx::ClearParameter()
{
	m_listParameter.clear();
	m_strParameter = "";
	m_bMakeParameter = FALSE;
}

void CHttpManagerEx::AppendParameter( const char* name, const char* val )
{
	_http_parameter stParameter;
	stParameter._name = name;
	stParameter._val = val;

	m_listParameter.push_back( stParameter );
}

void CHttpManagerEx::AppendParameter( const char* name, const int nVal )
{
	std::stringstream st;
	st << nVal;

	_http_parameter stParameter;
	stParameter._name = name;
	stParameter._val = st.str();

	m_listParameter.push_back( stParameter );
}

BOOL CHttpManagerEx::MakeParameter( eParamType paramType )
{
	if ( m_listParameter.size() == 0 ) return FALSE;

	std::string strTemp;
	m_strParameter = "";
	std::list<_http_parameter>::iterator iterParam = m_listParameter.begin();
	for ( ; iterParam != m_listParameter.end() ; iterParam++ )
	{
		if ( iterParam != m_listParameter.begin() )
			m_strParameter.append("&");

#if 1	//UTF-8
		if( strlen(iterParam->_val.c_str()) > 0 )
		{
			char *szBuff = new char[strlen(iterParam->_val.c_str())*3 + 1];
			ANSIToUTF8(iterParam->_val.c_str(), szBuff, strlen(iterParam->_val.c_str())*3 + 1);
			strTemp = iterParam->_name + "=" + UriEncode(szBuff);
			delete [] szBuff;
		}
		else
		{
			strTemp = iterParam->_name + "=" + "";
		}

#else
		std::string strTemp = iterParam->_name + "=" + UriEncode(iterParam->_val);
#endif

		m_strParameter.append( strTemp );
	}

	m_bMakeParameter = TRUE;

	return TRUE;
}

UINT CHttpManagerEx::GetParamLength()
{
	return (UINT) m_strParameter.length();
}

void CHttpManagerEx::CloseRequest()
{
	if ( m_hRequest )
	{
		InternetCloseHandle( m_hRequest );
		m_hRequest = NULL;
		m_canRead = 0;
	}
}

BOOL CHttpManagerEx::Request( char* szObjName, eRequestType reqType )
{
	BOOL bRet = CheckStatus();

	DWORD dwFlag = 0;
	if ( m_hConnect == NULL )
	{
		bRet = this->Connect( m_tszDomain );
		if ( !bRet ) return FALSE;
	}

	if ( m_port == https ) dwFlag |= INTERNET_FLAG_SECURE;

	CloseRequest();
	
	std::string strObjBuf = szObjName;
	if ( (reqType != req_post) && (reqType != req_put) )
	{
		strObjBuf += "?";
		strObjBuf += m_strParameter;
	}

	m_hRequest = HttpOpenRequestA( m_hConnect, GetRequestTypeString(reqType).c_str(), strObjBuf.c_str(), NULL, NULL, NULL, dwFlag, 0 );
	if ( m_hRequest == NULL )
		return FALSE;

	if( m_canRead != -1 && m_canRead > 0 )
	{
		CloseRequest();
		return FALSE;
		//throw SOAPException("Didn't finish reading request!");
	}

	BOOL bSendSuccess = WriteData( (char*)m_strHeader.c_str(), (char*)m_strParameter.c_str(), m_strParameter.length() );
	if ( bSendSuccess == FALSE ) return FALSE;

	DWORD qsize = sizeof(m_canRead);

	if (!HttpQueryInfo(m_hRequest,
		HTTP_QUERY_CONTENT_LENGTH |
		HTTP_QUERY_FLAG_NUMBER, &m_canRead, &qsize, NULL))
		m_canRead = size_t(-1);

	char qbuf[2048];
	qsize = sizeof(qbuf);
	if( !HttpQueryInfoA(m_hRequest, HTTP_QUERY_CONTENT_TYPE, qbuf, &qsize, NULL) )
		qbuf[0] = 0;

	ParseContentType( qbuf );

	qsize = sizeof(qbuf);
	if( !HttpQueryInfoA(m_hRequest, HTTP_QUERY_CONTENT_ENCODING, qbuf, &qsize, NULL))
		qbuf[0] = 0;

	memset( m_szEncodingType, 0, sizeof( m_szEncodingType) );
	strcpy( m_szEncodingType, qbuf );

	memset( m_szBuffer, 0, sizeof( m_szBuffer ) );
	DWORD dwRead = ReadData( m_szBuffer, sizeof( m_szBuffer ) );	

	if ( strcmp( "UTF-8", m_szCharset ) == 0 )
		UTF8ToANSI( m_szBuffer, m_szResult, READ_BUF_SIZE );
	else
		strcpy( m_szResult, m_szBuffer );

	return TRUE;
}

void CHttpManagerEx::ParseContentType( const char* type )
{
	memset( m_szCharset, 0, sizeof( m_szCharset ) );
	memset( m_szContentType, 0, sizeof( m_szContentType ) );

	//strcpy( m_szCharset, "US-ASCII" );
	//strcpy( m_szContentType, "text/xml" );

	if( type )
	{
		const char *ct = type;
		
		while (*ct)
		{
			int c = *ct++;
			if (c == ' ' || c == ';' || c == 0)
			{
				memset( m_szContentType, 0, sizeof( m_szContentType ) );
				strncpy( m_szContentType, type, ct-type -1 );
				break;
			}
		}


		const char *cs = strstr(type, "charset=");
		if (cs)
		{
			cs += 8;
			if (*cs == '\"')
				++cs;
			const char *end = cs;

			while (*end && *end != '\"' && *end != ';' && *end != ' ')
				++end;

			memset( m_szCharset, 0, sizeof( m_szCharset ) );
			strncpy( m_szCharset, cs, end - cs );
		}
	}
}

BOOL CHttpManagerEx::WriteData( char *szHeader, char *szPacket, int nPacketSize )
{
	bool sendSuccess = false;
	bool sentCert = false;
	DWORD dwCode = 0;
	DWORD dwSize = sizeof(dwCode);

	do
	{
		sendSuccess = HttpSendRequest(m_hRequest, szHeader, DWORD(-1), (void *)szPacket, nPacketSize );
		DWORD dwError = GetLastError();
//		sendSuccess = HttpSendRequestA(m_hRequest, szHeader, strlen(szHeader), (void *)szPacket, nPacketSize );

		if (!HttpQueryInfoA(m_hRequest,
			HTTP_QUERY_STATUS_CODE | HTTP_QUERY_FLAG_NUMBER,
			&dwCode, &dwSize, NULL))
		{
			CloseRequest();
			return false;
			//throw SOAPException("Failed to get back server status code.");
		}

		if (!sendSuccess)
		{
			if (sentCert)
			{
				if (dwCode == 403)
				{
					//
					// Okay, we tried once already to send a certificate
					// and it failed.  This means the user hit "cancel"
					CloseRequest();
					return false;
					//throw SOAPException("Endpoint requires a client certificate.");
				}
			}

			DWORD dwError = GetLastError();
			if (dwError == ERROR_INTERNET_CLIENT_AUTH_CERT_NEEDED)
			{
				/*
				if (InternetErrorDlg(	GetDesktopWindow(),
										m_hRequest,
										ERROR_INTERNET_CLIENT_AUTH_CERT_NEEDED,
										FLAGS_ERROR_UI_FILTER_FOR_ERRORS		|
										FLAGS_ERROR_UI_FLAGS_GENERATE_DATA		|
										FLAGS_ERROR_UI_FLAGS_CHANGE_OPTIONS,
										NULL) != ERROR_SUCCESS )
										*/
				{
					CloseRequest();
					return false;
					//throw SOAPException("Failed to select client authentication certificate.");
				}
				sentCert = true;
			}
			else
			{
				CloseRequest();
				return false;
				//throw SOAPSocketException("Failed to send request: %s", GetErrorInfo());
			}
		}
		else
		{
			if (dwCode == HTTP_STATUS_PROXY_AUTH_REQ)
			{
				sendSuccess = FALSE;
				/*
				if ( InternetErrorDlg(GetDesktopWindow(),
						m_hRequest, ERROR_INTERNET_INCORRECT_PASSWORD,
						FLAGS_ERROR_UI_FILTER_FOR_ERRORS |
						FLAGS_ERROR_UI_FLAGS_GENERATE_DATA |
						FLAGS_ERROR_UI_FLAGS_CHANGE_OPTIONS,
						NULL) == ERROR_SUCCESS )
						*/
						// this looks wrong but ERROR_SUCCESS is returned if the user cancels
				{
					CloseRequest();
					return false;
					//throw SOAPException("Failed to authenticate with the proxy.");
				}
			}
		}
	} while (!sendSuccess);

	if (dwCode != 500 && dwCode != 200)
	{
		CloseRequest();
		return false;
		//throw SOAPException("Unexpected server response code: %d", dwCode);
	}

	return sendSuccess;
}

DWORD CHttpManagerEx::ReadData( char *szBuffer, int nBuffSize )
{
	DWORD read = 0;
	const DWORD dwBufSize = 512;
	char buffer[dwBufSize]= {0, };
	DWORD nOffset = 0;
	
	if (m_hRequest)
	{
		do 
		{
			if (m_canRead != -1 && m_canRead < nBuffSize )
				nBuffSize = m_canRead;

			if( !InternetReadFile( m_hRequest, buffer, dwBufSize, &read ) )
			{
				CloseRequest();
				return 0;
			}

			if( m_canRead != -1 )
			{
				if( read > m_canRead )
				{
					CloseRequest();
					return 0;
				}
				m_canRead -= read;
			}

			if ( read )
			{
				memcpy( szBuffer + nOffset, buffer, read );
				nOffset += read;
			}

		} while ( read > 0 );

		if ( read || m_canRead )
		{
			CString strMsg;
			strMsg.Format("[HttpManager] Read data remain -> read[%d]  m_canRead[%d]\n", read, m_canRead );			
			message_output(strMsg);
		}


		if (m_canRead == 0 || read == 0)  
			CloseRequest();
	}

	return nOffset;

	/*
	DWORD read = 0;
	if (m_hRequest)
	{
		if (m_canRead != -1 && m_canRead < nBuffSize )
			nBuffSize = m_canRead;

		if( !InternetReadFile( m_hRequest, szBuffer, nBuffSize, &read ) )
		{
			CloseRequest();
			return 0;
		}

		if( m_canRead != -1 )
		{
			if( read > m_canRead )
			{
				CloseRequest();
				return 0;
			}
			m_canRead -= read;
		}

		if (m_canRead == 0 || read == 0)
			CloseRequest();
	}

	return read;
	*/
}

void CHttpManagerEx::UTF8ToANSI(const char* szUTF8, char* szAnsi, UINT nAnsiMaxSize)
{
	if ( szUTF8 == NULL || szAnsi == NULL ) return;
	
	WCHAR *pBuf = new WCHAR[ nAnsiMaxSize ];
	MultiByteToWideChar( CP_UTF8, 0, szUTF8, -1, pBuf, nAnsiMaxSize );
	WideCharToMultiByte( CP_ACP, 0, pBuf, -1, szAnsi, nAnsiMaxSize, NULL, NULL );
	delete [] pBuf;
}

void CHttpManagerEx::ANSIToUTF8(const char* szAnsi, char* szUTF8, UINT nUTF8MaxSize)
{
	if ( szUTF8 == NULL || szAnsi == NULL ) return;
	
	WCHAR *pBuf = new WCHAR[ nUTF8MaxSize ];
	MultiByteToWideChar( CP_ACP, 0, szAnsi, -1, pBuf, nUTF8MaxSize );
	WideCharToMultiByte( CP_UTF8, 0, pBuf, -1, szUTF8, nUTF8MaxSize, NULL, NULL );
	delete [] pBuf;
}


std::string CHttpManagerEx::GetResultString()
{
	return (std::string) m_szResult;
}

std::string CHttpManagerEx::GetRequestTypeString( eRequestType reqType )
{
	std::string strReturn;

	switch ( reqType )
	{
	case  req_get:			strReturn = "GET";			break;
	case  req_post:			strReturn = "POST";			break;
	case  req_put:			strReturn = "PUT";			break;
	case  req_patch:		strReturn = "PATCH";		break;
	case  req_delete:		strReturn = "DELETE";		break;
	case  req_copy:			strReturn = "COPY";			break;
	case  req_head:			strReturn = "HEAD";			break;
	case  req_options:		strReturn = "OPTIONS";		break;
	case  req_link:			strReturn = "LINK";			break;
	case  req_unlink:		strReturn = "UNLINK";		break;
	case  req_purge:		strReturn = "PURGE";		break;
		
	}

	return strReturn;
}
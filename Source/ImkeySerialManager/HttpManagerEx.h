#pragma once
#include <WinInet.h>
#include <string>
#include <list>
#include <sstream>

#define DEFAULT_AGENT		"NGAC/AGENT"
#define READ_BUF_SIZE		10240

class CHttpManagerEx
{
public:
	void UTF8Converter(LPCTSTR lpsz, char *pDest);
	CHttpManagerEx(void);
	~CHttpManagerEx(void);

	enum iPort{ none, file, http, https, ftp, unknown };
	enum eParamType{ form_data, url_encode, raw };
	enum eRequestType{ req_get, req_post, req_put, req_patch, req_delete, req_copy, req_head, req_options, req_link, req_unlink, req_purge };

	typedef struct _http_parameter{
		std::string _name;
		std::string _val;
	};
	
	BOOL Open( int port, CHAR* tszAgent, CHAR* tszDomain );	
	//BOOL Open( iPort port, CHAR* tszAgent, CHAR* tszDomain );	
	BOOL Connect( CHAR* szServerName );
	void Close();

	INTERNET_PORT GetPortVal();

	// header
	void ClearHeader();
	void AppendHeader( char* szHeader, ... );
	BOOL MakeHeader();


	// parameter
	void ClearParameter();
	void AppendParameter( const char* name, const char* val );
	void AppendParameter( const char* name, const int nVal );

	BOOL MakeParameter( eParamType paramType );
	UINT GetParamLength();
	
	// ---
	BOOL Request( char* szObjName, eRequestType reqType );

	void ParseContentType( const char* type );
	BOOL WriteData( char *szHeader, char *szPacket, int nPacketSize );
	DWORD ReadData( char *szBuffer, int nBuffSize );

	void UTF8ToANSI(const char* szUTF8, char* szAnsi, UINT nAnsiMaxSize);
	void ANSIToUTF8(const char* szAnsi, char* szUTF8, UINT nUTF8MaxSize);

	std::string GetResultString();
	std::string GetRequestTypeString( eRequestType reqType );


private:
	HINTERNET	m_hInternet;
	HINTERNET	m_hConnect;
	HINTERNET	m_hRequest;

	//iPort		m_port;
	int			m_port;
	size_t		m_canRead;

	CHAR		m_tszAgent[256];
	CHAR		m_tszDomain[256];
	
	char		m_szEncodingType[64];
	char		m_szCharset[64];
	char		m_szContentType[64];
	
	char		m_szBuffer[READ_BUF_SIZE];
	char		m_szResult[READ_BUF_SIZE];

	BOOL		m_bMakeHeader;
	BOOL		m_bMakeParameter;

	std::list<std::string> m_listHeader;
	std::string m_strHeader;

	std::list<_http_parameter> m_listParameter;
	std::string m_strParameter;

	BOOL CheckStatus();
	void CloseRequest();
};

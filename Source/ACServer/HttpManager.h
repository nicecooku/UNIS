#pragma once

typedef LPVOID HINTERNET;
typedef HINTERNET * LPHINTERNET;

#define DEFAULT_USERAGENT "NGAC/AGENT"

class HttpManager
{
public:
	HttpManager(void);
	~HttpManager(void);

	typedef enum
	{
		none,		// not set
		file,		// file system
		http,		// http
		https,		// secure http
		ftp,		// ftp
		unknown // unknown, couldn't parse
	} UrlProtocol;

	const char* GetErrorInfo();

	void CloseRequest();
	void Close();

	BOOL HttpOpen( UrlProtocol protocol, char *szAgent );

	size_t GenericEventDefinitionsAll( char *szHostName, int nPort );
	size_t GenericEvent( char *szHostName, int nPort, char *szGUID );
	size_t SendAuthenticate( char *szHostName, int nPort, char *szUsername, char *szPassword);
	size_t CreateGenericEventDefinition( char *szHostName, int nPort );
	size_t CreateGenericEvent( char *szHostName, int nPort, char *szID, char *szName, char *szAuthResult, char *szDateTime, char *szGUID );
	size_t CreateGenericEventEx( char *szHostName, int nPort, char *szID, char *szName, char *szAuthResult, char *szDateTime, char *szGUID, char *szFileName );
	size_t UpdateGenericEvent( char *szHostName, int nPort, char *szFileName, char *szGUID );
	size_t DeleteGenericEventDefinition( char *szHostName, int nPort );

	void ParseData( const char *szStartTag, const char *szEndTag, const char *cData, char *szResult, int nResultSize );
	void ParseContentType( const char *ctype );

	BOOL WriteData( char *szHeader, char *szPacket, int nPacketSize );
	DWORD ReadData( char *szBuffer, int nBuffSize );

	int base64_encode(char *text, int numBytes, char **encodedText, int *nEncodedSize );
	int base64_decode(char *text, unsigned char *dst, int numBytes );

private:
	
	UrlProtocol		m_protocol;	// Enum for the proto
	
	char m_szAgent[256];
	char m_szEncodingType[64];
	char m_szCharset[64];
	char m_szContentType[64];
	char m_szToken[64];

	char m_szBuffer[4096];

	BOOL m_keepAlive;

	size_t m_canRead;

	HINTERNET		m_hInternet;
	HINTERNET		m_hConnect;
	HINTERNET		m_hRequest;
};

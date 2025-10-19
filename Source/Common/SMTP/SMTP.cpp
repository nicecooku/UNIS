// SMTP.cpp: implementation of the CSMTP class.
// Copyright (c) 1998, Wes Clyburn
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include"longstr.h"
#include "SMTP.h"
#include "Base64.h"
#include "mimemessage.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

// Static member initializers
//

// Note: the order of the entries is important.
//       They must be synchronized with eResponse entries. 
CSMTP::response_code CSMTP::response_table[] =
{
	// GENERIC_SUCCESS
	{ 250, _T( "SMTP server error" ) },

	// CONNECT_SUCCESS
	{ 220, _T( "SMTP server not available" ) },

	// DATA_SUCCESS
	{ 354, _T( "SMTP server not ready for data" ) },

	// QUIT_SUCCESS
	{ 221, _T( "SMTP server didn't terminate session" ) },

	// AUTHENTICATION_SUCCESS
	{ 334, _T( "SMTP server didn't support authentication" ) },

	// AUTHENTICATION_AUTHENTICATED
	{ 235, _T( "SMTP server didn't authenticate user" ) }
};


//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
CSMTP::CSMTP()
{
	AfxSocketInit();
	m_sSMTPServerHostName = "";
	m_nPort = SMTP_PORT;
	m_bConnected = FALSE;
	m_sErrDetail = _T( "OK" );
	response_buf = NULL;
}

CSMTP::CSMTP( LPCTSTR szSMTPServerName, UINT nPort )
{
	AfxSocketInit();
	m_sSMTPServerHostName = szSMTPServerName;
	m_nPort = nPort;
	m_bConnected = FALSE;
	m_sErrDetail = _T( "OK" );
	response_buf = NULL;
}

CSMTP::CSMTP( LPCTSTR user, LPCTSTR password, LPCTSTR szSMTPServerName, UINT nPort)
{
	AfxSocketInit();
	m_sSMTPServerHostName = szSMTPServerName;
	m_nPort = nPort;
	m_bConnected = FALSE;
	m_sErrDetail = _T( "OK" );
	response_buf = NULL;
	m_sUser = user;
	m_sPassword = password;
}

CSMTP::~CSMTP()
{
	Disconnect();
}


void CSMTP::SetServerProperties( LPCTSTR szSMTPServerName, UINT nPort)
{
	ASSERT( szSMTPServerName != NULL );
	// Needs to be safe in non-debug too
	if( szSMTPServerName == NULL ) return;
	m_sSMTPServerHostName = szSMTPServerName;
	m_nPort = nPort;
}

void CSMTP::SetServerProperties( LPCTSTR user, LPCTSTR password, LPCTSTR szSMTPServerName, UINT nPort)
{
	m_sUser = user;
	m_sPassword = password;

	SetServerProperties( szSMTPServerName, nPort );
}

bool CSMTP::SendMail(LPCSTR mFROM, LPCSTR mTO, LPCSTR mCC, LPCSTR mBCC, LPCSTR mSENDER, LPCSTR mSUBJECT, LPCSTR mBODY, LPCSTR mATTACH)
{
	bool bResult = true;

	// Message Define
	CMIMEMessage mmsg;
	mmsg.m_sFrom = mFROM;
	mmsg.m_sSender = mSENDER;

	if(strlen(mTO)>0) mmsg.AddMultipleRecipients(mTO);
	if(strlen(mCC)>0) mmsg.AddMultipleRecipients(mCC, CMailMessage::CC);
	if(strlen(mBCC)>0) mmsg.AddMultipleRecipients(mBCC, CMailMessage::BCC);
	if(strlen(mATTACH)>0) mmsg.AddMIMEPart(mATTACH,CMIMEMessage::APPLICATION_OCTETSTREAM,"");
	
	mmsg.m_sSubject = mSUBJECT;
	mmsg.m_sBody += mBODY;
	mmsg.FormatMessage();

	// Send Mail(ServerConnect->MailSend->ServerDisconnect)
	CString Msg;

	if(Connect())
	{
		if(!SendMailMessage(&mmsg, true))
		{
			m_sErrClass.Format("Send fail(%s)", mmsg.m_sSubject);
			bResult = false;
		}
	}
	else
	{
		m_sErrClass.Format("Connect fail(%s)", m_sSMTPServerHostName);
		bResult = false;
	}

	if(!Disconnect())
	{
		m_sErrClass.Format("Disconnect fail(%s)", m_sSMTPServerHostName);
		bResult = false;
	}
	return bResult;
}

CString CSMTP::GetErrorString()
{
	CString str;
	str.Format("%s:%s", m_sErrClass, m_sErrDetail);
	return str;
}

CString CSMTP::GetServerHostName()
{
	return m_sSMTPServerHostName;
}

BOOL CSMTP::Connect()
{
	ASSERT( !m_sSMTPServerHostName.IsEmpty());
	CString sHello;
	TCHAR local_host[ 80 ];	// Warning: arbitrary size
	if( m_bConnected )
		return TRUE;
	
	try
	{
		// This will be deleted in Disconnect();
		response_buf = new TCHAR[ RESPONSE_BUFFER_SIZE ];

		// I can't count on all class users' applications
		// to have exception-throwing operator-new implementations,
		// so I'll soul-kiss the ones that don't.
		if( response_buf == NULL )
		{
			m_sErrDetail = _T( "Not enough memory" );
			return FALSE;
		}
	}
	catch( CException *e )
	{
		response_buf = NULL;
		m_sErrDetail = _T( "Not enough memory" );
		delete e;
		return FALSE;
	}

	if( !m_wsSMTPServer.Create() )
	{
		m_sErrDetail = _T( "Unable to create the socket." );
		delete response_buf;
		response_buf = NULL;
		return FALSE;
	}
	if( !m_wsSMTPServer.Connect( GetServerHostName(), GetPort() ) )
	{
		m_sErrDetail = _T( "Unable to connect to server" );
		m_wsSMTPServer.Close();
		delete response_buf;
		response_buf = NULL;
		return FALSE;
	}
	if( !get_response( CONNECT_SUCCESS ) )
	{
		m_sErrDetail = _T( "Server didn't respond." );
		m_wsSMTPServer.Close();
		delete response_buf;
		response_buf = NULL;
		return FALSE;
	}
	gethostname( local_host, 80 );

	if( m_sUser.GetLength() )
		sHello.Format( _T( "EHLO %s\r\n" ), local_host );
	else
		sHello.Format( _T( "HELO %s\r\n" ), local_host );

	m_wsSMTPServer.Send( (LPCTSTR)sHello, sHello.GetLength() );
	if( !get_response( GENERIC_SUCCESS ) )
	{
		m_wsSMTPServer.Close();
		delete response_buf;
		response_buf = NULL;
		return FALSE;
	}


	if( m_sUser.GetLength() ) 
	{
		CString command = _T("AUTH LOGIN\r\n");
		m_wsSMTPServer.Send(command, command.GetLength());
		if( !get_response(AUTHENTICATION_SUCCESS) )
		{
			m_wsSMTPServer.Close();
			delete response_buf;
			response_buf = NULL;
			return FALSE;
		}

		CBase64 coder;

		CString encodedUser = coder.Encode(m_sUser, m_sUser.GetLength()) + _T("\r\n");

		m_wsSMTPServer.Send(encodedUser, encodedUser.GetLength());
		if( !get_response(AUTHENTICATION_SUCCESS) )
		{
			m_wsSMTPServer.Close();
			delete response_buf;
			response_buf = NULL;
			return FALSE;
		}

		CString encodedPassword = coder.Encode(m_sPassword, m_sPassword.GetLength()) + _T("\r\n");

		m_wsSMTPServer.Send(encodedPassword, encodedPassword.GetLength());
		if( !get_response(AUTHENTICATION_AUTHENTICATED) )
		{
			m_wsSMTPServer.Close();
			delete response_buf;
			response_buf = NULL;
			return FALSE;
		}
	}

	m_bConnected = TRUE;
	return TRUE;
}

BOOL CSMTP::Disconnect()
{
	BOOL ret;
	if( !m_bConnected )
		return TRUE;
	// Disconnect gracefully from the server and close the socket
	CString sQuit = _T( "QUIT\r\n" );
	m_wsSMTPServer.Send( (LPCTSTR)sQuit, sQuit.GetLength() );

	// No need to check return value here.
	// If it fails, the message is available with GetLastError
	ret = get_response( QUIT_SUCCESS );
	m_wsSMTPServer.Close();

	if( response_buf != NULL )
	{
		delete[] response_buf;
		response_buf = NULL;
	}

	m_bConnected = FALSE;
	return ret;
}

UINT CSMTP::GetPort()
{
	return m_nPort;
}

CString CSMTP::GetLastError()
{
	return m_sErrDetail;
}

BOOL CSMTP::SendMailMessage(CMailMessage * msg,bool SoonFormated)
{
	ASSERT( msg != NULL );
	if( !m_bConnected )
	{
		m_sErrDetail = _T( "Must be connected" );
		return FALSE;
	}
	if(!SoonFormated)
	{
		if( FormatMailMessage( msg ) == FALSE )
		{
			return FALSE;
		}
	}
	if( transmit_message( msg ) == FALSE )
	{
		return FALSE;
	}
	return TRUE;
}

BOOL CSMTP::FormatMailMessage( CMailMessage* msg )
{
	ASSERT( msg != NULL );
/*	if( msg->GetNumRecipients() == 0 ) // PC 3/2001 allow  no "To:"
	{
		m_sErrDetail = _T( "No Recipients" );
		return FALSE;
	}
*/
	msg->FormatMessage();
	return TRUE;
}

CString CSMTP::cook_body(CMailMessage * msg)
{
	ASSERT( msg != NULL );
	CLongString sTemp;
	int Len=msg->m_sBody.GetLength();
	LPCSTR pIn=msg->m_sBody.GetBuffer(Len);
	sTemp.OptimizeGrowing(300000);
	int Indx=0;
	char c=0;
	char Oldc;
	if(memcmp(pIn,".\r\n",3)==0)
	{
		sTemp += ".";
		Indx++;
	}
	
	while(Indx<Len)
	{
		Oldc=c;
		c=pIn[Indx++];
		if(c=='\n')
		{
			if(Oldc!='\r')
			{
				sTemp += '\r';
			}		
			if(pIn[Indx]=='.')
			{
				if(Indx<Len-1)
				{
					if( (pIn[Indx+1]=='\r') || (pIn[Indx+1]=='\n') )
					{
						sTemp += "\n.";
						Indx++;
						c='.';
					}

				}
			}
		}
		sTemp += c;
	}

	sTemp.EndOptimizeGrowing();

	return sTemp;
}

BOOL CSMTP::transmit_message(CMailMessage * msg)
{
	CString sFrom;
	CString sTo;
	CString sTemp;
	CString sEmail;

	ASSERT( msg != NULL );
	if( !m_bConnected )
	{
		m_sErrDetail = _T( "Must be connected" );
		return FALSE;
	}

	// Send the MAIL command
	//
	sFrom.Format( _T( "MAIL From: %s\r\n" ), (LPCTSTR)msg->m_sFrom );
	m_wsSMTPServer.Send( (LPCTSTR)sFrom, sFrom.GetLength() );
	if( !get_response( GENERIC_SUCCESS ) )
		return FALSE;
	
	// Send RCPT commands (one for each recipient)
	//
	CMailMessage::typeRecipient Type;
	for( int i = 0; i < msg->GetNumRecipients(); i++ )
	{
		msg->GetRecipient( sEmail, sTemp, Type, i );
		sTo.Format( _T( "RCPT TO: <%s>\r\n" ), (LPCTSTR)sEmail );
		m_wsSMTPServer.Send( (LPCTSTR)sTo, sTo.GetLength() );
		get_response( GENERIC_SUCCESS );
	}

	// Send the DATA command
	sTemp = _T( "DATA\r\n" );
	m_wsSMTPServer.Send( (LPCTSTR)sTemp, sTemp.GetLength() );
	if( !get_response( DATA_SUCCESS ) )
	{
		return FALSE;
	}
	// Send the header
	//
	m_wsSMTPServer.Send( (LPCTSTR)msg->m_sHeader, msg->m_sHeader.GetLength() );

	// Send the body
	//

	sTemp = cook_body( msg );
	m_wsSMTPServer.Send( (LPCTSTR)sTemp, sTemp.GetLength() );

	// Signal end of data
	//
	sTemp = _T( "\r\n.\r\n" );
	m_wsSMTPServer.Send( (LPCTSTR)sTemp, sTemp.GetLength() );
	if( !get_response( GENERIC_SUCCESS ) )
	{
		return FALSE;
	}
	return TRUE;
}

BOOL CSMTP::get_response( UINT response_expected )
{
	ASSERT( response_expected >= GENERIC_SUCCESS );
	ASSERT( response_expected < LAST_RESPONSE );

	CString sResponse;
	UINT response;
	response_code* pResp;	// Shorthand

	if( m_wsSMTPServer.Receive( response_buf, RESPONSE_BUFFER_SIZE ) == SOCKET_ERROR )
	{
		m_sErrDetail = _T( "Socket Error" );
		return FALSE;
	}
	sResponse = response_buf;

	sscanf( (LPCTSTR)sResponse.Left( 3 ), _T( "%d" ), &response );
	pResp = &response_table[ response_expected ];
	if( response != pResp->nResponse )
	{
		m_sErrDetail.Format( _T( "%d:%s" ), response, (LPCTSTR)pResp->sMessage );
		return FALSE;
	}
	return TRUE;
}

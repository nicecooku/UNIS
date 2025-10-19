// ListenSocket.cpp : implementation file
//

#include "stdafx.h"
#include "ServiceManager.h"
#include "ListenSocket.h"
#include "ClientSocket.h"
#include "Util.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CListenSocket

CListenSocket::CListenSocket()
{
	fListenSocket = false;
}

CListenSocket::~CListenSocket()
{
}

/////////////////////////////////////////////////////////////////////////////
// CListenSocket member functions
void CListenSocket::OnAccept(int nErrorCode) 
{
	CMySocket::OnAccept(nErrorCode);

	// Client Socket »ý¼º
	CClientSocket *pClientSocket = new CClientSocket();
	if(!Accept(*pClientSocket))
	{
		message_output("[Listen] Accept Fail!!!");
	}
	else
	{
		message_output("[Listen] Accept OK.!!!", pClientSocket->m_hSocket);
	}
}


void CListenSocket::OnClose(int nErrorCode) 
{
	// TODO: Add your specialized code here and/or call the base class
	Close();
	fListenSocket = false;
	message_output("Listen Socket is closed.!!!", m_hSocket);
	CMySocket::OnClose(nErrorCode);
}

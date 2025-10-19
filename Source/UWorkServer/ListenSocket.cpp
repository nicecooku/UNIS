// ListenSocket.cpp : implementation file
//

#include "stdafx.h"
#include "ListenSocket.h"
#include "ClientSocket.h"
#include "MainFrm.h"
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
}

CListenSocket::~CListenSocket()
{
}


// Do not edit the following lines, which are needed by ClassWizard.
#if 0
//BEGIN_MESSAGE_MAP(CListenSocket, CSocket)
BEGIN_MESSAGE_MAP(CListenSocket, CMySocket)
	//{{AFX_MSG_MAP(CListenSocket)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()
#endif	// 0

/////////////////////////////////////////////////////////////////////////////
// CListenSocket member functions

bool CListenSocket::SocketInitial(CWnd	*parent)
{
	m_parent = parent;
//	if(!AfxSocketInit()) return false;
	return true;
}

void CListenSocket::OnAccept(int nErrorCode) 
{
//	CSocket::OnAccept(nErrorCode);
	CMySocket::OnAccept(nErrorCode);
	
	if(((CMainFrame*)m_parent)->m_pClientSocket == NULL)
	{
		((CMainFrame*)m_parent)->m_pClientSocket = new CClientSocket(m_parent);
		Accept(*((CMainFrame*)m_parent)->m_pClientSocket);
		message_output("Accept OK!!!!!");
	}
	else
	{
		((CMainFrame*)m_parent)->m_pClientSocket->Close();
		Accept(*((CMainFrame*)m_parent)->m_pClientSocket);
		message_output("New Accept OK!!!!!");
	}	
}

void CListenSocket::OnClose(int nErrorCode) 
{
	// TODO: Add your specialized code here and/or call the base class
	Close();

	CMySocket::OnClose(nErrorCode);
}

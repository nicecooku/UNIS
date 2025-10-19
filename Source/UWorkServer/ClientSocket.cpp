// ClientSocket.cpp : implementation file
//

#include "stdafx.h"
#include "UWorkServer.h"
#include "ClientSocket.h"
#include "MainFrm.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CClientSocket

CClientSocket::CClientSocket(CWnd* pMainFrm)
{
	m_pMainFrm = pMainFrm;

	((CMainFrame*)m_pMainFrm)->ClientSetTimer();
}

CClientSocket::~CClientSocket()
{

}


// Do not edit the following lines, which are needed by ClassWizard.
#if 0
//BEGIN_MESSAGE_MAP(CClientSocket, CSocket)
BEGIN_MESSAGE_MAP(CClientSocket, CMySocket)
	//{{AFX_MSG_MAP(CClientSocket)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()
#endif	// 0

/////////////////////////////////////////////////////////////////////////////
// CClientSocket member functions

void CClientSocket::OnReceive(int nErrorCode) 
{
//	CSocket::OnReceive(nErrorCode);
	CMySocket::OnReceive(nErrorCode);
	((CMainFrame*)m_pMainFrm)->ClientRecvData();
}


void CClientSocket::OnClose(int nErrorCode) 
{
	((CMainFrame*)m_pMainFrm)->ClientClose();
	CMySocket::OnClose(nErrorCode);
}

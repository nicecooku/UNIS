#if !defined(AFX_CLIENTSOCKET_H__E45C8F36_6C36_4642_B2C4_DF257C0FDE82__INCLUDED_)
#define AFX_CLIENTSOCKET_H__E45C8F36_6C36_4642_B2C4_DF257C0FDE82__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// ClientSocket.h : header file
//
#include "PreDefine.h"
#include "../Common/MySocket.h"
/////////////////////////////////////////////////////////////////////////////
// CClientSocket command target

class CClientSocket : public CMySocket
{
// Attributes
public:
// Operations
public:
	CClientSocket();
	virtual ~CClientSocket();

	long RcvDataProcess(SOCKET hSocket, BYTE *recvData, long recvLen);

// Overrides
public:
	bool flagDoing;
	CString	strPath[256];
	BYTE		errType;
	CString		errCode;

	// Internal Member
	BYTE*	recvData;
	BYTE	recvBuf[MAX_SOCKETBUFSIZE];
	long	recvLen;
	long	recvIndex;
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CClientSocket)
	public:
	virtual void OnReceive(int nErrorCode);
	virtual void OnClose(int nErrorCode);
	//}}AFX_VIRTUAL

	// Generated message map functions
	//{{AFX_MSG(CClientSocket)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG

// Implementation
protected:
};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CLIENTSOCKET_H__E45C8F36_6C36_4642_B2C4_DF257C0FDE82__INCLUDED_)

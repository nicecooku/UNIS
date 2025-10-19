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

// Overrides
public:
	bool flagDoing;
	CRITICAL_SECTION    csParam;
	CRITICAL_SECTION    csThread;

	HANDLE	sockThread;
	HANDLE	procEvent;
	bool	stopFlag;
	long	dbType;
	char	dsnName[129];
	char	dsnId[129];
	char	dsnPwd[129];
	CString	strPath[256];

	bool	fIsolate;		// 독립 HDBC구성(0:연동형 HDBC, 1:독립형 HDBC) * mdb에서만 유효함, 타 DB 는 모두 독립형임

	CRITICAL_SECTION	*pCS;
	HDBC	hDbc;
	HSTMT	hStmt;
	PacketItem	rPacket;	// Receive Packet Item
	PacketItem	sPacket;	// Send Packet Item
	CPtrList	colList;
	CPtrList	bindList;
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

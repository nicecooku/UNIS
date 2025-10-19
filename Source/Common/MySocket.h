// MySocket.h: interface for the CMySocket class.
// MySocket v2.0
// UDP 관련함수 지원
// Written by LEE JAE WOO
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_MYSOCKET_H__3B4941E7_5B39_4419_A5C4_5D792F34E89C__INCLUDED_)
#define AFX_MYSOCKET_H__3B4941E7_5B39_4419_A5C4_5D792F34E89C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include <afxwin.h>
#include <winsock2.h>
#include <ws2tcpip.h>



#define WM_MYSOCKET_NOTIFY				(WM_USER + 101)
#define WM_MYSOCKET_DEAD				(WM_USER + 102) // 사용안함

// Recive Error Define
#define SOCKET_TIMEOUT	(SOCKET_ERROR-1)

const char *_inet_ntop(int af, const void *src, char *dst, socklen_t cnt);
int _inet_pton(int af, const char *src, void *dst);

class CMySocket : public CWnd
{
	DECLARE_DYNCREATE(CMySocket)
// Construction
public:
	CMySocket();
	
	// Client Socket 생성 시 사용
	BOOL Create(UINT nSocketPort = 0, 
				int SocketType=SOCK_STREAM,	
				int Protocol = IPPROTO_TCP,
				int AdFamily = AF_INET,
				long lEvent = FD_READ | FD_WRITE | FD_CLOSE, //FD_READ | FD_WRITE | FD_OOB | FD_ACCEPT | FD_CONNECT | FD_CLOSE,
				LPCTSTR lpszSocketAddress = NULL, 
				const addrinfo* lpSockAddr=NULL);
	
	// Server Socket 생성 시 사용
	BOOL CreateServer(UINT nSocketPort, int SocketType, int Protocol, const addrinfo* lpSockAddr=NULL);
// Attributes
public:
	SOCKET	m_hSocket;
	SOCKET	m_hSocket6;	// Server 구현시에만 사용됨.
	int		m_nSocket;
	int		m_SocketType;
	BOOL	m_bSendReady;
	
    SOCKADDR_STORAGE	m_Addr;      // Used for client's remote address
    int					m_AddrLen;   // Length of the address
	
	BOOL SetSockOpt(int nOptionName, const void* lpOptionValue,
		int nOptionLen, int nLevel = SOL_SOCKET);
	BOOL GetSockOpt(int nOptionName, void* lpOptionValue,
		int* lpOptionLen, int nLevel = SOL_SOCKET);
// Operations
public:
	virtual BOOL Accept(CMySocket& rConnectedSocket, sockaddr* lpSockAddr = NULL, int* lpSockAddrLen = NULL);
	BOOL Bind(UINT nSocketPort, LPCTSTR lpszSocketAddress = NULL);
	BOOL Bind (const sockaddr * lpSockAddr, int nSockAddrLen);

	virtual void Close();
	BOOL Connect(LPCTSTR lpszHostAddress, UINT nHostPort);
	BOOL Connect(const SOCKADDR* lpSockAddr, int nSockAddrLen);
	BOOL Listen(int nConnectionBacklog=5);

	virtual int Receive(BYTE* lpBuf, int nBufLen, int nFlags = 0);
	virtual int Send(BYTE* lpBuf, int nBufLen, int nFlags = 0);

	int ReceiveFrom(void* lpBuf, int nBufLen, CString& rSocketAddress, UINT& rSocketPort, int nFlags = 0);
	int ReceiveFrom(void* lpBuf, int nBufLen, SOCKADDR* lpSockAddr, int* lpSockAddrLen, int nFlags = 0);

	int SendTo(const void* lpBuf, int nBufLen, UINT nHostPort, LPCTSTR lpszHostAddress = NULL, int nFlags = 0);
	int SendTo(const void* lpBuf, int nBufLen, const SOCKADDR* lpSockAddr, int nSockAddrLen, int nFlags = 0);

	
	BOOL AsyncSelect(long lEvent =
		FD_READ | FD_WRITE | FD_OOB | FD_ACCEPT | FD_CONNECT | FD_CLOSE);
	BOOL AsyncSelect(SOCKET hSocket, HWND hWnd, long lEvent =
		FD_READ | FD_WRITE | FD_OOB | FD_ACCEPT | FD_CONNECT | FD_CLOSE);


// Implementation
public:
	virtual ~CMySocket();
	static void PASCAL DoCallBack(WPARAM wParam, LPARAM lParam);
	BOOL Socket(int nSocketType=SOCK_STREAM, long lEvent =
		FD_READ | FD_WRITE | FD_OOB | FD_ACCEPT | FD_CONNECT | FD_CLOSE,
		int nProtocolType = IPPROTO_TCP, int nAddressFormat = AF_UNSPEC,
		const addrinfo* lpSockAddr=NULL);
	
protected:
//	CUDBClient* m_pSubClass;

// Overridable callbacks
protected:
	virtual void OnReceive(int nErrorCode);
	virtual void OnSend(int nErrorCode);
	virtual void OnOutOfBandData(int nErrorCode);
	virtual void OnAccept(int nErrorCode);
	virtual void OnConnect(int nErrorCode);
	virtual void OnClose(int nErrorCode);

protected:
	// Generated message map functions
	//{{AFX_MSG(CServer)
		// NOTE - the ClassWizard will add and remove member functions here.
	afx_msg LRESULT OnSocketNotify(WPARAM wParam, LPARAM lParam);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

#endif // !defined(AFX_MYSOCKET_H__3B4941E7_5B39_4419_A5C4_5D792F34E89C__INCLUDED_)

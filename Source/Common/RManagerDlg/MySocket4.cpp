// MySocket.cpp: implementation of the CMySocket class.
//
//////////////////////////////////////////////////////////////////////
//#include "../../AceAccess/Util.h"
#include <afxwin.h>         // MFC core and standard components
#include "MySocket4.h"
//#include "RManagerDlg.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif


//extern CRManagerDlgApp theApp;

#pragma comment(lib, "ws2_32.lib ")

void _GFSleep(DWORD dwWait)	//jejun1104
{
	DWORD dwLastTime = 0;
	MSG msg;

	dwLastTime = GetTickCount();

	while (GetTickCount() - dwLastTime < dwWait)
	{
		if(PeekMessage(&msg,0,(UINT)NULL,(UINT)NULL,PM_REMOVE)) 
		{
			TranslateMessage(&msg);
			DispatchMessage(&msg);
		}
	}
	return;
}

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

#ifdef _WIN32
	// Network Byte Order --> String (WSAAddressToString 함수와 동일)
	const char *_inet_ntop(int af, const void *src, char *dst, socklen_t cnt)
	{
			if (af == AF_INET)
			{
					struct sockaddr_in in;
					memset(&in, 0, sizeof(in));
					in.sin_family = AF_INET;
					memcpy(&in.sin_addr, src, sizeof(struct in_addr));
					getnameinfo((struct sockaddr *)&in, sizeof(struct sockaddr_in), dst, cnt, NULL, 0, NI_NUMERICHOST);
					return dst;
			}
			else if (af == AF_INET6)
			{
					struct sockaddr_in6 in;
					memset(&in, 0, sizeof(in));
					in.sin6_family = AF_INET6;
					memcpy(&in.sin6_addr, src, sizeof(struct in_addr6));
					getnameinfo((struct sockaddr *)&in, sizeof(struct sockaddr_in6), dst, cnt, NULL, 0, NI_NUMERICHOST);
					return dst;
			}
			return NULL;
	}


	// String --> Network Byte Order (WSAStringToAddress 함수와 동일)
	int _inet_pton(int af, const char *src, void *dst)
	{
			struct addrinfo hints, *res, *ressave;

			memset(&hints, 0, sizeof(struct addrinfo));
			hints.ai_family = af;

			if (getaddrinfo(src, NULL, &hints, &res) != 0)
			{
					//dolog(LOG_ERR, "Couldn't resolve host %s\n", src);
					return -1;
			}

			ressave = res;

			while (res)
			{
					memcpy(dst, res->ai_addr, res->ai_addrlen);
					res = res->ai_next;
			}

			freeaddrinfo(ressave);
			return 0;
	}
#endif

struct addrinfo *ResolveAddress(char *addr, char *port, int af, int type, int proto)
{
    struct addrinfo hints,
    *res = NULL;
    int             rc;

    memset(&hints, 0, sizeof(hints));
    hints.ai_flags  = ((addr) ? 0 : AI_PASSIVE);
    hints.ai_family = af;
    hints.ai_socktype = type;
    hints.ai_protocol = proto;

    rc = getaddrinfo(
            addr,
            port,
            &hints,
            &res);

    if(rc != 0)
    {
        printf("Invalid address %s, getaddrinfo failed: %d\n", addr, rc);
        return NULL;
    }
    return res;
}

////////////////
/////////////////////////////////////////////////////////////
// Message table implementation
IMPLEMENT_DYNCREATE(CMySocket, CWnd)

BEGIN_MESSAGE_MAP(CMySocket, CWnd)
	//{{AFX_MSG_MAP(CServer)
		// NOTE - the ClassWizard will add and remove mapping macros here.
	ON_MESSAGE(WM_MYSOCKET_NOTIFY, OnSocketNotify)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

LRESULT CMySocket::OnSocketNotify(WPARAM wParam, LPARAM lParam) 
{
	int nErrorCode = WSAGetLastError();

	SOCKET s = (SOCKET) wParam;

	if(s != m_hSocket && s != m_hSocket6) 
		return 0;
/*

	if(WSAGETSELECTERROR(lParam))
	{
		// socket error : close socket
		OnClose(nErrorCode);
		break;
	}
	*/

	switch(WSAGETSELECTEVENT(lParam))
	{
		case FD_ACCEPT:
			OnAccept(nErrorCode);
			break;
		case FD_CONNECT:
			OnConnect(nErrorCode);
			break;
		case FD_READ:
			OnReceive(nErrorCode);
			break;
		case FD_WRITE:
			OnSend(nErrorCode);
			break;
		case FD_CLOSE:
			OnClose(nErrorCode);
			break;
	}
#ifdef _DEBUG
			struct sockaddr_in c;
			int addrlen = sizeof(c);
			getpeername(s, (struct sockaddr*)&c, &addrlen);
			char szip[100];
			sprintf(szip, "%s", inet_ntoa(c.sin_addr));
#endif
	return 0; 
}

static CMapPtrToPtr g_mapSocketHandle;
static CPtrList g_listSocketNotifications;

CMySocket::CMySocket()
{
	m_hSocket = INVALID_SOCKET;
	m_hSocket6 = INVALID_SOCKET;
	m_nSocket = 0;
	m_hWnd = NULL;
}

CMySocket::~CMySocket()
{
	Close();
	if(m_hWnd)
	{
		DestroyWindow();
		m_hWnd = NULL;
	}
}

BOOL CMySocket::Create(UINT nSocketPort, int nSocketType, int Protocol, int AdFamily, long lEvent, LPCTSTR lpszSocketAddress, const addrinfo* lpSockAddr)
{
	//m_hSocket = socket(AF_UNSPEC, nSocketType, IPPROTO_TCP); // IPV6 지원을 위해 AF_INET 대신 AF_UNSPEC 사용

	if(Socket(nSocketType, lEvent, Protocol, AdFamily) == FALSE)
	{
		int nResult = GetLastError();
		WSASetLastError(nResult);
		return FALSE;
	}
	//unsigned long dontblock = 1;
	//int nRet = ioctlsocket(m_hSocket, FIONBIO, &dontblock);
	
	struct 
	{
		int l_onoff;
		int l_linger;
	} s_linger;
	
	s_linger.l_onoff = 1;
	s_linger.l_linger = 0;
	SetSockOpt(SO_LINGER, (char *)&s_linger, sizeof(s_linger), SOL_SOCKET);

	int nSendTimeout = 10000; // 기본 10초 Send 타임아웃
	SetSockOpt(SO_SNDTIMEO, (char *)&nSendTimeout, sizeof(nSendTimeout), SOL_SOCKET);
	int nRecvTimeout = 180000; // 기본 180초(3분) Recv 타임아웃
	SetSockOpt(SO_RCVTIMEO, (char *)&nRecvTimeout, sizeof(nRecvTimeout), SOL_SOCKET);

//	int nBufSize = 20000;
//	setsockopt(m_hSocket, SOL_SOCKET, SO_RCVBUF, (char *)&nBufSize, sizeof(nBufSize));
//	setsockopt(m_hSocket, SOL_SOCKET, SO_SNDBUF, (char *)&nBufSize, sizeof(nBufSize));
	
//	CUDBClient* pSubClass = (CUDBClient*)this;
//	g_mapSocketHandle.SetAt((void*)m_hSocket, pSubClass);
	return TRUE;
}

BOOL CMySocket::CreateServer(UINT nSocketPort, int SocketType, int Protocol, const addrinfo* lpSockAddr)
{
	//if(lpSockAddr == NULL) return FALSE;

	struct addrinfo *res=NULL,
                    *ptr=NULL;
	
	SOCKET* hSocket = NULL;

	char szSocketPort[32]; sprintf(szSocketPort, "%d", nSocketPort);

	m_SocketType = SocketType;

	res = ResolveAddress(NULL, szSocketPort, AF_UNSPEC, SocketType, Protocol);
	if(res == NULL) return FALSE;
	ptr = res;

	while(ptr)
	{
		if(Socket(ptr->ai_socktype, FD_READ | FD_WRITE | FD_OOB | FD_ACCEPT | FD_CONNECT | FD_CLOSE,
			ptr->ai_protocol, ptr->ai_family, ptr) == FALSE) 
		{
			freeaddrinfo(res);
			return FALSE;
		}
		
		if(Bind(ptr->ai_addr, ptr->ai_addrlen) == FALSE) 
		{
			freeaddrinfo(res);
			return FALSE;
		}

		ptr = ptr->ai_next;
		m_nSocket ++;
	}

	// free the addrinfo structure for the 'bind' address
	freeaddrinfo(res);
	
	return TRUE;
}


BOOL CMySocket::Socket(int nSocketType, long lEvent, int nProtocolType, int AdFamily, const addrinfo* lpSockAddr)
{
	SOCKET* hSocket = NULL;

	if(AdFamily == AF_INET6)
		hSocket = &m_hSocket6;
	else
		hSocket = &m_hSocket;
	
	if(m_hWnd == NULL) CreateEx(0, AfxRegisterWndClass(0), _T("Client Socket Notification Sink"), WS_OVERLAPPED, 0, 0, 0, 0, NULL, NULL);

	if(lpSockAddr)
		*hSocket = socket(lpSockAddr->ai_family, lpSockAddr->ai_socktype, lpSockAddr->ai_protocol); // IPV6 지원을 위해 AF_INET 대신 AF_UNSPEC 사용
	else
		*hSocket = socket(AdFamily, nSocketType, nProtocolType);

	if (*hSocket != INVALID_SOCKET)
	{
		return TRUE;
	}
	return FALSE;
}

BOOL CMySocket::Bind(const sockaddr * lpSockAddr, int nSockAddrLen)
{

	SOCKET* hSocket = NULL;

	if(lpSockAddr->sa_family == AF_INET6)
		hSocket = &m_hSocket6;
	else
		hSocket = &m_hSocket;


	if (*hSocket == INVALID_SOCKET) return FALSE;
	

	int ret = bind(*hSocket, lpSockAddr, nSockAddrLen);
	if(ret == SOCKET_ERROR) return FALSE;

	return TRUE;

}

BOOL CMySocket::Bind(UINT nSocketPort, LPCTSTR lpszSocketAddress)
{
	return TRUE;
}

BOOL CMySocket::Listen(int nConnectionBacklog)
{
	int ret;
	if(m_hSocket != INVALID_SOCKET)
	{
		if(m_SocketType == SOCK_STREAM)
		{
			ret = listen(m_hSocket, nConnectionBacklog);
			if(ret == SOCKET_ERROR) return FALSE;
		}

		ret = AsyncSelect(m_hSocket, m_hWnd, FD_ACCEPT | FD_READ | FD_CLOSE);

	}

	if(m_hSocket6 != INVALID_SOCKET)
	{
		if(m_SocketType == SOCK_STREAM)
		{
			ret = listen(m_hSocket6, 200);
			if(ret == SOCKET_ERROR) return FALSE;
		}
		ret = AsyncSelect(m_hSocket6, m_hWnd, FD_ACCEPT | FD_READ | FD_CLOSE);
	}

	return ret;
}

BOOL CMySocket::Connect(LPCTSTR lpszHostAddress, UINT nHostPort)
{
	if(m_hSocket == INVALID_SOCKET) return FALSE;

	/*
	struct sockaddr_in rem_addr;

	rem_addr.sin_family = PF_INET;
	rem_addr.sin_addr.s_addr = inet_addr(lpszHostAddress);
	if(rem_addr.sin_addr.s_addr == INADDR_NONE)
	{
		return FALSE;
	}
	rem_addr.sin_port = htons(nHostPort);

	int nRet = connect(m_hSocket, (struct sockaddr FAR *)&rem_addr, sizeof(rem_addr));
	*/

	// IPV6 codes
	struct	addrinfo hints, *res = NULL;

	memset(&hints, 0, sizeof(hints));
	hints.ai_family = AF_UNSPEC;
	hints.ai_socktype = SOCK_STREAM;
	hints.ai_protocol = IPPROTO_TCP;

	char	szHostPort[32]={0,};
	sprintf(szHostPort, "%d", nHostPort);

	int rc = getaddrinfo(lpszHostAddress, szHostPort, &hints, &res);

	if(rc == WSANO_DATA) return FALSE; // 이름 해석 실패
	
	int nRet = connect(m_hSocket, res->ai_addr, res->ai_addrlen);

	freeaddrinfo(res);

	if(nRet == SOCKET_ERROR && WSAGetLastError() != WSAEWOULDBLOCK)
	{
		closesocket(m_hSocket);
		m_hSocket = INVALID_SOCKET;
		return FALSE;
	}
	return TRUE;
}

void CMySocket::Close()
{
	if(m_hSocket != INVALID_SOCKET)
	{
		g_mapSocketHandle.RemoveKey((void*)m_hSocket);
		shutdown(m_hSocket, 2);
		closesocket(m_hSocket);
		m_hSocket = INVALID_SOCKET;
	}

	if(m_hSocket6 != INVALID_SOCKET)
	{
		g_mapSocketHandle.RemoveKey((void*)m_hSocket6);
		shutdown(m_hSocket6, 2);
		closesocket(m_hSocket6);
		m_hSocket6 = INVALID_SOCKET;
	}
}

BOOL CMySocket::AsyncSelect(long lEvent)
{
//	if(m_hSocket == INVALID_SOCKET) return FALSE;
	return WSAAsyncSelect(m_hSocket, m_hWnd, WM_MYSOCKET_NOTIFY, lEvent) != SOCKET_ERROR;
}

BOOL CMySocket::AsyncSelect(SOCKET hSocket, HWND hWnd, long lEvent)
{
//	if(hSocket == INVALID_SOCKET) return FALSE;
	return WSAAsyncSelect(hSocket, hWnd, WM_MYSOCKET_NOTIFY, lEvent) != SOCKET_ERROR;
}

BOOL CMySocket::SetSockOpt(int nOptionName, const void* lpOptionValue,	int nOptionLen, int nLevel)
{
	if(m_hSocket == INVALID_SOCKET) return FALSE;
	int ret = setsockopt(m_hSocket, nLevel, nOptionName, (char *)lpOptionValue, nOptionLen);
	if(ret == SOCKET_ERROR) return FALSE;

	return TRUE;
}

BOOL CMySocket::GetSockOpt(int nOptionName, void* lpOptionValue, int* lpOptionLen, int nLevel)
{
	if(m_hSocket == INVALID_SOCKET) return FALSE;
	int ret = getsockopt(m_hSocket, nLevel, nOptionName, (char *) lpOptionValue, lpOptionLen);
	if(ret == SOCKET_ERROR) return FALSE;

	return TRUE;
}

BOOL CMySocket::Accept(CMySocket& rConnectedSocket, sockaddr* lpSockAddr, int* lpSockAddrLen)
{
	if(rConnectedSocket.m_hSocket != INVALID_SOCKET) return FALSE;

	m_AddrLen = sizeof(m_Addr);
	rConnectedSocket.m_hSocket = accept(m_hSocket, (SOCKADDR *)&m_Addr, &m_AddrLen);
	if(rConnectedSocket.m_hSocket == INVALID_SOCKET)
	{
		rConnectedSocket.m_hSocket = accept(m_hSocket6, (SOCKADDR *)&m_Addr, &m_AddrLen);
	}

	if(rConnectedSocket.m_hSocket != INVALID_SOCKET)
	{
		if(rConnectedSocket.m_hWnd == NULL) rConnectedSocket.CreateEx(0, AfxRegisterWndClass(0), _T("Client Socket Notification Sink"), WS_OVERLAPPED, 0, 0, 0, 0, NULL, NULL);
		int ret = AsyncSelect(rConnectedSocket.m_hSocket, rConnectedSocket.m_hWnd, FD_READ | FD_WRITE | FD_CLOSE);
		if(ret == TRUE) return TRUE;
	}

	return FALSE;
}
/*
int CMySocket::Send(BYTE *lpBuf, int nBufLen, int nFlags)
{
	if(m_hSocket == INVALID_SOCKET)	return SOCKET_ERROR;

	int ret = send(m_hSocket, (char*)lpBuf, nBufLen, nFlags);

	if(ret == SOCKET_ERROR && WSAGetLastError() == WSAEWOULDBLOCK)
	{
		// 전송한 데이터를 단말기가 전부 받지 못했다. 다음 전송을 위해 잠시 기다리자.
		m_bSendReady = FALSE;
		for(int i = 0; i < 5; i++)
		{
			_GFSleep(50);
			if(m_bSendReady == TRUE)
			{
				ret = send(m_hSocket, (char*)lpBuf, nBufLen, nFlags);
				break;
			}
		}
		ret = nBufLen;
	}

	return ret;
}
*/


int CMySocket::Send(BYTE *lpBuf, int nBufLen, int nFlags)
{
	if(m_hSocket == INVALID_SOCKET)	return SOCKET_ERROR;
	char szMsg[1024];
	int ret = 0;
	int nLen = 0;
	int nBytesSent = 0;
	int nRetry = 0;

	do{
		nLen = send(m_hSocket, (char*)&lpBuf[nBytesSent], nBufLen, nFlags);

		if(nLen == SOCKET_ERROR)
		{
			if(WSAGetLastError() == WSAEWOULDBLOCK)
			{
				// 전송한 데이터를 단말기가 전부 받지 못했다. 다음 전송을 위해 잠시 기다리자.
				//sprintf(szMsg, "Send - WSAEWOULDBLOCK : hSocket(%d), m_hWnd(%d), SendBytes(%d)", m_nSocket, m_hWnd, nBytesSent); message_output(szMsg);
				m_bSendReady = FALSE; // Not Nuse
				
				// 100ms 대기후 빠져나간다. 못보낸 데이터는 다음에 보낸다.
				Sleep(100);
				//break; 
			}
			else
			{
				// 정말 에러 상황
				nBytesSent = nLen; // SOCKET_ERROR을 리턴.
				//sprintf(szMsg, "Send - SOCKET_ERROR : hSocket(%d), m_hWnd(%d), SendBytes(%d)", m_nSocket, m_hWnd, nBytesSent); message_output(szMsg);
				break;
			}
		}
		else
		{
			nBufLen -= nLen;
			nBytesSent += nLen;
		}

		if(nRetry++ > 20) break;

	} while((nBytesSent != SOCKET_ERROR) && nBufLen > 0);

	return nBytesSent;
}

int CMySocket::Receive(BYTE *lpBuf, int nBufLen, int nFlags)
{
	if(m_hSocket == INVALID_SOCKET)	return SOCKET_ERROR;
	return recv(m_hSocket, (char*)lpBuf, nBufLen, nFlags);
}

int CMySocket::ReceiveFrom(void* lpBuf, int nBufLen, CString& rSocketAddress, UINT& rSocketPort, int nFlags)
{
	if(m_hSocket == INVALID_SOCKET)	return SOCKET_ERROR;
	//struct sockaddr_in	remoteAddr;
	struct sockaddr	addr; memset(&addr, 0, sizeof(addr));
	int addrlen = sizeof(addr);
	int ret = recvfrom(m_hSocket, (char*)lpBuf, nBufLen, nFlags, (struct sockaddr*)&addr, &addrlen);

	if(ret > 0) 
	{
		sockaddr_in  addr4;
		sockaddr_in6 addr6;
		char szIP[40]; memset(szIP, 0, sizeof(szIP));

		if(addr.sa_family == AF_INET)
		{
			memcpy(&addr4, &addr, addrlen);
			_inet_ntop(addr.sa_family, (void*)&addr4.sin_addr, szIP, sizeof(szIP));
			rSocketPort = ntohs(addr4.sin_port);
		}
		else if(addr.sa_family == AF_INET6)
		{
			memcpy(&addr6, &addr, addrlen);
			_inet_ntop(addr.sa_family, (void*)&addr6.sin6_addr, szIP, sizeof(szIP));
			rSocketPort = ntohs(addr6.sin6_port);
		}
		
		rSocketAddress = szIP;
		
	}
	return ret;
}

int CMySocket::ReceiveFrom(void* lpBuf, int nBufLen, SOCKADDR* lpSockAddr, int* lpSockAddrLen, int nFlags)
{
	if(m_hSocket == INVALID_SOCKET)	return SOCKET_ERROR;
	struct sockaddr	addr; memset(&addr, 0, sizeof(addr));
	int addrlen = sizeof(addr);
	int ret = recvfrom(m_hSocket, (char*)lpBuf, nBufLen, nFlags, (struct sockaddr*)&addr, &addrlen);

	if(ret > 0)
	{
		memcpy(lpSockAddr, &addr, addrlen);
		*lpSockAddrLen = addrlen;
	}
	else
	{
		/*
		LPTSTR lpszTemp = NULL;
		::FormatMessage(FORMAT_MESSAGE_ALLOCATE_BUFFER | FORMAT_MESSAGE_FROM_SYSTEM |FORMAT_MESSAGE_ARGUMENT_ARRAY,
						   NULL,
						   WSAGetLastError(),
						   LANG_NEUTRAL,
						   (LPTSTR)&lpszTemp,
						   0,
						   NULL);		
		*/
	}

	return ret;
}

int CMySocket::SendTo(const void* lpBuf, int nBufLen, UINT nHostPort, LPCTSTR lpszHostAddress, int nFlags)
{
	struct sockaddr_in	remoteAddr;
	int AddrLen = sizeof(remoteAddr);

	remoteAddr.sin_family = AF_INET;
	remoteAddr.sin_port = htons(nHostPort);
	remoteAddr.sin_addr.s_addr = inet_addr(lpszHostAddress);

	return sendto(m_hSocket, (char*)lpBuf, nBufLen, nFlags, (struct sockaddr*)&remoteAddr, sizeof(remoteAddr));
}

int CMySocket::SendTo(const void* lpBuf, int nBufLen, const SOCKADDR* lpSockAddr, int nSockAddrLen, int nFlags)
{
	return sendto(m_hSocket, (char*)lpBuf, nBufLen, nFlags, (struct sockaddr*)lpSockAddr, nSockAddrLen);
}

void CMySocket::OnReceive(int /*nErrorCode*/)
{
}

void CMySocket::OnSend(int /*nErrorCode*/)
{
	// Send 가능한 상태 이다.
	m_bSendReady = TRUE;
}

void CMySocket::OnOutOfBandData(int /*nErrorCode*/)
{
}

void CMySocket::OnAccept(int /*nErrorCode*/)
{
}

void CMySocket::OnConnect(int /*nErrorCode*/)
{
}

void CMySocket::OnClose(int /*nErrorCode*/)
{
}

#if !defined(AFX_UCSOCKETCLIENT_H__8A0550E8_88BC_4A1A_BEEE_824EA8D64362__INCLUDED_)
#define AFX_SOCKETCLIENT_H__8A0550E8_88BC_4A1A_BEEE_824EA8D64362__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
// SocketClient.h : header file
//

#include "../MySocket.h"

#pragma warning(disable:4786)

#include <list>
//using namespace std;

#include "UCSocketClientType.h"
//#include "CommonDefine.h"

/////////////////////////////////////////////////////////////////////////////
// CUCSocketClient command target
class CUCSocketClient : public CMySocket
{
// Attributes
public:

// Operations
public:
	CUCSocketClient();
	virtual ~CUCSocketClient();
	bool SendPacket(PACKET_HEADER ph, void *pExtraData=NULL);

// Overrides
public:
	DWORD pdwRoundKey[48];

	UINT			m_ClientID;		// 응용프로그램의 클라이언트 아이디
	std::list<HWND>	m_listWND;		// 서버 메시지 전송을 위한 윈도 핸들 리스트
	long			m_nRecvLen;
	long			m_nRecvIndex;
	BOOL			m_BadPacket;
	BYTE			m_RecvData[SOCKET_BUFFSIZE];

	bool			fConnSvr; // 서버 연결상태 (F:단절, T:연결)
	int ConnectServer(LPCTSTR lpszHostAddress, UINT nHostPort);
	void RegisterWnd(HWND hWnd);	//서버 메시지 수신을 위한 윈도 핸들을 등록한다.
	void UnRegisterWnd(HWND hWnd);	//서버 메시지 수신을 종료 한다.

	// C# MainFrame을 위한 함수
#ifdef _UNIS_4	
	virtual int Send(BYTE* lpBuf, int nBufLen, int nFlags = 0);
	void SocketReceive(BYTE* pRecvBuf, int nRecvLen);
#endif
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CUCSocketClient)
	public:
	virtual void OnAccept(int nErrorCode);
	virtual void OnConnect(int nErrorCode);
	virtual void OnReceive(int nErrorCode);
	virtual void OnClose(int nErrorCode);

	//}}AFX_VIRTUAL

	// Generated message map functions
	//{{AFX_MSG(CUCSocketClient)
		// NOTE - the ClassWizard will add and remove member functions here.
	//}}AFX_MSG

// Implementation
protected:
	BOOL ProcessPendingRead(BYTE *rcvBuf);
	void DecrypAndSend(BYTE *pData, int nLen);

};

/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_UCSOCKETCLIENT_H__8A0550E8_88BC_4A1A_BEEE_824EA8D64362__INCLUDED_)

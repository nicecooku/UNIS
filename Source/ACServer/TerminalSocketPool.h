// TerminalSocketPool.h: interface for the CTerminalSocketPool class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_TERMINALSOCKETPOOL_H__BB4129B9_C777_45FE_96F2_EF03C1868A15__INCLUDED_)
#define AFX_TERMINALSOCKETPOOL_H__BB4129B9_C777_45FE_96F2_EF03C1868A15__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Predefine.h"
#include "SocketThread.h"
#include "PacketData.h"

#include <list>
#include <atlcoll.h>
using namespace std;

class CTerminalSocket;
class CMainFrame;
class CSocketThread;

class CTerminalSocketPool  
{

public:
	CTerminalSocketPool(CMainFrame& rMain);
	virtual ~CTerminalSocketPool();

	//list<CTerminalSocket*>		m_lstObject;
	CAtlList<CTerminalSocket*>		m_lstObject;
	CTerminalSocket* Add(SOCKET hSocket);
	CTerminalSocket* Find(SOCKET hSocket, bool fLock = true);
	CTerminalSocket* FindWithID(long TerminalID);
	CTerminalSocket* FindEmptyObject(bool fLock = true);
	void DeleteSocket(SOCKET hSocket); // 서버에서 단말기의 접속을 끊는경우 사용. WSEngine의 소켓도 초기화 한다.
	void DeleteSocket(CTerminalSocket* pObject); // 서버에서 단말기의 접속을 끊는경우 사용. WSEngine의 소켓도 초기화 한다.
	void DeleteObject(CTerminalSocket* pObject); // 서버의 접속만 초기화 한다.
	void Clear(void);
	void CheckTimeOut(void);
	BYTE* MakeTerminalList_1(long * nClient); // For 0xC3
	BYTE* MakeTerminalList_2(long * nClient); // For 0xC6

	long SendDataToTerminal(CTerminalSocket *pTSocket, BYTE *pSendData, long nSendLen);
	long SendPacketToTerminal(CTerminalSocket *pTSocket, PACKET_HEADER ph, BYTE *pExtraData = NULL, bool fLock = false); // pack #1. fLock 기본값 false로 변경됨
	long SendPacketToTerminalWithID(long tid, PACKET_HEADER ph, BYTE *pExtraData = NULL);
	
	long BypassToTerminal(long TerminalID, BYTE * pSendBuf, long nSendLen);
	long CompletePacketToAllTerminal(PACKET_HEADER ph, BYTE* pExtraData);

	BOOL IsExistConnection(long TerminalID, BYTE* TerminalIP, CTerminalSocket* pTerminal);
#ifdef _PEOPLE_COUNT
	BOOL ProcessPeopleCount(void);
#endif
	bool SendAttendCount(LPCSTR sPlaceCode, long nTotalStudent, long nAttendStudent);

	bool ProcessCommandDown(void);
	bool TerminalCommandDown(CTerminalSocket* pTSocket);
	bool IsLessCustomCommand(long nMin);
	

	//MobileKey
	void SendToAllTerminalServerKey();
	CTerminalSocket * FindBiggerID(long nTid);

#ifdef _MULTI_THREAD
	CSocketThread*	m_pSocketThread;
	//BYTE		m_RecvBuf[MAX_SOCKETBUFSIZE];	// Receive 버퍼
	//long		m_nRecvBufLen;
	CPacketData m_PacketData;
	HANDLE			m_hThreadEvent;
#endif

private:
	CMainFrame&				m_rMain;
protected:
//	CRITICAL_SECTION		m_csTSP;	

};

#endif // !defined(AFX_TERMINALSOCKETPOOL_H__BB4129B9_C777_45FE_96F2_EF03C1868A15__INCLUDED_)

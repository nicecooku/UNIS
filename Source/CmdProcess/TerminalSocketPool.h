// TerminalSocketPool.h: interface for the CTerminalSocketPool class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_TERMINALSOCKETPOOL_H__BB4129B9_C777_45FE_96F2_EF03C1868A15__INCLUDED_)
#define AFX_TERMINALSOCKETPOOL_H__BB4129B9_C777_45FE_96F2_EF03C1868A15__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Predefine.h"
#include <list>
#include <atlcoll.h>
using namespace std;



class CTerminalSocket;
class CMainFrame;

class CTerminalSocketPool  
{

public:
	CTerminalSocketPool(CMainFrame& rMain);
	virtual ~CTerminalSocketPool();

//	list<CTerminalSocket*>		m_lstObject;
	CAtlMap<long, CTerminalSocket*>	m_mapObject;
#if 1	//hwang:20151209
	void Add(long TerminalID, CTerminalSocket* pObject);
	void RemoveObject(long TerminalID);
	CTerminalSocket* FindWithID(long TerminalID);
	void DeleteObject(CTerminalSocket* pObject); // 서버의 접속만 초기화 한다.
#endif

	CTerminalSocket* Add(SOCKET hSocket);
	CTerminalSocket* Find(SOCKET hSocket, bool fLock = true);
	CTerminalSocket* FindEmptyObject(bool fLock = true);
	void DeleteSocket(SOCKET hSocket); // 서버에서 단말기의 접속을 끊는경우 사용. WSEngine의 소켓도 초기화 한다.
	void DeleteSocket(CTerminalSocket* pObject); // 서버에서 단말기의 접속을 끊는경우 사용. WSEngine의 소켓도 초기화 한다.
	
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
	int TerminalCount();

#ifdef _PEOPLE_COUNT
	BOOL ProcessPeopleCount(void);
#endif
	bool SendAttendCount(LPCSTR sPlaceCode, long nTotalStudent, long nAttendStudent);

	bool ProcessCommandDown(void);
	bool TerminalCommandDown(CTerminalSocket* pTSocket);
	bool IsLessCustomCommand(long nMin);
	

	//MobileKey
	void SendToAllTerminalServerKey();
private:
	CMainFrame&				m_rMain;
protected:
//	CRITICAL_SECTION		m_csTSP;	

};

#endif // !defined(AFX_TERMINALSOCKETPOOL_H__BB4129B9_C777_45FE_96F2_EF03C1868A15__INCLUDED_)

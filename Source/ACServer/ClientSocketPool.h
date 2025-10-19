// ClientSocketPool.h: interface for the CClientSocketPool class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_CLIENTSOCKETPOOL_H__BB4129B9_C777_45FE_96F2_EF03C1868A15__INCLUDED_)
#define AFX_CLIENTSOCKETPOOL_H__BB4129B9_C777_45FE_96F2_EF03C1868A15__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Predefine.h"
#include "MemoryPool.h"
#include "PacketData.h"
#include "SocketThreadForClient.h"

#include <list>
#include <atlcoll.h>
using namespace std;

class CClientSocket;
class CMainFrame;
class CSocketThreadForClient;

class CClientSocketPool  
{

public:
	CClientSocketPool(CMainFrame& rMain);
	virtual ~CClientSocketPool();

	//list<CClientSocket*>		m_lstObject;
	CAtlList<CClientSocket*>	m_lstObject;
	CClientSocket* Add(SOCKET hSocket);
	CClientSocket* Find(SOCKET hSocket, bool fLock = true);
	CClientSocket* FindEmptyObject(bool fLock = true);
	void Delete(SOCKET hSocket, bool fLock = true);
	void Delete(CClientSocket* pObject);
	void Clear(bool fLock = true);
	void CheckTimeOut(void);
	
	BYTE* MakeClientList(long * nClient);  // 0xC4 command Data 积己
	BYTE* MakeClientList2(long * nClient); // 0xC7 Command Data 积己(Full Version)

	long SendDataToClient(CClientSocket *pCSocket, BYTE* pSendBuf, long nSendLen);
	long SendPacketToClient(CClientSocket *pCSocket, PACKET_HEADER ph, BYTE *pExtraData = NULL, bool fLock = true);
	long SendPacketToClientWithID(long cid, PACKET_HEADER ph, BYTE *pExtraData);

	long BypassToClient(long ClientID, BYTE * pSendBuf, long nSendLen);
	void SendToAllClient(BYTE *pSendBuf, long nSendLen, long Operation);
	void BroadcastClientLogON(long cid, LPCSTR version, long logonid, long ip); //by cider
	void BroadcastClientLogOFF(long cid);
	
	CClientSocket* CClientSocketPool::FindClientType(int nType);

#ifdef _MULTI_THREAD
	CSocketThreadForClient*	m_pSocketThread;
	//BYTE		m_RecvBuf[MAX_SOCKETBUFSIZE];	// Receive 滚欺
	//long		m_nRecvBufLen;
	HANDLE		m_hThreadEvent;
	CPacketData m_PacketData;
#endif

private:
	CMainFrame&				m_rMain;
protected:
//	CRITICAL_SECTION		m_csCSP;	

};

#endif // !defined(AFX_CLIENTSOCKETPOOL_H__BB4129B9_C777_45FE_96F2_EF03C1868A15__INCLUDED_)

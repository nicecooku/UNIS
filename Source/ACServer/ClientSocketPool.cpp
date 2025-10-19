// ClientSocketPool.cpp: implementation of the CClientSocketPool class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "acserver.h"
#include "../../Inc/WSEAPI.h"
#include "MainFrame.h"
#include "ClientSocket.h"
#include "ClientSocketPool.h"
#include "Util.h"
#include "../Common/UCSocketClient/UCSocketClientType.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CClientSocketPool::CClientSocketPool(CMainFrame& rMain): m_rMain(rMain)
{
	InitializeGCS(GCS_CSOCKPOOL, "csClientSocketPool");

#ifdef _MULTI_THREAD
	m_hThreadEvent = CreateEvent(NULL, FALSE, FALSE, NULL);
	m_pSocketThread = new CSocketThreadForClient(*this);
#endif
}

CClientSocketPool::~CClientSocketPool()
{
#ifdef _MULTI_THREAD
	if(m_pSocketThread) delete m_pSocketThread;
	if(m_hThreadEvent) CloseHandle(m_hThreadEvent);
#endif

	Clear();
	DeleteGCS(GCS_CSOCKPOOL);
}

CClientSocket* CClientSocketPool::Add(SOCKET hSocket)
{
	EnterGCS(GCS_CSOCKPOOL, "Add");
	CClientSocket* pObject = Find(hSocket);
	if(pObject)
	{
		// 같은 소켓의 Object가 이미 존재한다.
		Delete(pObject);
	}
	else
	{
		pObject = FindEmptyObject(false);
		if(pObject == NULL)
		{
			pObject = new CClientSocket(&m_rMain);
			//m_lstObject.push_back(pObject);
			m_lstObject.AddTail(pObject);
		}
	}
	LeaveGCS(GCS_CSOCKPOOL);

	if(pObject) 
	{
		pObject->m_hSocket = hSocket;
		pObject->m_ConnectionStatus = STATUS_CONNECTED;
	}

	return pObject;
}

CClientSocket* CClientSocketPool::Find(SOCKET hSocket, bool fLock)
{
	CClientSocket* pRetObject = NULL;

	if(fLock) EnterGCS(GCS_CSOCKPOOL, "Find");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{

		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_hSocket == hSocket)
			{
				pRetObject = pObject;
				break;
			}
		}
	}
	if(fLock) LeaveGCS(GCS_CSOCKPOOL);

	return pRetObject;
}


CClientSocket* CClientSocketPool::FindEmptyObject(bool fLock)
{
	CClientSocket* pRetObject = NULL;

	if(fLock) EnterGCS(GCS_CSOCKPOOL, "FindEmptyObject");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_hSocket == INVALID_SOCKET)
			{
				Delete(pObject);
				pRetObject = pObject;
				break;
			}
		}
	}
	if(fLock) LeaveGCS(GCS_CSOCKPOOL);

	return pRetObject;
}

void CClientSocketPool::Delete(SOCKET hSocket, bool fLock)
{
	if(fLock) EnterGCS(GCS_CSOCKPOOL, "Delete");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_hSocket == hSocket)
			{
				Delete(pObject);
				break; // by cider
			}
		}

	}
	if(fLock) LeaveGCS(GCS_CSOCKPOOL);
}

void CClientSocketPool::Delete(CClientSocket* pObject)
{
	//m_rMain.m_ClientIDs[pObject->m_ClientID] = 0;   // by cider
	if(pObject) pObject->InitializeData();
}

void CClientSocketPool::Clear(bool fLock)
{
	if(fLock) EnterGCS(GCS_CSOCKPOOL, "Clear");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			Delete(pObject);
			delete pObject;
		}
	}
	//m_lstObject.clear();
	m_lstObject.RemoveAll();
	if(fLock) LeaveGCS(GCS_CSOCKPOOL);
}

void CClientSocketPool::CheckTimeOut(void)
{
	// 쓰레드에서 호출 금지
	EnterGCS(GCS_CSOCKPOOL, "CheckTimeOut");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			//WSEAPI_CloseSocket(pObject->m_hSocket); // WSEngine.dll로 소켓 Close 하도록 함.
			//Delete(pObject);
		}
	}
	LeaveGCS(GCS_CSOCKPOOL);
}

BYTE* CClientSocketPool::MakeClientList(long * nClient)
{
	// 쓰레드에서 호출 금지
	long nCount = 0;
	BYTE* pClientList = NULL;

	EnterGCS(GCS_CSOCKPOOL, "MakeClientList");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_hSocket != INVALID_SOCKET)
			{
				if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
				nCount ++;
				pClientList = (BYTE*)realloc(pClientList, (nCount*14));
				memcpy(&pClientList[(nCount-1)*14], &pObject->m_ClientID, LEN_TID);
				memcpy(&pClientList[((nCount-1)*14)+4], &pObject->m_AdminID, LEN_TID);
				memcpy(&pClientList[((nCount-1)*14)+8], pObject->m_Version, 2);
				memcpy(&pClientList[((nCount-1)*14)+10], pObject->m_ClientIP, 4);
			}
		}
	}
	LeaveGCS(GCS_CSOCKPOOL);

	*nClient = nCount;
	
	return pClientList;
}

BYTE* CClientSocketPool::MakeClientList2(long * nClient)
{
	// 쓰레드에서 호출 금지
	long nCount = 0;
	BYTE* pClientList = NULL;

	EnterGCS(GCS_CSOCKPOOL, "MakeClientList2");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_hSocket != INVALID_SOCKET)
			{
				if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
				nCount ++;
				pClientList = (BYTE*)realloc(pClientList, (nCount*76));
				memcpy(&pClientList[(nCount-1)*76], &pObject->m_ClientID, LEN_TID);
				memcpy(&pClientList[((nCount-1)*76)+4], &pObject->m_AdminID, LEN_TID);
				memcpy(&pClientList[((nCount-1)*76)+8], pObject->m_ClientIP, 4);
				strncpy((char*)&pClientList[((nCount-1)*76)+12], pObject->m_szVersion, SIZE_APP_VERSION);
			}
		}
	}
	LeaveGCS(GCS_CSOCKPOOL);

	*nClient = nCount;
	
	return pClientList;
}

long CClientSocketPool::SendDataToClient(CClientSocket *pCSocket, BYTE* pSendBuf, long nSendLen)
{
	if(nSendLen == 0) return 0;
	long ret = 0;

	if(pCSocket)
	{
		if(pCSocket->m_ConnectionStatus == STATUS_LOGON && pCSocket->m_hSocket != NULL)
		{
			EnterCriticalSection(&theApp.cSocket.cs);
			theApp.cSocket.tmEnter = GetTickCount();
			theApp.cSocket.hSocket = pCSocket->m_hSocket;

#ifdef _DEBUG
			PACKET_HEADER ph; memcpy(&ph, pSendBuf, LEN_HEADER);
			char szLog[1024];
			if(ph.Start == '#' || ph.Start == '!')
			{
				sprintf(szLog, "s-->c start=%c, tid=%d, cid=%d, cmd=%02x, extlen=%d, param2=%d", ph.Start, ph.TerminalID, ph.ClientID, ph.Command, ph.ExtraDataLen, ph.Param2);
				message_output(szLog);
			}
#endif
			if((ret = WSEAPI_SendData(pCSocket->m_hSocket, pSendBuf, nSendLen, 0)) == WSEAPIERR_ERROR)
			{
//				message_output(pCSocket->m_ClientID, "CClientSocketPool.SendDataToClient() Error!!!");
			}

			theApp.cSocket.tmEnter = 0;
			theApp.cSocket.hSocket = INVALID_SOCKET;
			LeaveCriticalSection(&theApp.cSocket.cs);
		}
	}
	return ret;
}

long CClientSocketPool::SendPacketToClient(CClientSocket *pCSocket, PACKET_HEADER ph, BYTE *pExtraData, bool fLock)
{
	BYTE cryptoData[MAX_SOCKET_BUFFSIZE] = {0,};
	
	if(fLock)EnterGCS(GCS_CSOCKPOOL, "SendPacketToClient");
	if(pCSocket)
	{
		if(pCSocket->m_ConnectionStatus == STATUS_LOGON && pCSocket->m_hSocket != NULL)
		{
			bool bCrypto = false;
#ifdef _CRYPTO
			if(pCSocket->m_Version[2] == 3 && pCSocket->m_Version[3] > 5) bCrypto = true;
#endif
			if(bCrypto)
			{
				// 암호화 가능
				if(ph.Start == START_MARK)
				{
					ph.Start = '#'; // 암포화 패킷으로 변환
					if(ph.ExtraDataLen > 0)
					{
						memcpy(&cryptoData[0], &ph.ExtraDataLen, 2);
						memcpy(&cryptoData[4], pExtraData, ph.ExtraDataLen);
						int targetLen = 4 + ph.ExtraDataLen;
						int cryptoCount = targetLen / 16;
						if((targetLen % 16) > 0) cryptoCount++;

						for(int i=0; i < cryptoCount; i++)
						{
							SeedEncrypt(&cryptoData[i*16], theApp.pdwRoundKey);
						}
						ph.ExtraDataLen = cryptoCount * 16;
						ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);

						SendDataToClient(pCSocket, (BYTE*)&ph, LEN_HEADER);
						if(ph.ExtraDataLen > 0 && pExtraData != NULL) SendDataToClient(pCSocket, cryptoData, ph.ExtraDataLen);
						if(fLock)LeaveGCS(GCS_CSOCKPOOL);
						return 0;

					}
				}
			}
			SendDataToClient(pCSocket, (BYTE*)&ph, LEN_HEADER);
			if(ph.ExtraDataLen > 0 && pExtraData != NULL) SendDataToClient(pCSocket, pExtraData, ph.ExtraDataLen);
		}
	}

	if(fLock)LeaveGCS(GCS_CSOCKPOOL);
	return 0;
}

long CClientSocketPool::SendPacketToClientWithID(long cid, PACKET_HEADER ph, BYTE *pExtraData)
{
	BYTE cryptoData[MAX_SOCKET_BUFFSIZE] = {0,};
	
	EnterGCS(GCS_CSOCKPOOL, "SendPacketToClientWithID");

	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
			if(pObject->m_ClientID == cid)
			{
				bool bCrypto = false;
#ifdef _CRYPTO
				if(pObject->m_Version[2] == 3 && pObject->m_Version[3] > 5) bCrypto = true;
#endif
				if(bCrypto)
				{
					// 암호화 가능
					if(ph.Start == START_MARK)
					{
						ph.Start = '#'; // 암포화 패킷으로 변환
						if(ph.ExtraDataLen > 0)
						{
							memcpy(&cryptoData[0], &ph.ExtraDataLen, 2);
							memcpy(&cryptoData[4], pExtraData, ph.ExtraDataLen);
							int targetLen = 4 + ph.ExtraDataLen;
							int cryptoCount = targetLen / 16;
							if((targetLen % 16) > 0) cryptoCount++;

							for(int i=0; i < cryptoCount; i++)
							{
								SeedEncrypt(&cryptoData[i*16], theApp.pdwRoundKey);
							}
							ph.ExtraDataLen = cryptoCount * 16;
							ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);

							SendDataToClient(pObject, (BYTE*)&ph, LEN_HEADER);
							if(ph.ExtraDataLen > 0 && pExtraData != NULL) SendDataToClient(pObject, cryptoData, ph.ExtraDataLen);

							continue;
						}
					}
				}
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				SendDataToClient(pObject, (BYTE*)&ph, LEN_HEADER);
				if(ph.ExtraDataLen > 0 && pExtraData != NULL) SendDataToClient(pObject, pExtraData, ph.ExtraDataLen);

				break; //by cider
			}
		}
	}
	
	LeaveGCS(GCS_CSOCKPOOL);
	return 0;
}

long CClientSocketPool::BypassToClient(long ClientID, BYTE * pSendBuf, long nSendLen)
{
	EnterGCS(GCS_CSOCKPOOL, "BypassToClient");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_ClientID == ClientID)
			{
				if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
				SendDataToClient(pObject, pSendBuf, nSendLen);
				break; //by cider
			}
		}
	}
	LeaveGCS(GCS_CSOCKPOOL);

	return 0;
}

void CClientSocketPool::SendToAllClient(BYTE *pSendBuf, long nSendLen, long Operation)
{
	if(nSendLen == 0) return;

	long nCount  = 0;
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
	memcpy(&ph, pSendBuf, LEN_HEADER);

	EnterGCS(GCS_CSOCKPOOL, "SendToAllClient");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_hSocket != INVALID_SOCKET)
			{
				if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
				if(Operation == 1 && pObject->m_ClientID == ph.ClientID)
				{
					continue;
				}
				else
				{
					if(SendDataToClient(pObject, pSendBuf, nSendLen) == WSEAPIERR_ERROR)
					{
						Delete(pObject);
					}
				}
			}
		}
	}
	LeaveGCS(GCS_CSOCKPOOL);
}

void CClientSocketPool::BroadcastClientLogON(long cid, LPCSTR version, long logonid, long ip)
{
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
	ph.Start = START_MARK;
	ph.Command = 0xC5;
	ph.ClientID = cid;
	ph.Param1 = logonid;	// by cider
	ph.Param2 = ip;
	ph.Param3[0] = 1; // LOG ON
	ph.ExtraDataLen = strlen(version);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)version, ph.ExtraDataLen);

	EnterGCS(GCS_CSOCKPOOL, "BroadcastClientLogON");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_hSocket != INVALID_SOCKET)
			{
				if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
				if(pObject->m_ClientID == ph.ClientID) continue; // 본인 것은 제외시킴
				SendPacketToClient(pObject, ph, (BYTE*)version);
			}
		}
	}
	LeaveGCS(GCS_CSOCKPOOL);
}

void CClientSocketPool::BroadcastClientLogOFF(long cid)
{
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
	ph.Start = START_MARK;
	ph.Command = 0xC5;
	ph.ClientID = cid; // 추후 삽입함.
	ph.Param3[0] = 0; // LOG OFF
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;

	EnterGCS(GCS_CSOCKPOOL, "BroadcastClientLogOFF");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_hSocket != INVALID_SOCKET)
			{
				if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
				if(pObject->m_ClientID == ph.ClientID) continue; // 본인 것은 제외시킴
				SendPacketToClient(pObject, ph);
			}
		}
	}
	LeaveGCS(GCS_CSOCKPOOL);
}

CClientSocket* CClientSocketPool::FindClientType(int nType)
{
	CClientSocket* pRetObject = NULL;
	
	EnterGCS(GCS_CSOCKPOOL, "Find");
	//list<CClientSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	POSITION pos = m_lstObject.GetHeadPosition();
	while (pos != NULL)
	{		
		//CClientSocket* pObject = *iter;
		CClientSocket* pObject = m_lstObject.GetNext(pos);
		if(pObject)
		{
			if(pObject->m_nType == nType)
			{
				pRetObject = pObject;
				break;
			}
		}
	}
	LeaveGCS(GCS_CSOCKPOOL);
	
	return pRetObject;
}
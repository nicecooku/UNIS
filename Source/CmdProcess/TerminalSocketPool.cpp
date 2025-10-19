// TerminalSocketPool.cpp: implementation of the CTerminalSocketPool class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "CmdProcess.h"
#include "../../Inc/WSEAPI.h"
#include "Util.h"
#include "MainFrame.h"
#include "TerminalSocket.h"
#include "TerminalSocketPool.h"


#include "../Common/UCSocketClient/UCSocketClientType.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CTerminalSocketPool::CTerminalSocketPool(CMainFrame& rMain): m_rMain(rMain)
{
	InitializeGCS(GCS_TSOCKPOOL, "cs_TerminalSocketPool");
}

CTerminalSocketPool::~CTerminalSocketPool()
{
	Clear();
	DeleteGCS(GCS_TSOCKPOOL);
}

#if 1	//hwang
void CTerminalSocketPool::Add(long TerminalID, CTerminalSocket *pObject)
{
	EnterGCS(GCS_TSOCKPOOL, "Add");
	//m_lstObject.push_back(pObject);
	m_mapObject.SetAt(TerminalID, pObject);
	LeaveGCS(GCS_TSOCKPOOL);
}
#endif
/*
CTerminalSocket* CTerminalSocketPool::Add(SOCKET hSocket)
{
	EnterGCS(GCS_TSOCKPOOL, "Add");
	CTerminalSocket* pObject = Find(hSocket);
	if(pObject)
	{
		// 같은 소켓의 Object가 이미 존재한다.
		if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "CTerminalSocketPool.Add()", (long)pObject, hSocket);
		DeleteObject(pObject);
	}
	else
	{
		pObject = FindEmptyObject(false);
		if(pObject == NULL)
		{
			pObject = new CTerminalSocket(&m_rMain);
			m_lstObject.push_back(pObject);
		
			if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "Make New Terminal Socket", (long)pObject, hSocket);
		}
		else
		{
			if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "Find Empty Terminal Socket", (long)pObject, hSocket);
		}
	}
	LeaveGCS(GCS_TSOCKPOOL);

	if(pObject) 
	{
		pObject->m_hSocket = hSocket;
		pObject->m_ConnectionStatus = STATUS_CONNECTED;

		if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "Assigned hSocket to Terminal Socket", (long)pObject, hSocket);
	}
	return pObject;
}
*/
/*
CTerminalSocket* CTerminalSocketPool::Find(SOCKET hSocket, bool fLock)
{
	CTerminalSocket* pRetObject = NULL;

	if(fLock) EnterGCS(GCS_TSOCKPOOL, "Find");
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;

		if(pObject)
		{
			if(pObject->m_hSocket == hSocket)
			{
				pRetObject = pObject;
				break;
			}
		}
	}
	if(fLock) LeaveGCS(GCS_TSOCKPOOL);

	return pRetObject;
}
*/
CTerminalSocket* CTerminalSocketPool::FindWithID(long TerminalID)
{
	CTerminalSocket* pRetObject = NULL;

	EnterGCS(GCS_TSOCKPOOL, "FindWithID");
	//list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	//{
	//	CTerminalSocket* pObject = *iter;

	//	if(pObject)
	//	{
	//		if(pObject->m_TerminalInfo.TerminalID == TerminalID)
	//		{
	//			pRetObject = pObject;
	//			break;
	//		}
	//	}
	//}
	if (m_mapObject.Lookup(TerminalID, pRetObject) == true)
	{

	}
	LeaveGCS(GCS_TSOCKPOOL);

	return pRetObject;
}
/*
CTerminalSocket* CTerminalSocketPool::FindEmptyObject(bool fLock)
{
	CTerminalSocket* pRetObject = NULL;

	if(fLock) EnterGCS(GCS_TSOCKPOOL, "FindEmptyObject");
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;

		if(pObject)
		{
			if(pObject->m_hSocket == INVALID_SOCKET)
			{
				if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "CTerminalSocketPool.FindEmptyObject()");
				DeleteObject(pObject);
				pRetObject = pObject;
				break;
			}
		}
	}
	if(fLock) LeaveGCS(GCS_TSOCKPOOL);

	return pRetObject;
}
*/
/*
void CTerminalSocketPool::DeleteSocket(SOCKET hSocket)
{
	EnterGCS(GCS_TSOCKPOOL, "DeleteSocket(hSocket)");
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;

		if(pObject)
		{
			if(pObject->m_hSocket == hSocket)
			{
				if(pObject->m_hSocket != INVALID_SOCKET) WSEAPI_CloseSocket(pObject->m_hSocket); // WSEngine.dll로 소켓 Close 하도록 함.
				message_output(pObject->m_TerminalInfo.TerminalID, "CTerminalSocketPool.DeleteSocket(hSocket)");
				DeleteObject(pObject);
			}
		}
	}
	LeaveGCS(GCS_TSOCKPOOL);
}
*/
void CTerminalSocketPool::DeleteSocket(CTerminalSocket* pObject)
{
	if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "CTerminalSocketPool:DeleteSocket()", (long)pObject, pObject->m_hSocket);

	EnterGCS(GCS_TSOCKPOOL, "DeleteSocket(pObject)");
	if(pObject)
	{
		if(pObject->m_hSocket != INVALID_SOCKET) WSEAPI_CloseSocket(pObject->m_hSocket); // WSEngine.dll로 소켓 Close 하도록 함.
		DeleteObject(pObject);
	}
	LeaveGCS(GCS_TSOCKPOOL);
}

void CTerminalSocketPool::DeleteObject(CTerminalSocket* pObject)
{
	if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "CTerminalSocketPool:DeleteObject()", (long)pObject, pObject->m_hSocket);
	
	if(pObject) 
	{
		pObject->InitializeData();
	}
}

void CTerminalSocketPool::Clear(void)
{
	if(theApp.m_bDebugMessage) message_output("(S)CTerminalSocketPool:Clear()");

	EnterGCS(GCS_TSOCKPOOL, "Clear");
	//list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	//{
	//	CTerminalSocket* pObject = *iter;
	//	if(pObject)
	//	{
	//		if(pObject->m_hSocket != INVALID_SOCKET) WSEAPI_CloseSocket(pObject->m_hSocket); // WSEngine.dll로 소켓 Close 하도록 함.
	//		if(theApp.m_bDebugMessage) message_output("(M)CTerminalSocketPool:Clear()", (long)pObject, pObject->m_hSocket);
	//		DeleteObject(pObject);
	//		delete pObject;
	//	}
	//}
	//m_lstObject.clear();

	POSITION pos = m_mapObject.GetStartPosition();
	while (pos != NULL)
	{
		CTerminalSocket* pObject = m_mapObject.GetNextValue(pos);
		DeleteObject(pObject);
		delete pObject;
	}
	m_mapObject.RemoveAll();

	LeaveGCS(GCS_TSOCKPOOL);

	if(theApp.m_bDebugMessage) message_output("(E)CTerminalSocketPool:Clear()");
}

void CTerminalSocketPool::CheckTimeOut(void)
{
// 	// 쓰레드에서 호출 금지
// 	EnterGCS(GCS_TSOCKPOOL, "CheckTimeOut");
// 	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
// 	for (; iter != m_lstObject.end(); *iter++)
// 	{
// 		CTerminalSocket* pObject = *iter;
// 		if(pObject)
// 		{
// 			if(pObject->m_hSocket != INVALID_SOCKET)
// 			{
// 				CTime CurrTime = CTime::GetCurrentTime();
// 				CTimeSpan TimeSpan = CurrTime - pObject->m_LastRcvTm;
// 				long Interval = TimeSpan.GetTotalSeconds();
// 
// 				if(Interval > (theApp.m_sc.PollTime * 3) + 10/* || pObject->m_TerminalInfo.TerminalID == 0*/) // 폴링타임 3회 넘으면 단절
// 				{
// 					if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "CTerminalSocketPool:CheckTimeOut()", (long)pObject, pObject->m_hSocket);
// 					WSEAPI_CloseSocket(pObject->m_hSocket); // WSEngine.dll로 소켓 Close 하도록 함.
// 					m_rMain.TerminalDisconnectProc(pObject);
// 					pObject->RemoveData();
// 					DeleteObject(pObject);
// 				}
// 
// 			}
// 		}
// 	}
// 	LeaveGCS(GCS_TSOCKPOOL);
}
/*
BYTE* CTerminalSocketPool::MakeTerminalList_1(long * nTerminal)
{
	// 쓰레드에서 호출 금지
	long nCount = 0;
	BYTE* pTerminalList = NULL;

	EnterGCS(GCS_TSOCKPOOL, "MakeTerminalList_1");
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;
		if(pObject)
		{
			if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
			pTerminalList = (BYTE*)realloc(pTerminalList, (nCount+1)*sizeof(TERMINAL_STATUS_1));
			memcpy(&pTerminalList[nCount*sizeof(TERMINAL_STATUS_1)], &pObject->m_TerminalInfo, sizeof(TERMINAL_STATUS_1));
			nCount ++;
		}
	}
	LeaveGCS(GCS_TSOCKPOOL);

	*nTerminal = nCount;
	
	return pTerminalList;
}
*/
/*
BYTE* CTerminalSocketPool::MakeTerminalList_2(long * nTerminal)
{
	// 쓰레드에서 호출 금지
	long nCount = 0;
	BYTE* pTerminalList = NULL;
	TERMINAL_STATUS_2	tst2; memset(&tst2, 0, sizeof(TERMINAL_STATUS_2));

	EnterGCS(GCS_TSOCKPOOL, "MakeTerminalList_2");
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;
		if(pObject)
		{
			if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
			pTerminalList = (BYTE*)realloc(pTerminalList, (nCount+1)*sizeof(TERMINAL_STATUS_2));

			tst2.TerminalID = pObject->m_TerminalInfo.TerminalID;
			tst2.ts.state = pObject->m_curState.state;
			memcpy(tst2.TerminalIP, pObject->m_TerminalInfo.TerminalIP, 4);
			memcpy(&tst2.Firmware, &pObject->m_TerminalInfo.Firmware, sizeof(VERSION_INFO));
			memcpy(&tst2.Protocol, &pObject->m_TerminalInfo.Protocol, sizeof(VERSION_INFO));
			memcpy(&tst2.CardReader, &pObject->m_TerminalInfo.CardReader, sizeof(VERSION_INFO));
			//memcpy(tst2.MacAddr, pObject->m_TerminalInfo.MacAddr, 6);
			tst2.ModelNo = pObject->m_TerminalInfo.ModelNo;

			memcpy(&pTerminalList[nCount*sizeof(TERMINAL_STATUS_2)], &tst2, sizeof(TERMINAL_STATUS_2));

			nCount ++;
		}
	}
	LeaveGCS(GCS_TSOCKPOOL);

	*nTerminal = nCount;
	
	return pTerminalList;
}
*/
// 실제 전송하는 부분
long CTerminalSocketPool::SendDataToTerminal(CTerminalSocket *pTSocket, BYTE *pSendData, long nSendLen)
{
	if(nSendLen == 0) return 0;

	long ret = 0;
	
	if(pTSocket)
	{
		if(pTSocket->m_ConnectionStatus == STATUS_LOGON && pTSocket->m_hSocket != NULL)
		{
			EnterCriticalSection(&theApp.tSocket.cs);
			theApp.tSocket.tmEnter = GetTickCount();
			theApp.tSocket.hSocket = pTSocket->m_hSocket;


			PACKET_HEADER ph; memcpy(&ph, pSendData, LEN_HEADER);
			/*
			if(ph.Command == 0x27)
			{
				CString str; str.Format("0x27 : %02x%02x%02x%02x%02x%02x%02x%02x%02x%02x%02x%02x%02x%02x%02x%02x",
					pSendData[32],pSendData[33],pSendData[34],pSendData[35],pSendData[36],pSendData[37],pSendData[38],pSendData[39],pSendData[40],pSendData[41],pSendData[42],pSendData[43],pSendData[44],pSendData[45],pSendData[46],pSendData[47]);
				message_output(pTSocket->m_TerminalInfo.TerminalID, str);
			}
			*/
#ifdef _DEBUG
			char szLog[1024];
			if(ph.Start == '#' || ph.Start == '!')
			{
				sprintf(szLog, "s-->t start=%c, tid=%d,cmd=%02x, extlen=%d, idx=%d", ph.Start, pTSocket->m_TerminalInfo.TerminalID, ph.Command, ph.ExtraDataLen, ph.Param2);
				message_output(szLog);
			}
#endif
			if((ret = WSEAPI_SendData(pTSocket->m_hSocket, pSendData, nSendLen, 0)) == WSEAPIERR_ERROR)
			{
				message_output(pTSocket->m_TerminalInfo.TerminalID, "CTerminalSocketPool.SendDataToTerminal() Error!!!");
				//DeleteObject(pObject);
			}

			theApp.tSocket.tmEnter = 0;
			theApp.tSocket.hSocket = INVALID_SOCKET;
			LeaveCriticalSection(&theApp.tSocket.cs);
		}
	}
	return ret;
}

// by kks, 이중전달을 CS내에서 한꺼번에 전송함

long CTerminalSocketPool::SendPacketToTerminal(CTerminalSocket *pTSocket, PACKET_HEADER ph, BYTE *pExtraData, bool fLock)
{
	long ret = 0;
	BYTE cryptoData[MAX_SOCKET_BUFFSIZE] = {0,};

	if(fLock) EnterGCS(GCS_TSOCKPOOL, "SendPacketToTerminal");
	if(pTSocket)
	{
		if(pTSocket->m_ConnectionStatus == STATUS_LOGON && pTSocket->m_hSocket != NULL)
		{
			bool bCrypto = false;
//#ifdef _CRYPTO
			if(theApp.m_sc.encryptedPacket && 
			   pTSocket->m_TerminalInfo.Protocol.MajorVer == 3 && 
			   pTSocket->m_TerminalInfo.Protocol.MinorVer > 5) bCrypto = true;
//#endif
			if(bCrypto)
			{
				// 암호화 지원 단말기
				if(ph.Start == '!') 
				{
					switch(ph.Command) 
					{
					case 0x01:
					case 0x0A:
					case 0x20:
					case 0x21:
						break;
					default:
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
						}
						// CheckSum Remake
						ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
						ph.ExtraCheckSum = GetExtraCheckSum(cryptoData, ph.ExtraDataLen);
						// 전문 전송함
						SendDataToTerminal(pTSocket, (BYTE*)&ph, LEN_HEADER);
						if(ph.ExtraDataLen > 0 && pExtraData != NULL) SendDataToTerminal(pTSocket, cryptoData, ph.ExtraDataLen);
						if(fLock) LeaveGCS(GCS_TSOCKPOOL);
						return 0;
					}
				}
			}
			SendDataToTerminal(pTSocket, (BYTE*)&ph, LEN_HEADER);
			if(ph.ExtraDataLen > 0 && pExtraData != NULL) SendDataToTerminal(pTSocket, pExtraData, ph.ExtraDataLen);
		}
	}
	
	if(fLock) LeaveGCS(GCS_TSOCKPOOL);
	return ret;
}
/*
long CTerminalSocketPool::SendPacketToTerminalWithID(long tid, PACKET_HEADER ph, BYTE *pExtraData)
{
	long ret = 0;
	BYTE cryptoData[MAX_SOCKET_BUFFSIZE] = {0,};

	EnterGCS(GCS_TSOCKPOOL, "SendPaketToTerminalWithID");

	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;
		if(pObject)
		{
			if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
			if(pObject->m_TerminalInfo.TerminalID == tid)
			{
				bool bCrypto = false;
//#ifdef _CRYPTO
				if(theApp.m_sc.encryptedPacket && 
				   pObject->m_TerminalInfo.Protocol.MajorVer == 3 && 
				   pObject->m_TerminalInfo.Protocol.MinorVer > 5) bCrypto = true;
//#endif
				if(bCrypto)
				{
					// 암호화 지원 단말기
					if(ph.Start == START_MARK)
					{
						switch(ph.Command) 
						{
						case 0x01: // 이곳에 암호화 필요없는 커맨드 삽입
						case 0x0A:
						case 0x20:
						case 0x21:
							break;
						default:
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
							}
							// CheckSum Remake
							ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
							ph.ExtraCheckSum = GetExtraCheckSum(cryptoData, ph.ExtraDataLen);
							// 전문 전송함
							SendDataToTerminal(pObject, (BYTE*)&ph, LEN_HEADER);
							if(ph.ExtraDataLen > 0 && pExtraData != NULL) SendDataToTerminal(pObject, cryptoData, ph.ExtraDataLen);
							continue;
						}
					}
				}

				SendDataToTerminal(pObject, (BYTE*)&ph, LEN_HEADER);
				if(ph.ExtraDataLen > 0 && pExtraData != NULL) SendDataToTerminal(pObject, pExtraData, ph.ExtraDataLen);
			}
		}
	}
	
	LeaveGCS(GCS_TSOCKPOOL);
	return ret;
}
*/
/*
long CTerminalSocketPool::CompletePacketToAllTerminal(PACKET_HEADER ph, BYTE* pExtData)
{
	// 암호화 Data 생성
	BYTE	extData[MAX_SOCKET_BUFFSIZE];

	if(ph.Start == START_MARK) //일반전문
	{
		memcpy(extData, pExtData, ph.ExtraDataLen);
	}
	else if(ph.Start == '#') // SEED256 암호화 by kks
	{
		if(ph.ExtraDataLen > 0) // 암호화 작업함
		{
			memcpy(&extData[0], &ph.ExtraDataLen, 2);
			memcpy(&extData[4], pExtData, ph.ExtraDataLen);
			int targetLen = 4 + ph.ExtraDataLen;
			int cryptoCount = targetLen / 16;
			if((targetLen % 16) > 0) cryptoCount++;

			for(int i=0; i < cryptoCount; i++)
			{
				SeedEncrypt(&extData[i*16], theApp.pdwRoundKey);
			}
			ph.ExtraDataLen = cryptoCount * 16;
			// CheckSum 다시 생성
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = GetExtraCheckSum(extData, ph.ExtraDataLen);
		}
	}

	EnterGCS(GCS_TSOCKPOOL, "CompletePacketToAllTerminal");
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;

		if(pObject)
		{
			if(pObject->m_hSocket != INVALID_SOCKET)
			{
				if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;
				ph.TerminalID = pObject->m_TerminalInfo.TerminalID;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				
				SendDataToTerminal(pObject, (BYTE*)&ph, LEN_HEADER);
				if(ph.ExtraDataLen > 0 ) SendDataToTerminal(pObject, extData, ph.ExtraDataLen);
			}
		}
	}
	LeaveGCS(GCS_TSOCKPOOL);

	return 0;
}
*/
/*
long CTerminalSocketPool::BypassToTerminal(long TerminalID, BYTE * pSendBuf, long nSendLen)
{
	EnterGCS(GCS_TSOCKPOOL, "BypassToTerminal");
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;

		if(pObject)
		{
			if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;

			PACKET_HEADER ph; memcpy(&ph, pSendBuf, LEN_HEADER);

			if(pObject->m_TerminalInfo.TerminalID == TerminalID) 
			{
				//SendDataToTerminal(pObject, pSendBuf, nSendLen);
				if(ph.ExtraDataLen > 0)
					SendPacketToTerminal(pObject, ph, &pSendBuf[LEN_HEADER]);
				else
					SendPacketToTerminal(pObject, ph);
			}
		}
	}
	LeaveGCS(GCS_TSOCKPOOL);

	return 0;
}
*/
/*
BOOL CTerminalSocketPool::IsExistConnection(long TerminalID, BYTE* TerminalIP, CTerminalSocket* pTerminal)
{
	//
	// 1. 서로 다른 단말이지만 같은 ID로 Logon하는 경우... 나중 접속을 해제
	// 2. 같은 단말이 같은 ID로 Logon하는 경우 이전 접속을 해제.
	//
	
	BOOL bResult = FALSE;
	
	EnterGCS(GCS_TSOCKPOOL, "IsExistConnection");
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;
		if(pObject)
		{
			if(TerminalID == pObject->m_TerminalInfo.TerminalID) // 이미 존재하는 ID로 Logon 시도
			{
				if(memcmp(TerminalIP, pObject->m_TerminalInfo.TerminalIP, 4) == 0) // 동일한 IP ==> 동일한 단말기 간주함
				{
					if(pTerminal != pObject) // 자기자신은 패스
					{
						// 경우 2.
						if(theApp.m_bDebugMessage) message_output(TerminalID, "IsExistConnection(Same IP)", pTerminal->m_hSocket, pObject->m_hSocket);

						if(pObject->m_hSocket != INVALID_SOCKET) WSEAPI_CloseSocket(pObject->m_hSocket); // WSEngine.dll로 소켓 Close 하도록 함.
						DeleteObject(pObject);
					}
				}
				else
				{
					// 경우 1.
					if(theApp.m_bDebugMessage) message_output(TerminalID, "IsExistConnection(Diff IP)", pTerminal->m_hSocket, pObject->m_hSocket);
					bResult = TRUE;
					break;
				}
			}			
		}
	}

	LeaveGCS(GCS_TSOCKPOOL);	

	return bResult;
}
*/
#ifdef _PEOPLE_COUNT
BOOL CTerminalSocketPool::ProcessPeopleCount(void)
{
	// Thread Call
	EnterGCS(GCS_TSOCKPOOL, "ProcessPeopleCount");
	
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;

		if(pObject)
		{
			
		}
	}
	LeaveGCS(GCS_TSOCKPOOL);

	return 0;
}
#endif

bool CTerminalSocketPool::SendAttendCount(LPCSTR sPlaceCode, long nTotalStudent, long nAttendStudent)
{
	bool bResult = true;


	return bResult;
}

bool CTerminalSocketPool::ProcessCommandDown(void) // pack #1. 함수 통째로
{
	char szMsg[1024]={0,};
	bool bResult = true;

	if(!theApp.udbMain.fStateDB) return false;

	int nCmdCount = 0;  //대전
	DWORD dwLen;
	BYTE retVal = theApp.udbMain.dbRecordRead("tCommandDown", 1, "",
		"COUNT(1)", COL_LONG, &nCmdCount, sizeof(nCmdCount), &dwLen);
	if (nCmdCount == 0) return false;

	EnterGCS(GCS_TSOCKPOOL, "ProcessCommandDown"); // 이부분 때문에 Main Thread 행 걸림
	
	POSITION pos = m_mapObject.GetStartPosition();
	
	while (pos != NULL)
	{
		CTerminalSocket* pObject = m_mapObject.GetNextValue(pos);
		if(pObject)
		{
// 			if(theApp.m_bDebugMessage) 
// 			{
// 				sprintf(szMsg, "-->TID=%08d, Status=%d, Count=%d", pObject->m_TerminalInfo.TerminalID, pObject->m_ConnectionStatus, pObject->m_cntCommandDown); message_output(szMsg);
// 			}
			
			if(pObject->m_ConnectionStatus != STATUS_LOGON) continue;

			if(pObject->m_cntCommandDown == 0)
			{	// 전송중인 사용자가 없다
				if (TerminalCommandDown(pObject))
				{
					pObject->m_cntCommandDown++; // Command 보내면 그때부터 Count 시작
				}
			}
			else if(pObject->m_cntCommandDown <= TIMEOUT_COUNT_COMMAND_DOWN)
			{
				// 사용자 전송중...
				pObject->m_cntCommandDown++;
			}
			else // COMMAND Timeout 처리 ==> 실패 처리함.(Retry Count 증가)
			{
				// 사용자 전송 타임아웃 발생
				pObject->m_cmdDown.retryCount++;
				CString strQ;
				if(pObject->m_cmdDown.retryCount >= 2)
				{
					strQ.Format("delete from tCommandDown where C_RegTime = '%s' and L_UID = %d and L_TID = %d",
						pObject->m_cmdDown.regTime, pObject->m_cmdDown.uid, pObject->m_cmdDown.tid);   // by cider  
				}
				else
				{
					strQ.Format("UPDATE tCommandDown SET L_RetryCount = %d where C_RegTime = '%s' and L_UID = %d and L_TID = %d",
						pObject->m_cmdDown.retryCount, pObject->m_cmdDown.regTime, pObject->m_cmdDown.uid, pObject->m_cmdDown.tid);
				}
				theApp.udbMain.dbExecuteQuery(strQ); // by cider
				pObject->m_cntCommandDown = 0;
				
			}
		}

	}
	LeaveGCS(GCS_TSOCKPOOL);

	return bResult;
}

bool CTerminalSocketPool::TerminalCommandDown(CTerminalSocket* pTSocket)
{
	if(!theApp.udbMain.fStateDB) return false;
	bool bSendFlag = false;

	BYTE	retCode;
	BYTE	cmdData[SOCKET_BUFFSIZE]={0,};
	memset(&pTSocket->m_cmdDown, 0x00, sizeof(COMMAND_DOWN)); // Reset Buffer

	if(pTSocket->m_lstCmdRecord.size() == 0)
	{
		// 단말기의 CommandDown 작업 리스트를 만든다.
		
		CString strQ, strColumn;
		// 10분간 대기(네트워크 단절 처리위해) ==> 1회 타임아웃 30초(TIMEOUT_COUNT_COMMAND_DOWN)
		if (theApp.udbMain.dbType == DB_ORACLE)
		{
			strQ.Format("where L_TID = %d and L_RetryCount < 5 and ROWNUM < 20 order by L_RetryCount, C_RegTime, L_index", pTSocket->m_TerminalInfo.TerminalID);
			strColumn.Format("C_RegTime");
		}
		else if (theApp.udbMain.dbType == DB_MYSQL)
		{
			strQ.Format("where L_TID = %d and L_RetryCount < 5 order by L_RetryCount, C_RegTime, L_index LIMIT 0,20", pTSocket->m_TerminalInfo.TerminalID);
			strColumn.Format("C_RegTime");
		}
		else
		{
			strQ.Format("where L_TID = %d and L_RetryCount < 5 order by L_RetryCount, C_RegTime, L_index", pTSocket->m_TerminalInfo.TerminalID);
			strColumn.Format("top 20 C_RegTime");
		}

		if(theApp.m_bDebugMessage) 
		{
			message_output(pTSocket->m_TerminalInfo.TerminalID, "TerminalCommandDown", 0);
		}


		long	len;
		COMMAND_DOWN_RECORD cmdRecord; memset(&cmdRecord, 0 ,sizeof(COMMAND_DOWN_RECORD));
		//pTSocket->m_cmdDown;
		retCode = theApp.udbMain.dbFetchRead("tCommandDown", 10, strQ,
					strColumn, COL_CHAR, cmdRecord.regTime, sizeof(cmdRecord.regTime), &len,
					"L_CID", COL_LONG, &cmdRecord.cid, sizeof(cmdRecord.cid), &len,
					"L_Index", COL_LONG, &cmdRecord.index, sizeof(cmdRecord.index), &len,
					"L_TID", COL_LONG, &cmdRecord.tid, sizeof(cmdRecord.tid), &len,
					"L_UID", COL_LONG, &cmdRecord.uid, sizeof(cmdRecord.uid), &len,
					"L_CMD", COL_LONG, &cmdRecord.cmd, sizeof(cmdRecord.cmd), &len,
					"L_DataType", COL_LONG, &cmdRecord.dataType, sizeof(cmdRecord.dataType), &len,	
					"L_DataLen", COL_LONG, &cmdRecord.dataLen, sizeof(cmdRecord.dataLen), &len,
					"B_Data", COL_LVBINARY, cmdData, sizeof(cmdData), &len,
					"L_RetryCount", COL_LONG, &cmdRecord.retryCount, sizeof(cmdRecord.retryCount), &len);

		if(retCode == RSP_OK)
		{
			int MaxDataLen = 1024 * 1024; // 1 Mbytes
			while(theApp.udbMain.dbFetchGet() == RSP_OK)
			{
				PACKET_HEADER ph; memcpy(&ph, cmdData, sizeof(ph));
				ph.ClientID = (short)theApp.m_cid;  // by cider
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
				memcpy(cmdData, &ph, sizeof(ph));
				
				cmdRecord.cid = theApp.m_cid;  // by cider
				
				COMMAND_DOWN_RECORD* pRecord = (COMMAND_DOWN_RECORD*)malloc(sizeof(COMMAND_DOWN_RECORD));
				memset(pRecord, 0, sizeof(COMMAND_DOWN_RECORD));
				memcpy(pRecord, &cmdRecord, sizeof(COMMAND_DOWN_RECORD));
				if(cmdRecord.dataLen > 0) 
				{
					pRecord->data = (BYTE*)malloc(cmdRecord.dataLen);
					memcpy(pRecord->data, cmdData, cmdRecord.dataLen);
				} 

				EnterGCS(GCS_TCMDDOWN,"TerminalCommandDown");

				if(pRecord->tid == pTSocket->m_TerminalInfo.TerminalID)
					pTSocket->m_lstCmdRecord.push_back(pRecord);
				else
					message_output(pTSocket->m_TerminalInfo.TerminalID, "CommandDown list input error(TerminalID mismatched).!!!", pRecord->tid);

				LeaveGCS(GCS_TCMDDOWN);
				

				MaxDataLen = MaxDataLen - pRecord->dataLen;
				if(MaxDataLen <= 0) break;
				// by cider
// 				if(MaxDataLen <= 0 && cmdRecord.cmd == 0x27 && pRecord->data[21]==0) 
// 					break; // 단말기마다  최대 1Mbytes 정도 할당 한다.
// 				else if(MaxDataLen <= 0 && cmdRecord.cmd == 0x2c) 
// 					break; // 단말기마다  최대 1Mbytes 정도 할당 한다.
			}
			if(theApp.m_bDebugMessage) 
			{
				if(pTSocket->m_lstCmdRecord.size() > 0) message_output(pTSocket->m_TerminalInfo.TerminalID, "GetCommandDownFromDB", pTSocket->m_lstCmdRecord.size());
			}
			theApp.udbMain.dbFetchEnd();
		}
		else if(retCode == RSP_ERROR)
		{
			theApp.udbMain.dbFetchEnd();
			message_output("[R:tCommandDown] Fail to get tcommanddown.!!!");
			if(theApp.udbMain.IsNeedReconnect()) theApp.udbMain.fStateDB = false; // 메인 UDB 재접속 유도

			return false; // 대전 20181109
		}

	}

	// Command Down List의 처음 레코드를 가져온다.
	BOOL	bProcess = FALSE;
	COMMAND_DOWN_RECORD* pRecord = NULL;

	EnterGCS(GCS_TCMDDOWN,"TerminalCommandDown");
	list<COMMAND_DOWN_RECORD*>::iterator iter = pTSocket->m_lstCmdRecord.begin();
	for (; iter != pTSocket->m_lstCmdRecord.end(); *iter++)
	{
		pRecord = *iter;

		if(pRecord->tid == pTSocket->m_TerminalInfo.TerminalID)
		{
			pTSocket->m_lstCmdRecord.erase(iter);
			memcpy(&pTSocket->m_cmdDown, pRecord, sizeof(COMMAND_DOWN));
			if(pRecord->data) memcpy(cmdData, pRecord->data, pRecord->dataLen);
			if(pRecord->data) free(pRecord->data);
			free(pRecord);
			bProcess = TRUE;
			if(theApp.m_bDebugMessage) message_output(pTSocket->m_TerminalInfo.TerminalID, "Get command from CommandDownList", pTSocket->m_lstCmdRecord.size());
			break;
		}
		else
		{
			message_output(pTSocket->m_TerminalInfo.TerminalID, "CommandDown list output error(TerminalID mismatched).!!!", pRecord->tid);
			// Error 상태 삭제
			iter = pTSocket->m_lstCmdRecord.erase(iter);
			if(pRecord->data) free(pRecord->data);
			free(pRecord);
		}
	}
	LeaveGCS(GCS_TCMDDOWN);
	
	if(bProcess)
	{
		if(pTSocket->m_cmdDown.cmd == CMD_SEND_USER3 || 
		   pTSocket->m_cmdDown.cmd == CMD_SEND_USER3_FACE) // 단말 사용자 관리(0x27)
		{
			if(pTSocket->m_cmdDown.dataType == 0) // Data bypass
			{
				if(pTSocket->m_cmdDown.dataLen > 0)
				{
//					if(theApp.m_bDebugMessage)
					{
						char szLog[1024];
						sprintf(szLog, "send> tid=%d,cmd=%02x, extlen=%d, uid=%d, cid=%d", 
							pTSocket->m_TerminalInfo.TerminalID, pTSocket->m_cmdDown.cmd, pTSocket->m_cmdDown.dataLen, pTSocket->m_cmdDown.uid, pTSocket->m_cmdDown.cid);
						message_output(szLog);
	//					SendDataToTerminal(pTSocket, cmdData, pTSocket->m_cmdDown.dataLen);
					}

// 					CString strQuery;
// 					strQuery.Format("Insert Into tAuditServer (C_EventTime, L_LogonID, L_Section, L_Detail, C_Target, L_Process, C_Remark) values ('%s',%d,%d,%d,'%04d',%d,'AC%d')", 
// 						pTSocket->m_cmdDown.regTime,0, 2, 10, pTSocket->m_cmdDown.uid,9, pTSocket->m_TerminalInfo.TerminalID);
// 					theApp.udbMain.dbExecuteQuery(strQuery);

					theApp.pSocket->Send(cmdData, pTSocket->m_cmdDown.dataLen);
					
					bSendFlag = true;
				}
			}
			else if(pTSocket->m_cmdDown.dataType == 1) // 사용자 추가 전문 생성 후 전송
			{
			
			}
			else if(pTSocket->m_cmdDown.dataType == 2) // 사용자 삭제 전문 생성 후 전송
			{
			
			}
		}
		if(pTSocket->m_cmdDown.cmd == CMD_REQUEST_USERDOWN) // 단말기에서 사용자 다운로드 요청(0x31)
		{
			if(pTSocket->m_cmdDown.dataLen > 0)
			{
				//SendDataToTerminal(pTSocket, cmdData, pTSocket->m_cmdDown.dataLen);
				theApp.pSocket->Send(cmdData, pTSocket->m_cmdDown.dataLen);
				bSendFlag = true;
			}
		}
	}
// 	else if(retCode == RSP_ERROR)
// 	{
// 		message_output(theApp.udbMain.ErrorString("[R:tCommandDown] Fail to get Terminal Command Down.!!!"));
// 		if(theApp.udbMain.IsNeedReconnect()) theApp.udbMain.fStateDB = false; // 메인 UDB 재접속 유도
// 	}
	return bSendFlag;
}
/*
bool CTerminalSocketPool::TerminalCommandDown(CTerminalSocket* pTSocket)
{
	if(!theApp.udbCmd.fStateDB) return false;
	bool bSendFlag = false;

	BYTE	cmdData[SOCKET_BUFFSIZE];
	memset(&pTSocket->m_cmdDown, 0x00, sizeof(COMMAND_DOWN)); // Reset Buffer

	CString strQ;
	// 10분간 대기(네트워크 단절 처리위해) ==> 1회 타임아웃 30초(TIMEOUT_COUNT_COMMAND_DOWN)
	strQ.Format("where L_TID = %d and L_RetryCount < 20 order by C_RegTime, L_index", pTSocket->m_TerminalInfo.TerminalID);
	long	len;
	BYTE retCode = theApp.udbCmd.dbRecordRead("tCommandDown", 10, strQ,
				"C_RegTime", COL_CHAR, pTSocket->m_cmdDown.regTime, sizeof(pTSocket->m_cmdDown.regTime), &len,
				"L_CID", COL_LONG, &pTSocket->m_cmdDown.cid, sizeof(pTSocket->m_cmdDown.cid), &len,
				"L_Index", COL_LONG, &pTSocket->m_cmdDown.index, sizeof(pTSocket->m_cmdDown.index), &len,
				"L_TID", COL_LONG, &pTSocket->m_cmdDown.tid, sizeof(pTSocket->m_cmdDown.tid), &len,
				"L_UID", COL_LONG, &pTSocket->m_cmdDown.uid, sizeof(pTSocket->m_cmdDown.uid), &len,
				"L_CMD", COL_LONG, &pTSocket->m_cmdDown.cmd, sizeof(pTSocket->m_cmdDown.cmd), &len,
				"L_DataType", COL_LONG, &pTSocket->m_cmdDown.dataType, sizeof(pTSocket->m_cmdDown.dataType), &len,
				"L_DataLen", COL_LONG, &pTSocket->m_cmdDown.dataLen, sizeof(pTSocket->m_cmdDown.dataLen), &len,
				"B_Data", COL_LVBINARY, cmdData, sizeof(cmdData), &len,
				"L_RetryCount", COL_LONG, &pTSocket->m_cmdDown.retryCount, sizeof(pTSocket->m_cmdDown.retryCount), &len);
	if(retCode == RSP_OK)
	{
		if(pTSocket->m_cmdDown.cmd == CMD_SEND_USER3) // 단말 사용자 관리(0x27)
		{
			if(pTSocket->m_cmdDown.dataType == 0) // Data bypass
			{
				if(pTSocket->m_cmdDown.dataLen > 0)
				{
					SendDataToTerminal(pTSocket, cmdData, pTSocket->m_cmdDown.dataLen);
					bSendFlag = true;
				}
			}
			else if(pTSocket->m_cmdDown.dataType == 1) // 사용자 추가 전문 생성 후 전송
			{
			
			}
			else if(pTSocket->m_cmdDown.dataType == 2) // 사용자 삭제 전문 생성 후 전송
			{
			
			}
		}
		if(pTSocket->m_cmdDown.cmd == CMD_REQUEST_USERDOWN) // 단말기에서 사용자 다운로드 요청(0x31)
		{
			if(pTSocket->m_cmdDown.dataLen > 0)
			{
				SendDataToTerminal(pTSocket, cmdData, pTSocket->m_cmdDown.dataLen);
				bSendFlag = true;
			}
		}


	}
	else if(retCode == RSP_ERROR)
	{
		message_output(theApp.udbCmd.ErrorString("[R:tCommandDown] Fail to get Terminal Command Down.!!!"));
		if(theApp.udbCmd.IsNeedReconnect()) theApp.udbCmd.fStateDB = false; // 메인 UDB 재접속 유도
	}
	return bSendFlag;
}
*/
bool CTerminalSocketPool::IsLessCustomCommand(long nMin)
{
	int nCount = 0;
	bool bRet = true;
	if(nMin <= 0) return bRet;


	return bRet;
}


/*
void CTerminalSocketPool::SendToAllTerminalServerKey()
{
	CTerminalSocket* pRetObject = NULL;
	
//	if(fLock) EnterGCS(GCS_TSOCKPOOL, "FindEmptyObject");
	list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	for (; iter != m_lstObject.end(); *iter++)
	{
		CTerminalSocket* pObject = *iter;
		
		if(pObject)
		{
			if(pObject->m_hSocket != INVALID_SOCKET)
			{
				pObject->SendMKeyServerKey(pObject->m_TerminalInfo.TerminalID);
			}
		}
	}
//	if(fLock) LeaveGCS(GCS_TSOCKPOOL);
}
*/
void CTerminalSocketPool::RemoveObject(long TerminalID)
{
	CTerminalSocket* pRetObject = NULL;
	
	//	if(fLock) EnterGCS(GCS_TSOCKPOOL, "FindEmptyObject");
	//list<CTerminalSocket*>::iterator iter = m_lstObject.begin();
	//for (; iter != m_lstObject.end(); *iter++)
	//{
	//	CTerminalSocket* pObject = *iter;		
	//	if(pObject)
	//	{
	//		if(pObject->m_TerminalInfo.TerminalID == Tid)
	//		{
	//			message_output(Tid, "-->RemoveObject");
	//			m_lstObject.erase(iter);
	//			delete pObject;
	//			break;
	//		}
	//	}
	//}
	if (m_mapObject.Lookup(TerminalID, pRetObject) == true)
	{
		m_mapObject.RemoveKey(TerminalID);
		pRetObject->ClearCommandDownList(); // by cider
		delete pRetObject;
	}
}

int CTerminalSocketPool::TerminalCount()
{
	return m_mapObject.GetCount();
}
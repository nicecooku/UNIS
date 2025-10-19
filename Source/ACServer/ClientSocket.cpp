#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "ClientSocket.h"
#include "ClientSocketPool.h"
#include "Terminal.h"
#include "TerminalSocket.h"
#include "TerminalSocketPool.h"
#include "User.h"
#include "Util.h"
#include "../../Inc/WSEAPI.h"

#include "../Common/UCSocketClient/UCSocketClientType.h"

#ifdef _NVR
#include "../Common/Nvr/UnionDbApi.h"
#endif	//_NVR

#include "MobileKeyProcessor.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// 전역 변수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// External 변수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
extern CPtrList				g_AuthList;
extern CPtrList				g_LogReqList;		// 인증기록 가져오기에 대한 list
extern CMainFrame*			g_MainFrame;
extern BOOL					g_IsRunning;

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// 전역 함수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
UINT LogUpLoadProc(LPVOID pParam);
BOOL IsPermission(MATCH_INFO * pmi, USER_DATA* pudi, BYTE btype);
///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// External 함수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
extern BOOL IsPermissionDate(char * pDateLimit);
extern BOOL IsAthorizedGate(MATCH_INFO * pmi, USER_DATA * pudi);
extern void	display_status( char *str, int len );

CClientSocket::CClientSocket()
{
	m_nType = 0;
}

CClientSocket::CClientSocket(CMainFrame * pMain)
{
	m_pMain = pMain;
	m_ClientID = 0;		// by cider 2017.10.31
	m_nType = 0;
	InitializeData();
	/*
#ifdef _MULTI_THREAD
	m_hThreadEvent = CreateEvent(NULL, FALSE, FALSE, NULL);
	m_pSocketThread = new CSocketThreadForClient(*this);
#endif
	*/
}


CClientSocket::~CClientSocket()
{
	/*
#ifdef _MULTI_THREAD
	if(m_pSocketThread) delete m_pSocketThread;
	if(m_hThreadEvent) CloseHandle(m_hThreadEvent);
#endif
	*/
}

void CClientSocket::InitializeData(void)
{
	m_hSocket = INVALID_SOCKET;
	g_MainFrame->m_ClientIDs[m_ClientID] = 0;	// by cider 2017.10.31
	m_ClientID = 0;
	
	memset(m_ClientIP, 0x00, sizeof m_ClientIP);
	m_ConnectionStatus = STATUS_NONE;
	memset(&m_mvChannel, 0, sizeof(MV_CHANNEL_INFO));
//	m_RemoveFlag = 0;
//	m_ReceiveBytes = 0;
//	m_nRecvLen = 0;
//	memset(m_ReceiveBuf, 0, sizeof m_ReceiveBuf);
	/*
#ifdef _MULTI_THREAD
	if(m_hThreadEvent) ResetEvent(m_hThreadEvent);
	//memset(m_RecvBuf, 0 , sizeof(m_RecvBuf));	// Receive 버퍼
	//m_nRecvBufLen = 0;
	m_PacketData.Clear();
#endif
	*/
}

void CClientSocket::ProcessPendingRead(SOCKET hSocket, BYTE* pRecvData, long nRecvLen)
{
	if(hSocket == INVALID_SOCKET) return;
	if(NULL == pRecvData) return;
	if(0 == nRecvLen) return;

	// WSEngin.dll에서 생성한 RecvData Buffer를 그대로 사용한다.
	RcvDataProcess(hSocket, pRecvData, nRecvLen);
}


long CClientSocket::RcvDataProcess(SOCKET hSocket, BYTE *pOrgBuf, long nOrgLen)
{
	if(nOrgLen < LEN_HEADER) return -1;
	
	/*********************************** 전문형식 ********************************************/
	/*																				         */
	/*	1Byte	1Byte	 2Byte	  4Byte	   4Byte	4Byte	 8Byte     4Byte	    4Byte    */
	/*  -------------------------------------------------------------------------------------*/
	/*	 !	   Command	  CID	   TID     Param1	Param2	 Param3   ErrorCode	  ExtraData  */
	/*																			             */
	/*****************************************************************************************/

	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
	memcpy(&ph, pOrgBuf, LEN_HEADER);


	if(theApp.m_bDebugMessage)
	{
		char msg[1024];
 		sprintf(msg, "-->Client 요청처리(%d) : Command(%02X), Terminal(%d), ExtraLen(%d)", ph.ClientID, ph.Command, ph.TerminalID, ph.ExtraDataLen);
 		message_output(msg);
	}

	BYTE	buf[MAX_SOCKET_BUFFSIZE];
	long	nLen=0;
	if(ph.Start == '#')
	{
		if(ph.ExtraDataLen > 0) // 암호화 풀어서 처리하자
		{
			BYTE tempBuff[MAX_SOCKET_BUFFSIZE];
			memcpy(tempBuff, pOrgBuf, nOrgLen);
			int idx = LEN_HEADER;
			int cryptoCount = ph.ExtraDataLen / 16;

			for(int i=0; i<cryptoCount; i++)
			{
				SeedDecrypt(&tempBuff[idx], theApp.pdwRoundKey);
				idx+= 16;
			}
			ph.Start = START_MARK; // 일반 전문으로 전환
			memcpy(&ph.ExtraDataLen, &tempBuff[LEN_HEADER], 2);

			// CheckSum 다시 계산. 2014.10.20 이재우
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&tempBuff[LEN_HEADER+4], ph.ExtraDataLen);

			memcpy(&buf[nLen], &ph, LEN_HEADER); nLen += LEN_HEADER;
			memcpy(&buf[nLen], &tempBuff[LEN_HEADER+4], ph.ExtraDataLen); nLen += ph.ExtraDataLen;
		}
		else // 헤드부만 전송(일반 전문으로 전환)
		{
			ph.Start = START_MARK;
			memcpy(buf, &ph, LEN_HEADER);
			nLen = LEN_HEADER;
		}

		if(theApp.m_sc.encryptedPacket) // 단말기가 패킷 암호화를 지원하는 체크. 2014.10.20 이재우. Pack #1 부분에 영향을 줄수 있음(CTerminalSocket에서 단말기 찾는 기능 부분).
		{
			if(ph.TerminalID > 0)
			{
				CTerminalSocket * pTerminal = m_pMain->m_pTerminalPool->FindWithID(ph.TerminalID);
				if(pTerminal)
				{
					if(pTerminal->m_TerminalInfo.Protocol.MajorVer == 3 && pTerminal->m_TerminalInfo.Protocol.MinorVer < 6)
					{
						// 패킷 암호화를 지원하지 않는 단말기.
						memcpy(pOrgBuf, buf, nLen);
						nOrgLen = nLen;
					}
				}
			}
		}

	}
	else
	{
		memcpy(buf, pOrgBuf, nOrgLen);
		nLen = nOrgLen;
	}
	//m_pMain->ParsingPacket(Header, buf, LEN_HEADER);

	switch( buf[1] ) // Command
	{
		case CMD_REQUEST_CLIENTLOGON:	// Client Logon
		{
			m_ConnectionStatus = STATUS_LOGON;
			
			//by cider 2017.10.31
			m_nType = ph.Param3[0];

			if(m_nType == 1)	//ComProcess
			{
				m_ClientID = 999;
				m_pMain->m_ClientIDs[m_ClientID] = 1;
			}
			else if(m_nType == 2)	// FaceServer
			{
				m_ClientID = 998;
				m_pMain->m_ClientIDs[m_ClientID] = 1;
			}
			else
			{
				m_ClientID = m_pMain->GetNextClientId();
				// by cider 
				if(m_ClientID >= MAX_CLIENT)	
				{
					m_pMain->m_pClientPool->Delete(m_hSocket);
					break;
				}
			}
			
			m_AdminID = ph.Param1;
			memcpy(m_Version, ph.Param3, 4);
			memset(m_szVersion, 0x00, sizeof(m_szVersion));
			if(ph.ExtraDataLen > 0)
			{
				memset(m_szVersion, 0x00, sizeof(m_szVersion));
				strncpy(m_szVersion, (char*)&buf[LEN_HEADER], ph.ExtraDataLen);
			}
			memcpy(&ph.ClientID, &m_ClientID, LEN_CID);
			memcpy(m_ClientIP, &ph.Param2, LEN_PARAM2);
			
			//ph.Param2 = theApp.udbTemp.fStateDB; // 임시 DB(UNIS_Temp)상태 보냄
			memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
			char szSiteInfo[SIZE_APP_VERSION+1]={0,};
			strcpy(szSiteInfo, theApp.m_szAppVersion);

/*			m_nType = ph.Param3[0];

#ifdef _CMD_PROCESS	//2015-12-10	황덕하 : RemoteManager, ComProcess 구분용.						
			if(m_nType == 1)	//ComProcess
			{
				m_ClientID = 999;
				ph.ClientID = m_ClientID;
				m_pMain->m_ClientIDs[m_ClientID] = 1;
			}
#endif

			//황덕하:FaceServer
			if(m_nType == 2)
			{
				m_ClientID = 998;
				ph.ClientID = m_ClientID;
				m_pMain->m_ClientIDs[m_ClientID] = 1;
			}
*/
			

			ph.ExtraDataLen = sizeof(szSiteInfo);
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)szSiteInfo, ph.ExtraDataLen);
			// Server --> Client
			m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)szSiteInfo);
			m_pMain->m_pClientPool->BroadcastClientLogON(m_ClientID, m_szVersion, m_AdminID, ph.Param2); // Broadcast LOG ON

			CString strMsg; //by cider
			strMsg.Format("Client %d Connected (%d, %d.%d.%d.%d)", m_ClientID, m_AdminID, m_ClientIP[0], m_ClientIP[1],m_ClientIP[2],m_ClientIP[3]);
			message_output(strMsg.GetBuffer(0));
//#ifndef _NO_NVR, 
#ifdef _NVR	
			if(m_pMain->m_pNVRSocket != NULL)
			{
				OutputDebugString("License Request\n");
				ph.Command = 0xA7;
				ph.ExtraDataLen = 0;
				ph.ExtraCheckSum = 0;
				
				EnterCriticalSection(&theApp.cSocket.cs);
				theApp.cSocket.tmEnter = GetTickCount();
				theApp.cSocket.hSocket = m_pMain->m_pNVRSocket->m_hSocket;

				if(WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, (BYTE *)&ph, LEN_HEADER, 0) == WSEAPIERR_ERROR)
				{
					message_output("CMD_REQUEST_CLIENTLOGON 0xA8 SendData Error!!");
				}
				
				theApp.cSocket.tmEnter = 0;
				theApp.cSocket.hSocket = INVALID_SOCKET;
				LeaveCriticalSection(&theApp.cSocket.cs);
			}
#endif	//_NVR
			break;
		}
		case CMD_NOTIFY_CLIENTLOGOFF:  // Client Disconnect
		{
			CClientSocket* pObject = m_pMain->m_pClientPool->Find(m_hSocket);
			
			m_pMain->m_pClientPool->BroadcastClientLogOFF(pObject->m_ClientID); // Broadcast LOG OFF
			g_MainFrame->m_ClientIDs[pObject->m_ClientID] = 0;
			m_pMain->m_pClientPool->Delete(m_hSocket);
			break;
		}
		case CMD_REQUEST_CLIENTLIST: // 클라이언트 리스트
		{
			long   num = 0, size = 0, nClient = 0;

			BYTE tlpacket[LEN_HEADER + 1400];  // Extra Max = 1400(100 * 14)  by cider 2017.10.31
			ph.Command = 0xC4; // 0xC2로 온 경우 모든 클라이언트로 Client 리스트 다시 보낸다.
			memcpy(tlpacket, (BYTE*)&ph, LEN_HEADER);

			BYTE* pClientList = m_pMain->m_pClientPool->MakeClientList(&nClient);

			long count = 100, cpos = 0;

			if(nClient > 0)
				num = nClient / 100;
			else
				num = 0;

			for(long i = 0; i < num; i ++) 
			{
				memcpy(&tlpacket[POS_PARAM1], &count, LEN_PARAM1);
				size = count * 14;
				memset(&tlpacket[POS_EXTRADATA], 0, size);
				memcpy(&tlpacket[POS_EXTRADATA], &size, LEN_EXTRADATA);
				memcpy(&tlpacket[LEN_HEADER], &pClientList[cpos*14], size);
				tlpacket[LEN_HEADER-2] = GetHeaderCheckSum((BYTE*)&tlpacket);
				tlpacket[LEN_HEADER-1] = 0;
				m_pMain->m_pClientPool->SendToAllClient(tlpacket, LEN_HEADER + size, 0);	
				cpos += count;
				Sleep(100);
			}

			if(nClient > cpos)
			{
				count = nClient - cpos;
				memcpy(&tlpacket[POS_PARAM1], &count, LEN_PARAM1);
				size = count * 14;
				memset(&tlpacket[POS_EXTRADATA], 0, size);
				memcpy(&tlpacket[POS_EXTRADATA], &size, LEN_EXTRADATA);
				memcpy(&tlpacket[LEN_HEADER], &pClientList[cpos*14], size);
				tlpacket[LEN_HEADER-2] = GetHeaderCheckSum((BYTE*)&tlpacket);
				tlpacket[LEN_HEADER-1] = 0;
				m_pMain->m_pClientPool->SendToAllClient(tlpacket, LEN_HEADER + size, 0);	
			}

			free(pClientList);
			break;
		}
		case CMD_REQUEST_CLIENTLIST_2: // 클라이언트 리스트 2(Full Version)
		{
			long	nContinue = 0; // 연속플래그(0:최초, 1:계속)
			long   num = 0, size = 0, nClient = 0;

			BYTE tlpacket[LEN_HEADER + 8000]; // Extra Max = 7600(100 * 76)
			ph.Command = 0xC7; // 0xC7로 온 경우 모든 클라이언트로 Client 리스트 다시 보낸다.
			memcpy(tlpacket, (BYTE*)&ph, LEN_HEADER);

			BYTE*	pClientList = m_pMain->m_pClientPool->MakeClientList2(&nClient);

			long count = 100, cpos = 0;

			if(nClient > 0)
				num = nClient / 100;
			else
				num = 0;

			// 100 개 단위 묶은것 보내고
			for(long i = 0; i < num; i ++) 
			{
				memcpy(&tlpacket[POS_PARAM1], &count, LEN_PARAM1);
				memcpy(&tlpacket[POS_PARAM2], &nContinue, LEN_PARAM2);
				size = count * 76;
				memset(&tlpacket[POS_EXTRADATA], 0, size);
				memcpy(&tlpacket[POS_EXTRADATA], &size, LEN_EXTRADATA);
				memcpy(&tlpacket[LEN_HEADER], &pClientList[cpos*76], size);
				tlpacket[LEN_HEADER-2] = GetHeaderCheckSum((BYTE*)&tlpacket);
				tlpacket[LEN_HEADER-1] = 0;
				//m_pMain->m_pClientPool->SendToAllClient(tlpacket, LEN_HEADER + size, 0);
				m_pMain->m_pClientPool->SendDataToClient(this, tlpacket, LEN_HEADER + size);		// by cider
				cpos += count;
				if(nContinue == 0) nContinue = 1;
				Sleep(100);
			}
			// 나머지 보냄
			if(nClient > cpos)
			{
				count = nClient - cpos;
				memcpy(&tlpacket[POS_PARAM1], &count, LEN_PARAM1);
				memcpy(&tlpacket[POS_PARAM2], &nContinue, LEN_PARAM2);
				size = count * 76;
				memset(&tlpacket[POS_EXTRADATA], 0, size);
				memcpy(&tlpacket[POS_EXTRADATA], &size, LEN_EXTRADATA);
				memcpy(&tlpacket[LEN_HEADER], &pClientList[cpos*76], size);
				tlpacket[LEN_HEADER-2] = GetHeaderCheckSum((BYTE*)&tlpacket);
				tlpacket[LEN_HEADER-1] = 0;
				//m_pMain->m_pClientPool->SendToAllClient(tlpacket, LEN_HEADER + size, 0);
				m_pMain->m_pClientPool->SendDataToClient(this, tlpacket, LEN_HEADER + size);		// by cider
				if(nContinue == 0) nContinue = 1;
			}
			free(pClientList);

			break;
		}
		case CMD_REQUEST_TERMINALLIST: // 단말기 리스트
		{
			long   nBlockNum = 0, nExtraLen = 0, nTerminal = 0;

			BYTE tmpacket[LEN_HEADER + sizeof(TERMINAL_STATUS_1) * 100] = {0,};
			memcpy(tmpacket, (BYTE*)&ph, LEN_HEADER);
	
			BYTE * tmInfo = m_pMain->m_pTerminalPool->MakeTerminalList_1(&nTerminal);

			long nBlockCount = 100, nSendCount = 0;

			// 전송할 블럭을 계산한다.
			if(nTerminal > 0)
				nBlockNum = nTerminal / 100;
			else
				nBlockNum = 0;

			if(nBlockNum == 0)
			{
				// 접속된 단말기가 없는경우도 전송
				ph.Param1 = 0;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = 0;
				m_pMain->m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
			}

			for(long i = 0; i < nBlockNum; i ++) 
			{
				memcpy(&tmpacket[POS_PARAM1], &nBlockCount, LEN_PARAM1);
				nExtraLen = nBlockCount * sizeof(TERMINAL_STATUS_1);
				memcpy(&tmpacket[POS_EXTRADATA], &nExtraLen, LEN_EXTRADATA);
				memcpy(&tmpacket[LEN_HEADER], &tmInfo[nSendCount*sizeof(TERMINAL_STATUS_1)], nExtraLen);
				tmpacket[LEN_HEADER-2] = GetHeaderCheckSum((BYTE*)&tmpacket);
				tmpacket[LEN_HEADER-1] = 0;
				m_pMain->m_pClientPool->SendToAllClient(tmpacket, LEN_HEADER + nExtraLen, 0);
				nSendCount += nBlockCount;
				Sleep(100);
			}

			if(nTerminal > nSendCount)
			{
				nBlockCount = nTerminal - nSendCount;
				memcpy(&tmpacket[POS_PARAM1], &nBlockCount, LEN_PARAM1);
				nExtraLen = nBlockCount * sizeof(TERMINAL_STATUS_1);
				memset(&tmpacket[POS_EXTRADATA], 0, nExtraLen);
				memcpy(&tmpacket[POS_EXTRADATA], &nExtraLen, LEN_EXTRADATA);
				memcpy(&tmpacket[LEN_HEADER], &tmInfo[nSendCount*sizeof(TERMINAL_STATUS_1)], nExtraLen);
				tmpacket[LEN_HEADER-2] = GetHeaderCheckSum((BYTE*)&tmpacket);
				tmpacket[LEN_HEADER-1] = 0;
				m_pMain->m_pClientPool->SendToAllClient(tmpacket, LEN_HEADER + nExtraLen, 0);	
			}

			free(tmInfo);
			break;
		}
		case CMD_REQUEST_TERMINALLIST_2: // 현재 연결중인 단말기 리스트 전송(대체용)
		{
			long   nBlockNum = 0, nExtraLen = 0, nTerminal = 0;

			BYTE tmpacket[LEN_HEADER + sizeof(TERMINAL_STATUS_2) * 100] = {0,};
			memcpy(tmpacket, (BYTE*)&ph, LEN_HEADER);

			BYTE * tmInfo = m_pMain->m_pTerminalPool->MakeTerminalList_2(&nTerminal);

			ph.Param2 = 2; // ExtraData Version. Version=1에서 Model, MacAddr 필드 추가
			if(nTerminal == 0)
			{
				// 접속된 단말기가 없는경우도 전송
				ph.Param1 = 0;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = 0;
				m_pMain->m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
			}
			else
			{
				long nBlockCount = 100, nSendCount = 0;
				// 전송할 블럭을 계산한다.
				if(nTerminal > 0)
					nBlockNum = nTerminal / 100;
				else
					nBlockNum = 0;

				// Block Data(Full count : 100) Block 갯수만큼 
				for(long i = 0; i < nBlockNum; i ++) 
				{
					memcpy(&tmpacket[POS_PARAM1], &nBlockCount, LEN_PARAM1);
					nExtraLen = nBlockCount * sizeof(TERMINAL_STATUS_2);
					memcpy(&tmpacket[POS_EXTRADATA], &nExtraLen, LEN_EXTRADATA);
					memcpy(&tmpacket[LEN_HEADER], &tmInfo[nSendCount*sizeof(TERMINAL_STATUS_2)], nExtraLen);
					tmpacket[LEN_HEADER-2] = GetHeaderCheckSum((BYTE*)&tmpacket);
					tmpacket[LEN_HEADER-1] = 0;
					m_pMain->m_pClientPool->SendDataToClient(this, tmpacket, LEN_HEADER + nExtraLen);
					nSendCount += nBlockCount;
					Sleep(100);
				}

				// Block Data 외 나머지 데이타 전송
				if(nTerminal > nSendCount)
				{
					nBlockCount = nTerminal - nSendCount;
					memcpy(&tmpacket[POS_PARAM1], &nBlockCount, LEN_PARAM1);
					nExtraLen = nBlockCount * sizeof(TERMINAL_STATUS_2);
					memset(&tmpacket[POS_EXTRADATA], 0, nExtraLen);
					memcpy(&tmpacket[POS_EXTRADATA], &nExtraLen, LEN_EXTRADATA);
					memcpy(&tmpacket[LEN_HEADER], &tmInfo[nSendCount*sizeof(TERMINAL_STATUS_2)], nExtraLen);
					tmpacket[LEN_HEADER-2] = GetHeaderCheckSum((BYTE*)&tmpacket);
					tmpacket[LEN_HEADER-1] = 0;
					m_pMain->m_pClientPool->SendDataToClient(this, tmpacket, LEN_HEADER + nExtraLen);				
				}
			}
			free(tmInfo);
			break;
		}

		case CMD_WORK_LOG_UPLOAD:
		{
			memset(&m_ti, 0,sizeof(TIME_INFO));
			memcpy(&m_ti, ph.Param3, LEN_PARAM3);
		}
		case CMD_BROADCAST_SYNCH_DATA:
		{			
			// 사용자 정보 및 단말기 정보 변경시 메모리DB도 변경 해야한다.
			long TargetID=0;
			memcpy(&TargetID, (BYTE*)ph.Param3, sizeof(LONG));
			buf[LEN_HEADER-2] = GetHeaderCheckSum((BYTE*)buf);
			buf[LEN_HEADER-1] = 0;
			m_pMain->m_pClientPool->SendToAllClient((BYTE*)buf, nLen, 1); // 본인것 제외

			//Sleep(200); //반영 속도가 빠른경우 가끔 죽음
			if(ph.Param1 == JOB_CLASS_EMPLOYE || ph.Param1 == JOB_CLASS_VISITOR || ph.Param1 == JOB_CLASS_BLACKLIST)
			{
				CHANGED_USERDATA_PROPERTY_1 up1;
				memcpy(&up1, &ph.Param3[4], 1);
#if 1	//2016.02.19 황덕하 : Imkey 발급후 결과를 받기위한 처리수정
				DWORD ImkeyStatus = 0x00000004;
				m_pMain->ChangeUserInfo(ph.Param2, TargetID, &up1, NULL, &ImkeyStatus);				
				if(ImkeyStatus != 0x00000004)
				{
					ph.Param2 = JOB_IMKEY_STATUS;
					ph.ClientID = 0;
					//ph.Param3[6] = ImkeyStatus;
					memcpy(&ph.ErrorCode, &ImkeyStatus, sizeof(ImkeyStatus));
					ph.ExtraDataLen = 0;
					ph.ExtraCheckSum = 0;
					m_pMain->m_pClientPool->SendDataToClient(this, (BYTE*)&ph, LEN_HEADER);
				}
#else
				m_pMain->ChangeUserInfo(ph.Param2, TargetID, &up1, NULL);
#endif
			}
			else if(ph.Param1 == JOB_CLASS_TERMINAL)
				m_pMain->ChangeTerminalInfo(ph.Param2, TargetID);
			else if(ph.Param1 == JOB_CLASS_CONFIG)
			{
				int TemplateFormat = theApp.m_sc.TemplateFormat;

				m_pMain->GetServerConfig();

				
				if(TemplateFormat != theApp.m_sc.TemplateFormat) // 지문 템플릿 포멧이 다르면 변경
				{
					DWORD dwRet = UCBioAPI_SetTemplateFormat(m_pMain->m_hUCBioAPI, theApp.m_sc.TemplateFormat);
					dwRet = UCBioAPI_ClearFastSearchDB(m_pMain->m_hUCBioAPI);
					dwRet = m_pMain->AllocFingerprintData();

					CString strMsg;
					strMsg.Format("[JOB_CLASS_CONFIG, AllocFingerprintData] %d", theApp.m_sc.TemplateFormat);
					message_output(strMsg); //by cider
				}
				
			}
			else if(ph.Param1 == JOB_CLASS_ACCESS || ph.Param1 == JOB_CLASS_HOLIDAY)
				m_pMain->AllocAccessCtrl(); // 출입권한 정보 변경시 전체 다시 로드 한다.
			else if(ph.Param1 == JOB_CLASS_ACCESS_GROUP_SHIFT)
				m_pMain->AllocAccessGroupShiftData(); // 출입그룹 Shift 정보 변경시 전체 다시 로드 한다.
			else if(ph.Param1 == JOB_CLASS_MAIL)
				m_pMain->RefreshMailConfig();
			else if(ph.Param1 == JOB_CLASS_FINGERPRINT)
				m_pMain->AllocUserData();
#ifdef _NVR			
			else if(ph.Param1 == JOB_CLASS_NVR)
			{
				long ChannelID;
				memcpy(&ChannelID, ph.Param3, 4);
				switch(ph.Param2)
				{
					case JOB_PROC_INSERT:
					case JOB_PROC_MODIFY:
					case JOB_PROC_DELETE:
					case JOB_PROC_SETTING:
						m_pMain->RefreshNvrConfig(ChannelID, ph.Param2);
						break;
				}
			}
#endif //_NVR

			

			break;
		}
		case CMD_REQUEST_PICTURE:
		{
			PICTURE_INFO pi; memset(&pi, 0, sizeof(PICTURE_INFO));
			memcpy(&pi, &buf[LEN_HEADER], sizeof(PICTURE_INFO));
			BYTE * pPicData = FindPictureFromLocalDisk(&pi);
			int	ExtraLen = 0;
			memcpy(ph.ErrorCode, "4010", 4);
			if(pPicData)
			{
				PICTURE_HEADER PicHeader; memset(&PicHeader, 0, sizeof(PICTURE_HEADER));
				memcpy(&PicHeader, pPicData, sizeof(PICTURE_HEADER));
				ExtraLen = PicHeader.Size + sizeof(PICTURE_HEADER);
				memcpy(ph.ErrorCode, "0000", 4);
			}
			ph.ExtraDataLen = ExtraLen;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)pPicData, ph.ExtraDataLen);

			m_pMain->m_pClientPool->SendPacketToClient(this, ph, pPicData);
			if(pPicData) free(pPicData);
			break;
		}

		case CMD_SEND_TIMESET:
			MakeTimeInfo(ph.Param3);
			m_pMain->m_pTerminalPool->BypassToTerminal(ph.TerminalID, pOrgBuf, nOrgLen);
			break;
		case CMD_SEND_OPENDOOR: // 강제 Door Open
			// 로그 DB에 남기고 모든 클라이언트로 회신줌
			{
				// 단말로 출입문 개방 보내고
				m_pMain->m_pTerminalPool->BypassToTerminal(ph.TerminalID, pOrgBuf, nOrgLen);
				
				long logClass = 3; // 사용자 조작
				long logDetail;
				if(ph.Param3[0] == 1) logDetail = 32; // 출입문 해정
				else if(ph.Param3[0] == 2) logDetail = 33; // 출입문 시정
				else if(ph.Param3[0] == 3) logDetail = 34; // 세트 설정
				else if(ph.Param3[0] == 4) logDetail = 35; // 세트 설정
				else logDetail = 31; // 일시개방
				

				// 모든 클라이언트에 변경 알림(DB 저장포함)
				m_pMain->SendToClientTerminalState(ph.ClientID, ph.TerminalID, ph.Param1, logClass, logDetail, true );
			}
			break;
		case CMD_SET_EMERGENCY: // 단말기 상황 수동 해제
			{
				// 단말로 상황 수동 해제 보내고
				m_pMain->m_pTerminalPool->BypassToTerminal(ph.TerminalID, pOrgBuf, nOrgLen);
				
				long logClass = 3; // 사용자 조작
				long logDetail = 49; // 수동 상황 해제

				// 모든 클라이언트에 변경 알림(DB 저장포함)
				m_pMain->SendToClientTerminalState(ph.ClientID, ph.TerminalID, ph.Param1, logClass, logDetail, true);
			}
			break;

		case CMD_SEND_USBACCESSLOG: // Remote Manager에서 USB로부터 로그 Import시 발생
		{
			PACKET_HEADER rph; memset(&rph, 0, sizeof(PACKET_HEADER));
			rph.Start = ph.Start;
			rph.Command = ph.Command;
			rph.ClientID = ph.ClientID;
			rph.TerminalID = ph.TerminalID;
			memset(rph.ErrorCode, 0x30, LEN_ERRORCODE);
			if(ParsingReceiveAccessLogData_USB((BYTE*)buf, nLen) == FALSE)
			{
				ChangeErrorCodeLongToChar(ERR_UNKNOWN, rph.ErrorCode);
			}
			m_pMain->m_pClientPool->SendPacketToClient(this, rph);
			break;
		}
		case CMD_SEND_ACCESSLOG: // Remote Manager에서 로그 Import요청 발생
		{
			PACKET_HEADER rph; memset(&rph, 0, sizeof(PACKET_HEADER));
			rph.Start = ph.Start;
			rph.Command = ph.Command;
			rph.ClientID = ph.ClientID;
			rph.TerminalID = ph.TerminalID;
			memset(rph.ErrorCode, 0x30, LEN_ERRORCODE);

			if(SaveReceiveAccessLogData(ph, &buf[LEN_HEADER], ph.ExtraDataLen) == FALSE)
			{
				ChangeErrorCodeLongToChar(ERR_DB_ACCESS, rph.ErrorCode);
			}
			m_pMain->m_pClientPool->SendPacketToClient(this, rph);
			break;
		}
		case CMD_TEST_COMMAND: // TEST
		{
			PACKET_HEADER rph; memset(&rph, 0, sizeof(PACKET_HEADER));
			rph.Start = ph.Start;
			rph.Command = ph.Command;
			rph.ClientID = ph.ClientID;
			rph.TerminalID = ph.TerminalID;
			memset(rph.ErrorCode, 0x30, LEN_ERRORCODE);
			m_pMain->m_pClientPool->SendPacketToClient(this, rph);
			break;
		}
		case CMD_BYPASS_TO_IBOX:
		{
			int idxChannel = ph.Param3[2];
			
			if(ph.Param3[0] == 0x01 && ph.Param1 == 0)
			{
				// 처음 시작
				ResponseMovieToManager(buf, nLen);

				if(m_mvChannel[idxChannel].nFileSize == 0)
					m_pMain->m_pTerminalPool->BypassToTerminal(ph.TerminalID, pOrgBuf, nOrgLen);
			}
			else
			{
				if(m_mvChannel[idxChannel].nFileSize == 0)
					m_pMain->m_pTerminalPool->BypassToTerminal(ph.TerminalID, pOrgBuf, nOrgLen);
				else
					ResponseMovieToManager(buf, nLen);
			}
			break;
		}
		case CMD_DDNS_CONFIG:
		{
			if(ph.ExtraDataLen == sizeof(PK_DDNS_CONFIG))
			{
				PK_DDNS_CONFIG ddns; 
				memcpy(&ddns, &buf[LEN_HEADER], ph.ExtraDataLen);

				char buf[1024]={0,};
				DDNS_PACKET_HEADER ph; memset(&ph, 0, sizeof(DDNS_PACKET_HEADER));	
				DDNS_DYNAMIC_UPDATE_REQ ureq; memset(&ureq, 0, sizeof(DDNS_DYNAMIC_UPDATE_REQ));	
				
				sprintf((char*)ureq.HostName, "%s", ddns.HostName);
				ureq.AdFamily = AF_INET;
				//inet_pton(ureq.AdFamily, theApp.systemAddr, ureq.LocalIP);
				struct sockaddr_in addr;
				_inet_pton(AF_INET, theApp.systemAddr, (void*)&addr);
				memcpy((char*)ureq.LocalIP, &addr.sin_addr, sizeof(addr.sin_addr));
				//StrToHex((BYTE*)theApp.systemMac, ureq.MacAddr, 12);

				memcpy(ureq.MacAddr, theApp.systemMac, 6);
				memcpy(ureq.ContractNo, ddns.ContractNo, SIZE_CONTRACTNO);
				ureq.Port[0] = theApp.m_sc.TerminalPort;

				ph.Start = START_MARK;
				ph.Command = 0xD1;
				ph.Param[0] = 0x01; //Request
				ph.ExtraLen = sizeof(DDNS_DYNAMIC_UPDATE_REQ);
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&ureq, ph.ExtraLen);

				memcpy(buf, &ph, sizeof(DDNS_PACKET_HEADER));
				memcpy(&buf[sizeof(DDNS_PACKET_HEADER)], &ureq, sizeof(DDNS_DYNAMIC_UPDATE_REQ));

				char DDNSIP[16]={0,};
				//struct sockaddr_in addr;
				memset(DDNSIP, 0, sizeof(DDNSIP));

				hostent *hent = gethostbyname("ddns.unioncomm.co.kr");
				if(hent != NULL)
				{
					memcpy(DDNSIP, *hent->h_addr_list, hent->h_length);
					//inet_pton(AF_INET, m_strDDNSIP, (void*)&addr);
					addr.sin_family = AF_INET;
					memcpy(&addr.sin_addr, DDNSIP, sizeof(addr.sin_addr));
					addr.sin_port = htons(9980);
					m_pMain->m_pDDNSSock->SetClient(m_ClientID, ddns);
					int nLen = m_pMain->m_pDDNSSock->SendTo(buf, sizeof(DDNS_PACKET_HEADER)+ph.ExtraLen, (sockaddr*)&addr, sizeof(addr));
				}
			}
			
			break;
		}
		case 0xA1:
		{			
#ifdef _NVR	//hwang: NVRServer
			int ret = -1;
			if(m_pMain->m_pNVRSocket)
			{
				EnterCriticalSection(&theApp.cSocket.cs);
				theApp.cSocket.tmEnter = GetTickCount();
				theApp.cSocket.hSocket = m_pMain->m_pNVRSocket->m_hSocket;
				
				if(ph.Param3[0] == 0x00)	//Get
				{					
					if((ret = WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, (BYTE *)&ph, LEN_HEADER, 0)) == WSEAPIERR_ERROR)
					{
						message_output("CClientSocket 0xA1 SendData Fail");
					}
				}
				else
				{
					if((ret = WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, (BYTE *)&buf, LEN_HEADER + ph.ExtraDataLen, 0)) == WSEAPIERR_ERROR)
					{
						message_output("CClientSocket 0xA1 SendData Fail");
					}					
				}
				
				theApp.cSocket.tmEnter = 0;
				theApp.cSocket.hSocket = INVALID_SOCKET;
				LeaveCriticalSection(&theApp.cSocket.cs);
			}
#endif
			break;
		}
		case 0xA2:	//이벤트 녹화 요청
			{
#ifdef _NVR 	//hwang: NVRServer
				int ret = -1;
				if(m_pMain->m_pNVRSocket)
				{
					EnterCriticalSection(&theApp.cSocket.cs);
					theApp.cSocket.tmEnter = GetTickCount();
					theApp.cSocket.hSocket = m_pMain->m_pNVRSocket->m_hSocket;
					
					if((ret = WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, (BYTE *)&ph, LEN_HEADER, 0)) == WSEAPIERR_ERROR)
					{
						message_output("CClientSocket 0xA2 SendData Fail");
					}

					theApp.cSocket.tmEnter = 0;
					theApp.cSocket.hSocket = INVALID_SOCKET;
					LeaveCriticalSection(&theApp.cSocket.cs);
				}
#endif
			}
			break;
		case 0xA3:	//녹화영상 기간 요청
			{	
#ifdef _NVR	//hwang: NVRServer
				int ret = -1;
				if(m_pMain->m_pNVRSocket)
				{
					EnterCriticalSection(&theApp.cSocket.cs);
					theApp.cSocket.tmEnter = GetTickCount();
					theApp.cSocket.hSocket = m_pMain->m_pNVRSocket->m_hSocket;
					
					if((ret = WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, (BYTE *)&buf, LEN_HEADER + ph.ExtraDataLen, 0)) == WSEAPIERR_ERROR)
					{
						message_output("CClientSocket 0xA3 SendData Fail");
					}

					theApp.cSocket.tmEnter = 0;
					theApp.cSocket.hSocket = INVALID_SOCKET;
					LeaveCriticalSection(&theApp.cSocket.cs);
				}
#endif
			}
			break;
		case 0xA4:	//Image DB 생성 유무 체크
			{
#ifdef _NVR	//hwang: NVRServer
				int ret = -1;
				if(m_pMain->m_pNVRSocket)
				{
					EnterCriticalSection(&theApp.cSocket.cs);
					theApp.cSocket.tmEnter = GetTickCount();
					theApp.cSocket.hSocket = m_pMain->m_pNVRSocket->m_hSocket;
					
					if((ret = WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, (BYTE *)&ph, LEN_HEADER, 0)) == WSEAPIERR_ERROR)
					{
						message_output("CClientSocket 0xA4 SendData Fail");
					}

					theApp.cSocket.tmEnter = 0;
					theApp.cSocket.hSocket = INVALID_SOCKET;
					LeaveCriticalSection(&theApp.cSocket.cs);
				}
#endif
			}
			break;
		case 0xA5:	//녹화영상 기간조회(일괄)
			{

#ifdef _NVR	//hwang: NVRServer
				int ret = -1;
				if(m_pMain->m_pNVRSocket)
				{
					EnterCriticalSection(&theApp.cSocket.cs);
					theApp.cSocket.tmEnter = GetTickCount();
					theApp.cSocket.hSocket = m_pMain->m_pNVRSocket->m_hSocket;
					
					if((ret = WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, (BYTE *)&ph, LEN_HEADER, 0)) == WSEAPIERR_ERROR)
					{
						message_output("CClientSocket 0xA5 SendData Fail");
					}

					theApp.cSocket.tmEnter = 0;
					theApp.cSocket.hSocket = INVALID_SOCKET;
					LeaveCriticalSection(&theApp.cSocket.cs);
				}
#endif
			}
			break;
		case CMD_REQUEST_DEVICE_DISCOVERY:
		{
#ifdef _NVR	//hwang: NVRServer
			int ret = -1;
			BYTE ExtraData[4096]={0,};
			DEVICEINFO NvrDevice; memset(&NvrDevice, 0 ,sizeof(DEVICEINFO));
			memcpy(&NvrDevice, &buf[LEN_HEADER], ph.ExtraDataLen);

			if(m_pMain->m_pNVRSocket)
			{				
				EnterCriticalSection(&theApp.cSocket.cs);
				theApp.cSocket.tmEnter = GetTickCount();
				theApp.cSocket.hSocket = m_pMain->m_pNVRSocket->m_hSocket;
				
				if(ph.Param3[0] == 0)
				{
					if((ret = WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, (BYTE *)&ph, LEN_HEADER, 0)) == WSEAPIERR_ERROR)
					{
						message_output("CClientSocket CMD_REQUEST_DEVICE_DISCOVERY SendData Fail");
					}
				}
				else
				{
					if(ph.ExtraDataLen > 0)
					{
						if((ret = WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, buf, LEN_HEADER + ph.ExtraDataLen, 0)) == WSEAPIERR_ERROR)
						{
							message_output("CClientSocket 0xA4 SendData Fail");
						}
					}
					else
					{
						if((ret = WSEAPI_SendData(m_pMain->m_pNVRSocket->m_hSocket, (BYTE *)&ph, LEN_HEADER, 0)) == WSEAPIERR_ERROR)
						{
							message_output("CClientSocket 0xA4 SendData Fail");
						}
					}
				}
				
				theApp.cSocket.tmEnter = 0;
				theApp.cSocket.hSocket = INVALID_SOCKET;
				LeaveCriticalSection(&theApp.cSocket.cs);
				
			}
#endif
			break;
		}
		case CMD_REQUEST_BLANKID:
		{
			long nBlankID = 0;

			if(ph.Param1 == 0)
				nBlankID = m_pMain->m_pUser->GetBlankUserID();
			else if(ph.Param1 == 1)
				nBlankID = m_pMain->m_pTerminal->GetBlankTerminalID();
			else if(ph.Param1 == 2)
				nBlankID = m_pMain->m_pUser->GetBlankVisitorID();

			ph.Param2 = nBlankID;
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = 0;
			m_pMain->m_pClientPool->SendPacketToClient(this, ph);
			break;
		}
		//Mobile Key
		case CMD_SET_MOBILEKEY:
			{
				MOBILE_KEY_SETUP mks;
				memcpy(&mks, &buf[LEN_HEADER], ph.ExtraDataLen);
				
				int nRet = 0;
				if(ph.Param3[0] == 0x00)		//RegAdmin
				{	
					//nRet = m_pMain->m_pMobileKeyProcessor->GetAccessToken();    // 테스트
					nRet = m_pMain->m_pMobileKeyProcessor->RegAdmin(&mks);		//관리자 등록 성공시 단말기도 등록처리함.					
				}
				else if(ph.Param3[0] == 0x01)	//Modify
				{
					nRet = m_pMain->m_pMobileKeyProcessor->ChangeAdmin(&mks);						
				}
				else if(ph.Param3[0] == 0x02)	//UnregAdmin
				{
					nRet = m_pMain->m_pMobileKeyProcessor->UnregAdmin(&mks);
				}
				else if(ph.Param3[0] == 0x04)	//Login
				{						
					m_pMain->m_pMobileKeyProcessor->SetLoginAccount((char *)mks.szUserEMail, (char *)mks.szUserPassword);

					m_pMain->m_pMobileKeyProcessor->m_bManualLogOut = true;
#if 1
					nRet = m_pMain->m_pMobileKeyProcessor->RefreshAccessToken(TRUE);
					if(nRet == 0)
#else
					if(strlen(m_pMain->m_pMobileKeyProcessor->m_RefreshToken.c_str()) > 0)					
#endif
					{						
						nRet = m_pMain->m_pMobileKeyProcessor->LoginAdmin();
						m_pMain->m_pMobileKeyProcessor->m_nRetryCount = 0;		
					}
					m_pMain->m_pMobileKeyProcessor->m_bManualLogOut = false;
				}
				else if(ph.Param3[0] == 0x05)	//LogOut
				{
					m_pMain->m_pMobileKeyProcessor->LogOutAdmin();
					m_pMain->m_pMobileKeyProcessor->m_bManualLogOut = true;
				}
				
				if(nRet)
				{
					CString strRet;
					strRet.Format("%04d", nRet);
					memcpy(ph.ErrorCode, strRet, 4);
				}
				
				ph.ExtraDataLen = 0; 
				ph.ExtraCheckSum = 0;				
				m_pMain->m_pClientPool->SendPacketToClient(this, ph);			
			}
			break;
		case CMD_MOBILEKEY_STATUS:
			{
				m_pMain->m_pMobileKeyProcessor->m_nClientID = ph.ClientID;
				m_pMain->m_pMobileKeyProcessor->m_nRetryCount = 0;				
			}
			break;
		case CMD_MOBILEKEY_DISCARD:		//모바일키 폐기
			{
				//char mobilekey[18 + 1] = {0,};
				char keycode[SIZE_UUID*2 + 1] = {0,};
				memcpy(&keycode, &buf[LEN_HEADER], ph.ExtraDataLen);

				DWORD dwRet = m_pMain->m_pMobileKeyProcessor->GetStatus();
				if(dwRet == ACSERVER_ERROR_NONE)
				{
					dwRet = m_pMain->m_pMobileKeyProcessor->MobileKeyDiscard(keycode);
				}
				
				ph.Param2 = (int)dwRet;		
				ph.ExtraDataLen = 0;
				ph.ExtraCheckSum = 0;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				m_pMain->m_pClientPool->SendPacketToClient(this, ph);						
				
			}
			break;
		case CMD_MOBILEKEY_AUTORENEW_SEARCH:	//모바일키 갱신대상 목록 조회 
			{
				PK_MKEY_AUTORENEW_SEARCH mkey_autorenew_search;
				memset(&mkey_autorenew_search, 0x00, sizeof(mkey_autorenew_search));
				memcpy(&mkey_autorenew_search, &buf[LEN_HEADER], ph.ExtraDataLen);				
				
				m_pMain->m_pMobileKeyProcessor->GetAutoRenewList(ph.ClientID, mkey_autorenew_search);
			}
			break;
		case CMD_MOBILEKEY_AUTORENEW_SET:		//모바일키 자동 갱신 설정
			{
				PK_MKEY_UPDATELIST mkey_updatelist;
				memset(&mkey_updatelist, 0x00, sizeof(PK_MKEY_UPDATELIST));
				memcpy(&mkey_updatelist, &buf[LEN_HEADER], ph.ExtraDataLen);

				if(ph.Param2 == 0)	//최초라면
				{
					m_pMain->m_pMobileKeyProcessor->m_strAutoUpdateList += "[";
				}
				else
				{
					m_pMain->m_pMobileKeyProcessor->m_strAutoUpdateList += ",";
				}
				
				char keyno[18 + 1] = {0,};
				char autorenew[2 + 1] = {0,};
				memcpy(&keyno, &mkey_updatelist.keyno, sizeof(mkey_updatelist.keyno));
				memcpy(&autorenew, &mkey_updatelist.autorenew, sizeof(mkey_updatelist.autorenew));
				
				char sTemp[1024] = {0,};
				sprintf(sTemp, "{\"keyno\":\"%s\",\"autorenew\":\"%s\"}", keyno, autorenew);
				m_pMain->m_pMobileKeyProcessor->m_strAutoUpdateList += sTemp;
				
				if(ph.Param2 + 1 == ph.Param1)	//마지막이라면
				{
					m_pMain->m_pMobileKeyProcessor->m_strAutoUpdateList += "]";
					DWORD dwRet = m_pMain->m_pMobileKeyProcessor->AutoUpdateSet(m_pMain->m_pMobileKeyProcessor->m_strAutoUpdateList);
					m_pMain->m_pMobileKeyProcessor->m_strAutoUpdateList = "";

					ph.Param2 = (int)dwRet;		
					ph.ExtraDataLen = 0;
					ph.ExtraCheckSum = 0;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					m_pMain->m_pClientPool->SendPacketToClient(this, ph);					
				}
			}
			break;
		case CMD_MOBILEKEY_MANUAL_RENEWAL:
			{
				PK_MKEY_MANUAL_UPDATE mkey_manual_update;
				memset(&mkey_manual_update, 0x00, sizeof(PK_MKEY_MANUAL_UPDATE));
				memcpy(&mkey_manual_update, &buf[LEN_HEADER], ph.ExtraDataLen);

				DWORD dwRet = m_pMain->m_pMobileKeyProcessor->ManualRenewal(mkey_manual_update);
				ph.Param2 = (int)dwRet;		
				ph.ExtraDataLen = 0;
				ph.ExtraCheckSum = 0;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				m_pMain->m_pClientPool->SendPacketToClient(this, ph);					
			}
			break;
		case CMD_MOBILEKEY_NOWISSUE:	//모바일키 발급(일괄발급때 사용함)
			{
				SEND_MOBILEKEY_TO_USER_INFO stSendMobileKeyUserInfo;
				memset(&stSendMobileKeyUserInfo, 0x00, sizeof(SEND_MOBILEKEY_TO_USER_INFO));
				memcpy(&stSendMobileKeyUserInfo, &buf[LEN_HEADER], ph.ExtraDataLen);

				USER_DATA *pUserData = m_pMain->m_pUser->GetUserWithID( atoi(stSendMobileKeyUserInfo.szUserid) );				
				DWORD dwRet = m_pMain->m_pMobileKeyProcessor->SendMobileKeyToUser(pUserData, &stSendMobileKeyUserInfo);

				ph.Param2 = (int)dwRet;
				ph.ExtraDataLen = 0;
				ph.ExtraCheckSum = 0;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
				m_pMain->m_pClientPool->SendPacketToClient(this, ph);
			}
			break;
		case CMD_MOBILEKEY_ISSUE_LOG:	//모바일키 발급이력 조회
			{
				char sUUID[SIZE_UUID*2 + 1] = {0,};
				memcpy(&sUUID, &buf[LEN_HEADER], ph.ExtraDataLen);
				
				int nLogCount = 0;
				PK_MKEY_ISSUELOG *imkeyIssueLog = NULL;
				//memset(&imkeyIssueLog, 0x00, sizeof(PK_MKEY_ISSUELOG));
				imkeyIssueLog = m_pMain->m_pMobileKeyProcessor->GetIssueLog(sUUID, imkeyIssueLog, &nLogCount);
				//if(nLogCount > 0)
				{
					ph.Param1 = nLogCount;	//로그 갯수 저장			
					
					ph.ExtraDataLen = sizeof(PK_MKEY_ISSUELOG) * nLogCount;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&imkeyIssueLog[0], ph.ExtraDataLen);
					m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&imkeyIssueLog[0]);

					if(nLogCount > 0)
						delete[] imkeyIssueLog;
				}
			}
			break;
		case CMD_MOBILEKEY_MANUAL_SYNC:	//모바일키 수동 동기화
			{
				char sUUID[SIZE_UUID*2 + 1] = {0,};
				memcpy(&sUUID, &buf[LEN_HEADER], ph.ExtraDataLen);

				PK_MKEY_MANUAL_UPDATE imkeyInfo;
				memset(&imkeyInfo, 0x00, sizeof(PK_MKEY_MANUAL_UPDATE));
				DWORD dwRet = m_pMain->m_pMobileKeyProcessor->CompareSynch(sUUID, &imkeyInfo);

				if(dwRet == 40 || dwRet == 406)
				{
					CString strQuery;
					strQuery.Format("where L_UID = %d", ph.Param1);
					theApp.udbMain.dbRecordDelete("iUserMobileKey", strQuery);
					m_pMain->ChangeUserInfo(JOB_PROC_MODIFY, ph.Param1, NULL, NULL);
					CString strMBmsg; 
					strMBmsg.Format("[MobileKey] User Delete !! [Result %d]", dwRet);
					message_output(strMBmsg);
					//BroadcastClientModify(m_pMain, JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY, ph.Param1, 0, 0);				
				}
				//================================================
				// 모바일 동기화 시 사용자 삭제되는 현상 예외처리 
				// 180424 otk
				//================================================
				else if(dwRet == 508)
				{
					message_output("[MobileKey] User Delete !! [Result 503]");
				}
				//================================================
				if( strlen( (char*)imkeyInfo.keyno) > 0)
				{
					USER_DATA *pUserData = m_pMain->m_pUser->GetUserWithID(ph.Param1);
					if(pUserData != NULL)
					{
						imkeyInfo.uid = ph.Param1;
						BOOL bModify = FALSE;
						CString strPeriod, strPeriod2;

						if( memcmp(&pUserData->UserInfo.ImkeyInfo.KeyNo, &imkeyInfo.keyno, 18) != 0)
						{
							memcpy(&pUserData->UserInfo.ImkeyInfo.KeyNo, &imkeyInfo.keyno, 18);
							bModify = true;
						}
						
						//strPeriod = pUserData->UserInfo.ImkeyInfo.Period;
						//if( memcmp(strPeriod.Mid(0, 12), imkeyInfo.bvaliddt, 12) != 0 )
						//{
							memcpy(&pUserData->UserInfo.ImkeyInfo.Period[0], &imkeyInfo.bvaliddt, 12);		
							//bModify = true;
						//}
						//if( memcmp(strPeriod.Mid(12, 12), imkeyInfo.evaliddt, 12) != 0 )
						//{							
							memcpy(&pUserData->UserInfo.ImkeyInfo.Period[12], &imkeyInfo.evaliddt, 12);
							//bModify = true;
						//}
						
						
						if(bModify)
						{							
							if(m_pMain->UpdateImkeyInfo(imkeyInfo.uid, pUserData->UserInfo.ImkeyInfo.KeyNo, pUserData->UserInfo.ImkeyInfo.Period) != RSP_OK)
							{
								message_output("CMainFrame() - UpdateImkeyInfo Update Fail!");
							}
						}
					}
				}				

				ph.ExtraDataLen = sizeof(PK_MKEY_MANUAL_UPDATE);
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&imkeyInfo, ph.ExtraDataLen);
				m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&imkeyInfo);				
			}
			break;
		case CMD_MOBILEKEY_VALIDATION:
			{
				char keyno[18 + 1] = {0,};
				memcpy(&keyno, &buf[LEN_HEADER], ph.ExtraDataLen);
				DWORD dwRet = m_pMain->m_pMobileKeyProcessor->CheckValidateMobileKey(keyno);				

				ph.Param2 = dwRet;
				ph.ExtraDataLen = 0;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = 0;
				m_pMain->m_pClientPool->SendPacketToClient(this, ph, NULL);
			}
			break;
		case CMD_MOBILEKEY_ADMIN_LOGIN_INFO:
			{
				MOBILE_KEY_SETUP AdminInfo;
				memset(&AdminInfo, 0x00, sizeof(MOBILE_KEY_SETUP));
				m_pMain->m_pMobileKeyProcessor->GetLogonInfo(&AdminInfo);				

				ph.Param3[0] = m_pMain->m_pMobileKeyProcessor->GetStatus();								
				ph.ExtraDataLen = sizeof(MOBILE_KEY_SETUP);
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&AdminInfo, ph.ExtraDataLen);
				m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&AdminInfo);
			}
			break;
		//~Mobile Key
	
		case CMD_DATABASE_CONFIG:
			if(ph.Param3[0] == 0) // 읽기 
			{	
				char		UnisID[129] = {0,} , UnisPW[129] = {0,};
				
				if(ph.Param3[1] == 0) // All
				{
					DATABASE_INFO * dbinfos;
					dbinfos = new DATABASE_INFO[1+ theApp.dbExportInfo.ExportNum +4];
					// Main DB
					memcpy(dbinfos, &theApp.dbMainInfo, sizeof(theApp.dbMainInfo));
					sprintf(dbinfos[0].SiteName , "Main Database Info");	
					// Export DB
					memcpy(&dbinfos[1], theApp.dbExportInfo.info, sizeof(DATABASE_INFO) * theApp.dbExportInfo.ExportNum);
					for (int i=0; i<theApp.dbExportInfo.ExportNum;i++)
					{
						sprintf(dbinfos[i+1].SiteName , "Export Database %d", i + 1);	
					}
					// 	
					int nIdx = 1+ theApp.dbExportInfo.ExportNum;

					DATABASE_INFO dbinfo;				
					memset(&dbinfo, 0, sizeof(DATABASE_INFO));
					sprintf(dbinfo.OdbcName, ODBC_UNIS_ENTER);
					sprintf(dbinfo.SiteName, ODBC_UNIS_ENTER);
					GetPrivateProfileString("Trans Database", "UNIS_Enter_ID", "", dbinfo.LogonID, sizeof(dbinfo.LogonID), theApp.m_szINIPath);
					GetPrivateProfileString("Trans Database", "UNIS_Enter_PW", "", dbinfo.LogonPW, sizeof(dbinfo.LogonPW), theApp.m_szINIPath);						
					memcpy(&dbinfos[nIdx++], &dbinfo, sizeof(dbinfo));
								
					memset(&dbinfo, 0, sizeof(DATABASE_INFO));
					sprintf(dbinfo.OdbcName , ODBC_UNIS_WORK);
					sprintf(dbinfo.SiteName, ODBC_UNIS_WORK);
					GetPrivateProfileString("Trans Database", "UNIS_Work_ID", "", dbinfo.LogonID, sizeof(dbinfo.LogonID), theApp.m_szINIPath);
					GetPrivateProfileString("Trans Database", "UNIS_Work_PW", "", dbinfo.LogonPW, sizeof(dbinfo.LogonPW), theApp.m_szINIPath);						
					memcpy(&dbinfos[nIdx++], &dbinfo, sizeof(dbinfo));		
					
					memset(&dbinfo, 0, sizeof(DATABASE_INFO));
					sprintf(dbinfo.OdbcName, ODBC_UNIS_MEAL);
					sprintf(dbinfo.SiteName, ODBC_UNIS_MEAL);
					GetPrivateProfileString("Trans Database", "UNIS_Meal_ID", "", dbinfo.LogonID, sizeof(dbinfo.LogonID), theApp.m_szINIPath);
					GetPrivateProfileString("Trans Database", "UNIS_Meal_PW", "", dbinfo.LogonPW, sizeof(dbinfo.LogonPW), theApp.m_szINIPath);						
					memcpy(&dbinfos[nIdx++], &dbinfo, sizeof(dbinfo));
									
					memset(&dbinfo, 0, sizeof(DATABASE_INFO));
					sprintf(dbinfo.OdbcName, ODBC_UNIS_TRANS);
					sprintf(dbinfo.SiteName, ODBC_UNIS_TRANS);
					GetPrivateProfileString("Trans Database", "UNIS_Trans_ID", "", dbinfo.LogonID, sizeof(dbinfo.LogonID), theApp.m_szINIPath);
					GetPrivateProfileString("Trans Database", "UNIS_Trans_PW", "", dbinfo.LogonPW, sizeof(dbinfo.LogonPW), theApp.m_szINIPath);
					memcpy(&dbinfos[nIdx++], &dbinfo, sizeof(dbinfo));				
				
					ph.ExtraDataLen = sizeof(DATABASE_INFO) * (1 + theApp.dbExportInfo.ExportNum + 4);
					m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)dbinfos);
				
					delete[] dbinfos;
				}
				else if(ph.Param3[1] == 1) // Main DB
				{
					ph.ExtraDataLen = sizeof(DATABASE_INFO);
					m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&theApp.dbMainInfo);
				}
				else if(ph.Param3[1] == 2) // Export DB
				{					
					ph.ExtraDataLen = sizeof(DATABASE_INFO)* theApp.dbExportInfo.ExportNum;
					m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&theApp.dbExportInfo.info);				
				}
				else if(ph.Param3[1] == 3) // Enter DB
				{	
					DATABASE_INFO dbinfo;				
					memset(&dbinfo, 0, sizeof(DATABASE_INFO));
					sprintf(dbinfo.OdbcName , ODBC_UNIS_ENTER);
					GetPrivateProfileString("Trans Database", "UNIS_Enter_ID", "", dbinfo.LogonID, sizeof(UnisID), theApp.m_szINIPath);
					GetPrivateProfileString("Trans Database", "UNIS_Enter_PW", "", dbinfo.LogonPW, sizeof(UnisPW), theApp.m_szINIPath);
					
					ph.ExtraDataLen = sizeof(DATABASE_INFO);
					m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&dbinfo);
				}
				else if(ph.Param3[1] == 4) // Work DB
				{					
					DATABASE_INFO dbinfo;				
					memset(&dbinfo, 0, sizeof(DATABASE_INFO));
					sprintf(dbinfo.OdbcName , ODBC_UNIS_WORK);
					GetPrivateProfileString("Trans Database", "UNIS_Work_ID", "", dbinfo.LogonID, sizeof(UnisID), theApp.m_szINIPath);
					GetPrivateProfileString("Trans Database", "UNIS_Work_PW", "", dbinfo.LogonPW, sizeof(UnisPW), theApp.m_szINIPath);
					
					ph.ExtraDataLen = sizeof(DATABASE_INFO);
					m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&dbinfo);				
				}
				else if(ph.Param3[1] == 5) // Meal DB
				{					
					DATABASE_INFO dbinfo;				
					memset(&dbinfo, 0, sizeof(DATABASE_INFO));
					sprintf(dbinfo.OdbcName, ODBC_UNIS_MEAL);
					GetPrivateProfileString("Trans Database", "UNIS_Meal_ID", "", dbinfo.LogonID, sizeof(UnisID), theApp.m_szINIPath);
					GetPrivateProfileString("Trans Database", "UNIS_Meal_PW", "", dbinfo.LogonPW, sizeof(UnisPW), theApp.m_szINIPath);
					
					ph.ExtraDataLen = sizeof(DATABASE_INFO);
					m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&dbinfo);				
				}
				else if(ph.Param3[1] == 6) // Trans DB
				{			
					DATABASE_INFO dbinfo;				
					memset(&dbinfo, 0, sizeof(DATABASE_INFO));
					sprintf(dbinfo.OdbcName, ODBC_UNIS_TRANS);
					GetPrivateProfileString("Trans Database", "UNIS_Trans_ID", "", dbinfo.LogonID, sizeof(UnisID), theApp.m_szINIPath);
					GetPrivateProfileString("Trans Database", "UNIS_Trans_PW", "", dbinfo.LogonPW, sizeof(UnisPW), theApp.m_szINIPath);
					
					ph.ExtraDataLen = sizeof(DATABASE_INFO);
					m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&dbinfo);				
				}
				
			}
			else if(ph.Param3[0] ==1) // 쓰기
			{	
				int nSize = sizeof(DATABASE_INFO);
				int nCount = ph.ExtraDataLen/nSize;

				for (int i = 0 ; i<nCount; i++)
				{	
					DATABASE_INFO dinfo; memset(&dinfo, 0, sizeof(DATABASE_INFO));
					memcpy(&dinfo, &pOrgBuf[sizeof(PACKET_HEADER) +(nSize*i)], nSize);		
					char szDBName[256];
					sprintf(szDBName, "%s", dinfo.SiteName);
					
					// 메모리쪽도 수정되어야 하지만 서비스 재시작할꺼라서 수정 하지 않음
					// 만약 서비스 재시작하지 않고 DB재접속 할 경우 메모리쪽도 수정되어야 함
					if(dinfo.SiteName == "Main Database Info")
						memcpy(&theApp.dbMainInfo, &pOrgBuf[sizeof(PACKET_HEADER)], nSize); // 서버 적용				
					else if(dinfo.SiteName =="Export Database")
					{
					}
					else if(dinfo.SiteName == ODBC_UNIS_ENTER)
					{

					}
					else if(dinfo.SiteName == ODBC_UNIS_WORK)
					{
						
					}
					else if(dinfo.SiteName == ODBC_UNIS_MEAL)
					{
						
					}
					else if(dinfo.SiteName == ODBC_UNIS_TRANS)
					{
						
					}

					bool bResult = true;
					char	szTemp[256];
					// 
					WritePrivateProfileString(szDBName, "ODBCName", dinfo.OdbcName, theApp.m_szINIPath);
					if(dinfo.IsEncrypt != 0) strcpy(szTemp, "Y");
					else strcpy(szTemp, "N");
					WritePrivateProfileString(szDBName, "IsEncrypt", szTemp, theApp.m_szINIPath);
									
					if(dinfo.IsEncrypt != 0) 
					{
						// 암호문으로 전환하여 저장함
						EncrytoString(szTemp, dinfo.LogonID);
						WritePrivateProfileString(szDBName, "LogonID", szTemp, theApp.m_szINIPath);
						EncrytoString(szTemp, dinfo.LogonPW);
						WritePrivateProfileString(szDBName, "LogonPW", szTemp, theApp.m_szINIPath);
					}
					else
					{
						// 평문은 그대로 저장함
						WritePrivateProfileString(szDBName, "LogonID", dinfo.LogonID, theApp.m_szINIPath);
						WritePrivateProfileString(szDBName, "LogonPW", dinfo.LogonPW, theApp.m_szINIPath);
					}
				}
			
				// 모든 클라이언트에 변경 알림
				//m_pMain->m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
				m_pMain->m_pClientPool->SendToAllClient((BYTE *)pOrgBuf, LEN_HEADER + ph.ExtraDataLen, 0);
			
				// Service Manager로 재시작 요청
				WritePrivateProfileString("WATCH_DOG", "All_Service_Restart", "Y", theApp.m_szINIPath);

				/*
				SC_HANDLE hScm;
				SC_HANDLE hSrv;
				SERVICE_STATUS ss;

				// UDB 서버 서비스 종료
				hScm = OpenSCManager(NULL, NULL, SC_MANAGER_ALL_ACCESS);
				hSrv = OpenService(hScm, "UDBServerService", SERVICE_ALL_ACCESS);
				ControlService(hSrv, SERVICE_CONTROL_STOP, &ss);
				message_output("UDBServer is stoped. !!!");

				//Sleep(100);
				//StartService(hSrv, 0, NULL);
				
				// MainFrame의 오브젝트들을 종료한다.
				::SendMessage(g_MainFrame->m_hWnd, WM_THREAD_REQUEST, NULL, (LPARAM)TM_TERMINATE_PROCESS);
				::SendMessage(g_MainFrame->m_hWnd, WM_CLOSE, NULL, NULL);

				/*
				// UNIS_Server 서비스 종료
				hScm = OpenSCManager(NULL, NULL, SC_MANAGER_ALL_ACCESS);
				hSrv = OpenService(hScm, "UNIS_Server", SERVICE_ALL_ACCESS);
				ControlService(hSrv, SERVICE_CONTROL_STOP, &ss);
				*/

			}	
			break;
		case CMD_SERVICE_CONTROL:
			if(ph.Param3[0] == 0) // Get
			{
				SERVICE_CONTROL_INFO scinfo;
				memset(&scinfo, 0, sizeof(SERVICE_CONTROL_INFO));	
				char szTemp[2];
				GetPrivateProfileString("WATCH_DOG", "UNIS_Server_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UServer_AutoStart = szTemp[0]; //szTemp[0] > 0 ? szTemp[0] : 'Y';
				GetPrivateProfileString("WATCH_DOG", "UNIS_Server_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UServer_SetStop = szTemp[0];
				GetPrivateProfileString("WATCH_DOG", "UNIS_Server_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UServer_Status = szTemp[0];

				GetPrivateProfileString("WATCH_DOG", "UDBServerService_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UDBServer_AutoStart = szTemp[0];
				GetPrivateProfileString("WATCH_DOG", "UDBServerService_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UDBServer_SetStop = szTemp[0];
				GetPrivateProfileString("WATCH_DOG", "UDBServerService_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UDBServer_Status = szTemp[0];

				GetPrivateProfileString("WATCH_DOG", "UNIS_CmdProcess_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.CMDServer_AutoStart = szTemp[0];
				GetPrivateProfileString("WATCH_DOG", "UNIS_CmdProcess_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.CMDServer_SetStop = szTemp[0];
				GetPrivateProfileString("WATCH_DOG", "UNIS_CmdProcess_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.CMDServer_Status = szTemp[0];

				GetPrivateProfileString("WATCH_DOG", "UWorkServer_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UWORKServer_AutoStart= szTemp[0];
				GetPrivateProfileString("WATCH_DOG", "UWorkServer_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UWORKServer_SetStop= szTemp[0];
				GetPrivateProfileString("WATCH_DOG", "UWorkServer_Status", "4", szTemp, sizeof(szTemp), theApp.m_szINIPath);
				scinfo.UWORKServer_Status= szTemp[0];
				
				ph.ExtraDataLen = sizeof(SERVICE_CONTROL_INFO);
				m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)&scinfo);		
			}
			else if(ph.Param3[0]==1) // Set
			{
				SERVICE_CONTROL_INFO scinfo;										
				memcpy(&scinfo, &pOrgBuf[sizeof(PACKET_HEADER)], sizeof(SERVICE_CONTROL_INFO));

				char szTemp[2];
				sprintf(szTemp, "%c",scinfo.UServer_AutoStart );
				WritePrivateProfileString("WATCH_DOG", "UNIS_Server_AutoStart", szTemp, theApp.m_szINIPath);
				sprintf(szTemp, "%c",scinfo.UDBServer_AutoStart );
				WritePrivateProfileString("WATCH_DOG", "UDBServerService_AutoStart", szTemp, theApp.m_szINIPath);
				sprintf(szTemp, "%c",scinfo.CMDServer_AutoStart );
				WritePrivateProfileString("WATCH_DOG", "UNIS_CmdProcess_AutoStart", szTemp, theApp.m_szINIPath);
				sprintf(szTemp, "%c",scinfo.UWORKServer_AutoStart );
				WritePrivateProfileString("WATCH_DOG", "UWorkServer_AutoStart", szTemp, theApp.m_szINIPath);

				sprintf(szTemp, "%c",scinfo.UServer_SetStop );
				WritePrivateProfileString("WATCH_DOG", "UNIS_Server_SetStop", szTemp, theApp.m_szINIPath);
				//WritePrivateProfileString("WATCH_DOG", "UNIS_Server_Status", scinfo.Status, theApp.m_szINIPath);
				sprintf(szTemp, "%c",scinfo.UDBServer_SetStop );
				WritePrivateProfileString("WATCH_DOG", "UDBServerService_SetStop", szTemp, theApp.m_szINIPath);
				//WritePrivateProfileString("WATCH_DOG", "UDBServerService_Status", scinfo.Status, theApp.m_szINIPath);
				sprintf(szTemp, "%c",scinfo.CMDServer_SetStop );
				WritePrivateProfileString("WATCH_DOG", "UNIS_CmdProcess_SetStop", szTemp, theApp.m_szINIPath);
				//WritePrivateProfileString("WATCH_DOG", "UNIS_CmdProcess_Status", scinfo.Status, theApp.m_szINIPath);
				sprintf(szTemp, "%c",scinfo.UWORKServer_SetStop );
				WritePrivateProfileString("WATCH_DOG", "UWorkServer_SetStop", szTemp, theApp.m_szINIPath);
				//WritePrivateProfileString("WATCH_DOG", "UWorkServer_Status", scinfo.Status, theApp.m_szINIPath);
			}
			break;
#if 1	//황덕하(20160408): 서버얼굴인증
		case CMD_REQUEST_AUTH_FACE:
			{
				MATCH_INFO * mi;
				mi = (MATCH_INFO*) malloc(sizeof(MATCH_INFO));
				memset(mi, 0, sizeof(MATCH_INFO));							
				memcpy(mi, &buf[LEN_HEADER], sizeof(MATCH_INFO));

				mi->bProgress = 0;	//미처리 상태로 변경
				g_AuthList.AddTail(mi);
				SetEvent(m_pMain->m_hAuthEvent);				
			}
			break;
#endif
		case CMD_REQUEST_DUPLICATE_FACE: // 중복된 얼굴 검사
			{
				if(ph.Param1 == 0) // 얼굴 중복 체크 요청
				{
					MATCH_INFO * mi;					
					mi = (MATCH_INFO*) malloc(sizeof(MATCH_INFO));
					memset(mi, 0, sizeof(MATCH_INFO));
										
					memset(mi->AuthData, 0, ph.ExtraDataLen);					
					memcpy(mi->AuthData, &buf[LEN_HEADER+4], ph.ExtraDataLen);
					mi->AuthDataLength = ph.ExtraDataLen;
					mi->bMatchingType = MATCHING_TYPE_FACE_1_TO_N;
					mi->TerminalID = -1000;// 중복 인증 체크 Flag
					mi->CID = ph.ClientID;

					CClientSocket *pFaceSocket = m_pMain->m_pClientPool->FindClientType(IDX_FACESERVER);
					ph.Command = CMD_REQUEST_DUPLICATE_FACE;
					//ph.ClientID = pFaceSocket->m_ClientID;					
					ph.ExtraDataLen = sizeof(MATCH_INFO);
					ph.ExtraCheckSum = GetExtraCheckSum((BYTE *)mi, ph.ExtraDataLen);
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
					
					BYTE tmpacket[LEN_HEADER + sizeof(MATCH_INFO)] = {0,};
					//memcpy(&tmpacket, (BYTE*)&ph, LEN_HEADER);
					memcpy(&tmpacket, &ph, LEN_HEADER);
					memcpy(&tmpacket[LEN_HEADER], mi, sizeof(MATCH_INFO));
					m_pMain->m_pClientPool->SendDataToClient(pFaceSocket, tmpacket, LEN_HEADER + sizeof(MATCH_INFO));
					
					free(mi);
					mi = NULL;
				}
				else if(ph.Param1 == 1) // 응답
				{					
					m_pMain->m_pClientPool->BypassToClient(ph.ClientID, (BYTE*)pOrgBuf, nOrgLen);
				}
			}
			break;

#ifdef _CMD_PROCESS //bypass 하기도 함.
		case CMD_SEND_USER3:
		case CMD_SEND_USER3_FACE:
			{
				if(m_nType == 1)	//2015-12-10	황덕하: CmdProcess 이라면... 
				{
					CTerminalSocket *pSocket = m_pMain->m_pTerminalPool->FindWithID(ph.TerminalID);
					if(pSocket)
					{
						#ifdef _DEBUG
							PACKET_HEADER tph; memcpy(&tph, pOrgBuf, 32);
							//BYTE temp[9999]; memset(temp, 0, sizeof(temp));
							//memcpy(temp, &pOrgBuf[32], nOrgLen-32);
							char t[1024]={0,};
 							if(tph.Param3[0] == 1)
							{
								//sprintf(t, "User Add,%d,%d", tph.TerminalID, tph.Param1, );
								//message_output(t);
								
//								PK_USER_INFO UserInfo; memcpy(&UserInfo, &pOrgBuf[BLOCKHEADSIZE], sizeof(UserInfo));							
// 								sprintf(t, "Commandprocess, TID:%d, UID:%d, AccGroup:%s",tph.TerminalID, UserInfo.UserID, UserInfo.AccessGroup );
// 								message_output(t);

// 								if(memcmp(UserInfo.AccessGroup, "W001", 4) != 0)
// 								{
// 									int a = 0;
// 								}

								if(ph.Command == CMD_SEND_USER3)
									ProcessExtraData(&pOrgBuf[BLOCKHEADSIZE+sizeof(PK_USER_INFO)], tph.ExtraDataLen, tph.Param1);
								else if(ph.Command == CMD_SEND_USER3_FACE)
									ProcessExtraData(&pOrgBuf[BLOCKHEADSIZE], tph.ExtraDataLen);
							}
							if(tph.Param3[0] == 2)
							{
								//sprintf(t, "사용자 삭제(%d): %d", tph.TerminalID, (int)tph.ExtraDataLen);
								//message_output(t);
							}
						#endif
						m_pMain->m_pTerminalPool->SendDataToTerminal(pSocket, pOrgBuf, nOrgLen);
						pSocket->m_cntCommandDown++;
						break;
					}
				}
			}		
#endif //_CMD_PROCESS
		case CMD_SEND_FW:
		case CMD_SEND_USER:
		case CMD_REQUEST_CARDNUMBER:
		case CMD_WORKING_TIME: // Set Working Time for PeopleCount
		default:
		{
			m_pMain->m_pTerminalPool->BypassToTerminal(ph.TerminalID, pOrgBuf, nOrgLen);
			break;
		}
	}

	return nLen;

}

// added by kks
BOOL CClientSocket::SaveReceiveAccessLogData(PACKET_HEADER ph, BYTE *extData, long extLen)
{
	LOG_PROPERTY lp;
	memcpy(&lp, ph.Param3, sizeof(LOG_PROPERTY));

	if(m_pMain->SaveTerminalAccessLog(ph.TerminalID, extData, 1, JOB_PROC_UPLOAD, ph.Param1, lp, NULL) == 1)
	{
		return TRUE; // 저장 성공
	}
	return FALSE;
}

//2007.05.30 added by jaewoo,lee
BOOL CClientSocket::ParsingReceiveAccessLogData_USB(BYTE *recvData, int recvLen)
{
	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
	memcpy(&ph, recvData, LEN_HEADER);
	int i = 0;
	LOG_PROPERTY lp;
	lp.creator = '1'; // 단말인증
	lp.savetype = '3'; // USB 업로드
	lp.viatemp = '0'; // UNIS_Temp 안거침
	lp.actadmin = '1'; // 관리자 개입있음

	if(ph.Command == 0xD6)
	{
		if(m_pMain->SaveTerminalAccessLog(ph.TerminalID, &recvData[LEN_HEADER], ph.Param2, JOB_PROC_UPLOAD, ph.Param3[3], lp, NULL) == ph.Param2)
		{
			return TRUE;
		}
	}

	return FALSE;
}
BYTE* CClientSocket::FindPictureFromLocalDisk(PICTURE_INFO* pi)
{
	CString strPicName, strIdxName, strFullName;
	strPicName.Format("%04d%02d%02d%02d%02d%02d-%08d-%08d", 
		pi->ti.year, pi->ti.mon, pi->ti.day,
		pi->ti.hour, pi->ti.min, pi->ti.sec,
		pi->TerminalID, pi->UserID);
	strIdxName = strPicName.Left(10);
	
	strFullName.Format("%s\\%s\\%s.idx", theApp.m_sc.PicturePath, strPicName.Left(8), strIdxName);

	FILE* DatPtr = NULL;
	FILE* IdxPtr = fopen(strFullName, "r+b");
	if(IdxPtr == NULL) return FALSE;

	PICTURE_INDEX pidx; memset(&pidx, 0, sizeof(PICTURE_INDEX));

	fseek(IdxPtr, 0, SEEK_END);
	int FileSize = ftell(IdxPtr);
	if(FileSize < sizeof(PICTURE_INDEX))
	{
		if(IdxPtr) fclose(IdxPtr);
		return NULL;
	}
	fseek(IdxPtr, 4, SEEK_SET);
	for(int i = 0; i < (FileSize-4)/sizeof(PICTURE_INDEX); i ++)
	{
		PICTURE_INDEX idx;
		fread(&idx, 1, sizeof(PICTURE_INDEX), IdxPtr);
		if(strncmp(idx.szPicName, strPicName, 32) == 0)
		{
			memcpy(&pidx, &idx, sizeof(PICTURE_INDEX));
			break;
		}
	}

	strFullName.Replace(".idx", ".dat");

	if(pidx.PicSize)
	{
		DatPtr = fopen(strFullName, "r+b");
		if(DatPtr == NULL)
		{
			if(IdxPtr) 
			{
				fclose(IdxPtr);
				return NULL;
			}

		}
		fseek(DatPtr, pidx.Position, SEEK_SET);
		PICTURE_HEADER ph; memset(&ph, 0, sizeof(PICTURE_HEADER));
		BYTE* pPicData = NULL;
		fread(&ph, 1, sizeof(PICTURE_HEADER), DatPtr);
		pPicData = (BYTE*) malloc(ph.Size + sizeof(PICTURE_HEADER));
		fread(&pPicData[sizeof(PICTURE_HEADER)], 1, ph.Size, DatPtr);
		memcpy(pPicData, &ph, sizeof(PICTURE_HEADER));
		if(IdxPtr) fclose(IdxPtr);
		if(DatPtr) fclose(DatPtr);
		return pPicData;
	}

	if(IdxPtr) fclose(IdxPtr);
	if(DatPtr) fclose(DatPtr);
	return NULL;
}

BOOL CClientSocket::ResponseMovieToManager(BYTE* pData, long DataLen)
{
	CString strMsg;
	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
	memcpy(&ph, pData, sizeof(PACKET_HEADER));
	MV_EVENT_INFO	mvEvent; memset(&mvEvent, 0, sizeof(MV_EVENT_INFO));

	// 파일이 로컬 디스크에 존재한다.
	int idxChannel = ph.Param3[2]; // ChannelID = 0, 1, 2, 3 // 파일명은 채널 1부터 시작한다.

	if(ph.Param3[0] == 0x01)
	{
		// Get Avi file
		if(ph.Param1 == 0)
		{
			// Start
			CString strDate;
			CString strMovieName;
			CString strMoviePath;

			memset(&m_mvChannel[idxChannel], 0, sizeof(MV_CHANNEL_INFO));
			memcpy(&mvEvent, &pData[sizeof(PACKET_HEADER)], ph.ExtraDataLen);
			strDate.Format("%04d%02d%02d", mvEvent.TimeInfo.year, mvEvent.TimeInfo.mon, mvEvent.TimeInfo.day);
			strMovieName.Format("%04d%02d%02d-%02d%02d%02d-%08d-%08d-%d.avi", 
			mvEvent.TimeInfo.year, mvEvent.TimeInfo.mon, mvEvent.TimeInfo.day,
			mvEvent.TimeInfo.hour, mvEvent.TimeInfo.min, mvEvent.TimeInfo.sec,
			mvEvent.TerminalID, mvEvent.UserID, idxChannel+1);

			strMoviePath.Format("%s\\%s\\%s", theApp.m_sc.RecordingPath, strDate, strMovieName);
			sprintf(m_mvChannel[idxChannel].szPath, "%s", strMoviePath);

			
			FILE* fp = fopen(strMoviePath.GetBuffer(0), "rb");
			if(fp)
			{
#ifdef _DEBUG // write debug log
				strMsg.Format("[메니저요청] %s 전송시작", strMovieName); message_output(strMsg.GetBuffer(0));
#endif
				fseek(fp, 0, SEEK_END);
				m_mvChannel[idxChannel].nFileSize = ftell(fp);
				fseek(fp, 0, SEEK_SET);
				if(m_mvChannel[idxChannel].nFileSize > 0)
				{
					if(m_mvChannel[idxChannel].nFileSize % 4096 == 0)
						m_mvChannel[idxChannel].nTotalBlock = m_mvChannel[idxChannel].nFileSize / 4096;
					else
						m_mvChannel[idxChannel].nTotalBlock = (m_mvChannel[idxChannel].nFileSize / 4096) + 1;
				}
				fclose(fp);
			}
			else
			{
#ifdef _DEBUG // write debug log
				strMsg.Format("[메니저요청] %s 파일 없음", strMoviePath); message_output(strMsg);
#endif
				memset(&m_mvChannel[idxChannel], 0, sizeof(MV_CHANNEL_INFO));
				return FALSE;
			}

		}

		FILE* fp = fopen(m_mvChannel[idxChannel].szPath, "rb");
		if(fp)
		{
			if(m_mvChannel[idxChannel].nFileSize > 0)
			{
	
				char Data[4096]={0,};
				int offset = m_mvChannel[idxChannel].nCurrentBlock * 4096;
				int blockLen = m_mvChannel[idxChannel].nFileSize - offset;
				if(blockLen > 4096) blockLen = 4096;
				fseek(fp, offset, SEEK_SET);
				if(fread(Data, 1, blockLen, fp))
				{
					ph.Param1 = m_mvChannel[idxChannel].nTotalBlock; 
					ph.Param2 = m_mvChannel[idxChannel].nCurrentBlock++;
					ph.Param3[2] = (BYTE)idxChannel;
					ph.ExtraDataLen = blockLen;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)Data, blockLen);
					
					m_pMain->m_pClientPool->SendPacketToClient(this, ph, (BYTE*)Data);

					if(m_mvChannel[idxChannel].nTotalBlock == m_mvChannel[idxChannel].nCurrentBlock)
					{
						// 마지막 블럭
						memset(&m_mvChannel[idxChannel], 0, sizeof(MV_CHANNEL_INFO));
#ifdef _DEBUG // write debug log						
						strMsg.Format("[메니저요청] %s 전송완료", m_mvChannel[idxChannel].szPath); message_output(strMsg);
#endif

					}
				}
			}
			fclose(fp);
		}
		else
		{
			ph.Param3[2] = (BYTE)idxChannel;
			ph.ExtraDataLen = 0;
			memcpy(ph.ErrorCode, "3001", LEN_ERRORCODE);
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = 0;
			m_pMain->m_pClientPool->SendPacketToClient(this, ph);

			memset(&m_mvChannel[idxChannel], 0, sizeof(MV_CHANNEL_INFO));
			strMsg.Format("[메니저요청] %s 파일 전송중 오류", m_mvChannel[idxChannel].szPath); message_output(strMsg);
		}
	}

	return TRUE;
}

#ifdef _NVR
void CClientSocket::ProcessPendingRead_NVR(SOCKET hSocket, BYTE *pRecvData, long nRecvLen)
{
	if(hSocket == INVALID_SOCKET) return;
	if(NULL == pRecvData) return;
	if(0 == nRecvLen) return;

	RcvDataProcess_NVR(hSocket, pRecvData, nRecvLen);
}


long CClientSocket::RcvDataProcess_NVR(SOCKET hSocket, BYTE *pOrgBuf, long nOrgLen)
{
	if(nOrgLen < LEN_HEADER) return -1;
	
	/*********************************** 전문형식 ********************************************/
	/*																				         */
	/*	1Byte	1Byte	 2Byte	  4Byte	   4Byte	4Byte	 8Byte     4Byte	    4Byte    */
	/*  -------------------------------------------------------------------------------------*/
	/*	 !	   Command	  CID	   TID     Param1	Param2	 Param3   ErrorCode	  ExtraData  */
	/*																			             */
	/*****************************************************************************************/

	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
	memcpy(&ph, pOrgBuf, LEN_HEADER);

	BYTE	buf[MAX_SOCKETBUFSIZE];
	long	nLen=0;
	if(ph.Start == '#')
	{
		if(ph.ExtraDataLen > 0) // 암호화 풀어서 처리하자
		{
			BYTE tempBuff[MAX_SOCKETBUFSIZE];
			memcpy(tempBuff, pOrgBuf, nOrgLen);
			int idx = LEN_HEADER;
			int cryptoCount = ph.ExtraDataLen / 16;

			for(int i=0; i<cryptoCount; i++)
			{
				SeedDecrypt(&tempBuff[idx], theApp.pdwRoundKey);
				idx+= 16;
			}
			ph.Start = START_MARK; // 일반 전문으로 전환
			memcpy(&ph.ExtraDataLen, &tempBuff[LEN_HEADER], 2);
			memcpy(&buf[nLen], &ph, LEN_HEADER); nLen += LEN_HEADER;
			memcpy(&buf[nLen], &tempBuff[LEN_HEADER+4], ph.ExtraDataLen); nLen += ph.ExtraDataLen;
		}
		else // 헤드부만 전송(일반 전문으로 전환)
		{
			ph.Start = START_MARK;
			memcpy(buf, &ph, LEN_HEADER);
			nLen = LEN_HEADER;
		}
	}
	else
	{
		memcpy(buf, pOrgBuf, nOrgLen);
		nLen = nOrgLen;
	}

	//m_pMain->ParsingPacket(Header, buf, LEN_HEADER);

	switch( buf[1] ) // Command
	{
	case 0xA1:	// 드라이브 찾아서 갯수 구하기
		{			
			//BYTE extData[SOCKET_BUFFSIZE];
			//memcpy(&extData, &buf[LEN_HEADER], ph.ExtraDataLen);
			m_pMain->m_pClientPool->SendPacketToClientWithID(ph.ClientID, ph, &buf[LEN_HEADER]);						
		}
		break;
	case 0xA3:
		{
			m_pMain->m_pClientPool->SendPacketToClientWithID(ph.ClientID, ph, &pOrgBuf[LEN_HEADER]);						
		}
		break;
	case 0xA4:
		{
			m_pMain->m_pClientPool->SendPacketToClientWithID(ph.ClientID, ph, NULL);			
		}
		break;
	case 0xA5:
		{
			BYTE extData[SOCKET_BUFFSIZE];
			int nIdx = 0;
			memcpy(&extData[nIdx], &buf[LEN_HEADER], sizeof(SYSTEMTIME)*2);
			m_pMain->m_pClientPool->SendPacketToClientWithID(ph.ClientID, ph, extData);	
		}
		break;
	case 0xA7:		//모든 클라이언트에게 라이센스 상태 전송
		{
			OutputDebugString("License Result Receive\n");
			m_pMain->m_pClientPool->SendToAllClient((BYTE *)pOrgBuf, LEN_HEADER + ph.ExtraDataLen, 0);
		}
		break;
	case CMD_NOTIFY_TO_CLIENT:
		{
			m_pMain->m_pClientPool->SendToAllClient((BYTE *)&ph, LEN_HEADER, 0);
		}
		break;
	case CMD_REQUEST_DEVICE_DISCOVERY:
		{			
			m_pMain->m_pClientPool->SendPacketToClientWithID(ph.ClientID, ph, &buf[LEN_HEADER]);
		}
		break;
	}

	return nLen;
}
#endif	//_NVR
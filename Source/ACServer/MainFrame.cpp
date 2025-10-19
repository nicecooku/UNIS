// MainFrame.cpp : implementation file
// Copyright 2002. 08. 10

#include "stdafx.h"
#include "../../Inc/WSEAPI.h"
#include <afxmt.h>
#include "ACServer.h"
#include "../../Inc/UCBioAPI.h"
#include "../../Inc/UCBioAPI_FastSearch.h"
#include "../common/UDBClient/UDBClient.h"
#include "MainFrame.h"
#include "NTServiceThread.h"
#include "WorkerThread.h"
#include "MsgOutThread.h"
#include "AuthThread.h"
#include "CmdDownThread.h"
#include <list>
#include "RFID.h"
#include "User.h"
#include "Terminal.h"
#include "AccessCtrl.h"
#include "AccessGroupShift.h"
#include "Branch.h"
#include "TerminalSocket.h"
#include "TerminalSocketPool.h"
#include "ClientSocket.h"
#include "ClientSocketPool.h"
#include "Util.h"
#include "NTService.h"
#include "MemoryPool.h"
#include "ExportData.h"
#include <sql.h>
#include <sqlext.h>
#include "OdbcObject.h"
#include <AfxInet.h>
#include "ConvertString.h"
#include "TransThread.h"
#include "TempLogThread.h"
#include "MailThread.h"
#include "CheckThread.h"

#ifdef _NVR
#include "../common/nvr/UnionDbApi.h"
#endif //_NVR

#include "../Common/UCSocketClient/UCSocketClientType.h"

//Mobile Key 
#include "MobileKeyProcessor.h"
#include "MobileKeySyncThread.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/*
WSEAPI_ServerStart_PTR	pWSEAPI_ServerStart;
WSEAPI_ServerStop_PTR	pWSEAPI_ServerStop;
WSEAPI_SendData_PTR		pWSEAPI_SendData;
WSEAPI_CloseSocket_PTR	pWSEAPI_CloseSocket;
*/
#ifdef _DEBUG
	#define TIME_NVR_LICENSE_CHECK			5000	// 5초
#else
	#define TIME_NVR_LICENSE_CHECK			60000	// 1분
#endif

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// 전역 변수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////

CCheckThread		*g_pCheckThread;
CTransThread		*g_pTransThread;
CTempLogThread		*g_pTempLogThread;
CCustomThread		*g_pCustomThread;
CMailThread			*g_pMailThread;
CMsgOutThread		*g_pMsgOutThread;

//모바일키 동기화용 스레드
CMobileKeySyncThread	*g_pImkeyThread;


CPtrList			g_lstMsgOut;
HANDLE				g_hEventMsgOut;
CPtrList			g_AuthList;			// 인증요청 list
CPtrList			g_LogReqList;		// 인증기록 가져오기에 대한 list
CPtrList			g_ExportList;		// Export Data에 대한 대기 리스트
CMainFrame*			g_MainFrame;
char				g_szInstallPath[MAX_PATH+1];
DBSERVER_INFO		g_DBServerInfo;



///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// External 함수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////


static WSEAPI_RETURN CALLBACK WSEAPINotifyCallbackForTerminal (DWORD Message, DWORD hSocket, LPVOID pRcvBuf, DWORD nRcvLen)
{
	CTerminalSocket* pObject = NULL;
	
	switch(Message)
	{
	case CS_ACCEPT:
		g_MainFrame->m_pTerminalPool->Add(hSocket);
		break;
	case CS_CONNECT:
		break;
	case CS_READ:
		//pObject = g_MainFrame->m_pTerminalPool->Find(hSocket);
#ifdef _MULTI_THREAD
	{
		PACKET_DATA_PTR pPacketData = new PACKET_DATA;
		pPacketData->hSocket = hSocket;
		pPacketData->pData = new BYTE[nRcvLen];
		pPacketData->DataLen = nRcvLen;
		memcpy(pPacketData->pData, pRcvBuf, nRcvLen);

		g_MainFrame->m_pTerminalPool->m_PacketData.Add(pPacketData);
		SetEvent(g_MainFrame->m_pTerminalPool->m_hThreadEvent);
		/*
		if(pObject) 
		{
			PACKET_DATA_PTR pPacketData = new PACKET_DATA;
			pPacketData->hSocket = hSocket;
			pPacketData->pData = new BYTE[nRcvLen];
			pPacketData->DataLen = nRcvLen;
			memcpy(pPacketData->pData, pRcvBuf, nRcvLen);
			pObject->m_PacketData.Add(pPacketData);
			SetEvent(pObject->m_hThreadEvent);
		}
		*/
#else
		if(pObject) pObject->ProcessPendingRead((SOCKET)hSocket, (BYTE*)pRcvBuf, (long)nRcvLen);
#endif
		break;
	}
	case CS_CLOSE:
		pObject = g_MainFrame->m_pTerminalPool->Find(hSocket);
		
		if(pObject)
		{
			if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "Terminal Disconnect by CS_CLOSE", (long)pObject, hSocket);
			g_MainFrame->TerminalDisconnectProc(pObject);
			pObject->RemoveData();
			g_MainFrame->m_pTerminalPool->DeleteObject(pObject);
		}
		break;
	case LS_CLOSE: // 서버(Listen) 소켓 Closed
		message_output("Terminal Server Socket is closed by WSEngine.dll");

		g_MainFrame->m_fTerminalServer = FALSE;
		break;
	}
	return 0;
}


static WSEAPI_RETURN CALLBACK WSEAPINotifyCallbackForClient (DWORD Message, DWORD hSocket, LPVOID pRcvBuf, DWORD nRcvLen)
{
	CClientSocket* pObject = NULL;
	
	switch(Message)
	{
	case CS_ACCEPT:
		g_MainFrame->m_pClientPool->Add(hSocket);
		break;
	case CS_CONNECT:
		break;
	case CS_READ:
	{
		//pObject = g_MainFrame->m_pClientPool->Find(hSocket);
#ifdef _MULTI_THREAD
		PACKET_DATA_PTR pPacketData = new PACKET_DATA;
		pPacketData->hSocket = hSocket;
		pPacketData->pData = new BYTE[nRcvLen];
		pPacketData->DataLen = nRcvLen;
		memcpy(pPacketData->pData, pRcvBuf, nRcvLen);
		g_MainFrame->m_pClientPool->m_PacketData.Add(pPacketData);
		//memcpy(pObject->m_RecvBuf, (BYTE*)pRcvBuf, nRcvLen);
		//pObject->m_nRecvBufLen = nRcvLen;
		SetEvent(g_MainFrame->m_pClientPool->m_hThreadEvent);

		/*
		if(pObject) 
		{
			PACKET_DATA_PTR pPacketData = new PACKET_DATA;
			pPacketData->hSocket = hSocket;
			pPacketData->pData = new BYTE[nRcvLen];
			pPacketData->DataLen = nRcvLen;
			memcpy(pPacketData->pData, pRcvBuf, nRcvLen);
			pObject->m_PacketData.Add(pPacketData);
			//memcpy(pObject->m_RecvBuf, (BYTE*)pRcvBuf, nRcvLen);
			//pObject->m_nRecvBufLen = nRcvLen;
			SetEvent(pObject->m_hThreadEvent);
		}
		*/
#else
		if(pObject) pObject->ProcessPendingRead((SOCKET)hSocket, (BYTE*)pRcvBuf, (long)nRcvLen);
#endif

		break;
	}
	case CS_CLOSE:
		// 단말기에서 소켓 종료 알림
		pObject = g_MainFrame->m_pClientPool->Find(hSocket);
		if(pObject) 
		{
			g_MainFrame->m_pClientPool->BroadcastClientLogOFF(pObject->m_ClientID); // Broadcast LOG OFF
			g_MainFrame->m_ClientIDs[pObject->m_ClientID] = 0;
			g_MainFrame->m_pClientPool->Delete(hSocket);
		}
		break;
	case LS_CLOSE: // 서버(Listen) 소켓 Closed
		message_output("Client Server Socket is closed by WSEngine.dll");
		g_MainFrame->m_fClientServer = FALSE;
		break;
	}
	return 0;
}

#ifdef _NVR	//hwang
static WSEAPI_RETURN CALLBACK WSEAPINotifyCallbackForNVR (DWORD Message, DWORD hSocket, LPVOID pRcvBuf, DWORD nRcvLen)
{
	CClientSocket* pObject = NULL;
	
	switch(Message)
	{
	case CS_ACCEPT:
		{
			if(g_MainFrame->m_pNVRSocket)
			{				
				g_MainFrame->m_pNVRSocket->InitializeData();
			}
			else
			{

			}

			g_MainFrame->m_pNVRSocket = new CClientSocket(g_MainFrame);
			g_MainFrame->m_pNVRSocket->m_hSocket = hSocket;
			g_MainFrame->m_pNVRSocket->m_ConnectionStatus = STATUS_CONNECTED;
		}
		break;
	case CS_CONNECT:
		{
		}
		break;
	case CS_READ:
		g_MainFrame->m_pNVRSocket->RcvDataProcess_NVR((SOCKET)hSocket, (BYTE *)pRcvBuf, (long)nRcvLen);		
		break;
	case CS_CLOSE:
		// 단말기에서 소켓 종료 알림
			if(g_MainFrame->m_pNVRSocket)
			{				
				g_MainFrame->m_pNVRSocket->InitializeData();
			}
		break;
	case LS_CLOSE: // 서버(Listen) 소켓 Closed
		message_output("Client Server Socket is closed by WSEngine.dll");
		g_MainFrame->m_fClientServer = FALSE;
		break;
	}
	return 0;
}

#endif	//~hwang


LRESULT CMainFrame::OnServerInitialize(WPARAM wParam, LPARAM lParam)
{
	if(InitializeServer() == true)
	{
		m_fInitializeServer = true;
	}
	else
	{
		DBDisconnect_Main();
	}
	return 0;
}

LRESULT CMainFrame::OnWinSockTerminal(WPARAM wParam, LPARAM lParam)
{
	// wParam (0:Stop, 1:Start)
	if(wParam == SERVER_STOP) TerminalServerStop();
	else TerminalServerStart();
	return 0;
}

#ifdef _NVR
LRESULT CMainFrame::OnNvrEngineMessage(WPARAM wParam, LPARAM lParam)
{
	if(wParam == SERVER_STOP) NVRServerStop();
	else NVRServerStart();
	return 0;
}
#endif //_NVR

LRESULT CMainFrame::OnWinSockClient(WPARAM wParam, LPARAM lParam)
{
	// wParam (0:Stop, 1:Start)
	if(wParam == SERVER_STOP) ClientServerStop();
	else ClientServerStart();
	return 0;
}

LRESULT CMainFrame::OnThreadMessage(WPARAM wParam, LPARAM lParam)
{
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
	char Data[LEN_HEADER+sizeof(PK_LOG_DATA_30)] ={0,};
	PK_LOG_DATA_30	LogData30;
	memset(&LogData30, 0, sizeof PK_LOG_DATA_30);
	MATCH_INFO* pMI;
	/*
	SYSTEMTIME time;
	GetLocalTime(&time);
	*/
	
	switch(lParam)
	{
	case TM_TERMINATE_PROCESS:
		// NT Service 종료시 NT Service 스레드에서 메시지 발생한다.
		DestroyObjects();
		break;
	case TM_VERIFYINFO:
		{
			VERIFY_INFO* vi;
			vi = (VERIFY_INFO*)wParam;
			vi->dwError = GetUserFinger(vi->UserID, &vi->IsWideChar, vi->TextFIR);
			break;
		}
	case TM_SAVEACCESSLOG: // 서버 인증 결과 처리
		pMI = (MATCH_INFO*)wParam;
		LogData30.Device = pMI->Device; // 인증장비(0:Main, 1:더미 리더기)

		//===============================================
		// 얼굴 인증이 없는 단말기를 위한 예외처리 191128 otk
		//===============================================
		bool bFace = false;
		TERMINAL_INFO* pTerminal = m_pTerminal->Find(pMI->TerminalID);
		bFace = pTerminal->AuthProperty.Face;
		//===============================================

		BOOL IsLastAuth = IsLastAuthentication(pMI, bFace);
		
		if(IsLastAuth == FALSE && (pMI->MatchedResult.Result == RESULT_AUTHORIZED || pMI->MatchedResult.Result == RESULT_DURESS) )	//20150806 : hwang: 협박지문일 경우도 포함.
		{
			// 인증 방식의 조합인경우 마지막 인증 방식이거나 인증 경과가 실패인 경우만 저장.
			break;
		}

		// CMD_NOTIFY_CERTIFIED_RESULT_2: // 서버로의 실시간 인증결과 알림에서 개인별 공지사항 전달
		/*
		USER_DATA* pUserData = m_pUser->GetUserWithID(pMI->MatchedResult.UserID);
		if(pUserData)
		{
			int isMessage;

			isMessage = pUserData->UserInfo.IsMessage;

			//if(pMI->MatchedResult.Result == RESULT_AUTHORIZED && isMessage)
			if(isMessage == TRUE && pMI->MatchedResult.UserID != -1) // 2013.07.18 이재우 수정
			{
				PRIVATE_NOTICE_MESSAGE Private; memset(&Private, 0, sizeof(PRIVATE_NOTICE_MESSAGE));
				Private.Length = sizeof(PRIVATE_NOTICE_MESSAGE);
				Private.DisplayTime = 10;
				memcpy(Private.Message, pUserData->UserInfo.Message, SIZE_PRIVATE_MESSAGE);
				
				PACKET_HEADER ph;
				memset(&ph, 0, sizeof(PACKET_HEADER));
				ph.Start = START_MARK;
				ph.Command = CMD_SEND_PRIVATE_NOTICE;
				ph.ClientID = 0;
				ph.TerminalID = pMI->TerminalID;
				
				ph.ExtraDataLen = pUserData->UserInfo.IsMessage ? sizeof(PRIVATE_NOTICE_MESSAGE) : 0;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = 0;
				ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&Private, ph.ExtraDataLen);
				g_MainFrame->m_pTerminalPool->SendPacketToTerminal((CTerminalSocket*)pMI->pTerminalSocket, ph, (BYTE*)&Private);
			}
		}
		*/

		if(pMI->IsSaveLog == 1) break; // 이 경우 단말기에서 0x13으로 인증 결과 전송함.

		//if(IsLastAuthentication(pMI) == TRUE)
		{
			LogData30.MatchingType = pMI->bMatchingType;
			LogData30.Mode = pMI->bMode;
			LogData30.Result = pMI->MatchedResult.Result;
			memcpy(LogData30.RFID, pMI->RFID, SIZE_CARDNUM);
		
			//20150209: hwang
			memcpy(&LogData30.InTotalCount, &pMI->fLatitude, 4);
			memcpy(&LogData30.OutTotalCount, &pMI->fLongitude, 4);

			/*
			LogData30.TimeInfo.year = time.wYear;
			LogData30.TimeInfo.mon = time.wMonth;
			LogData30.TimeInfo.day = time.wDay;
			LogData30.TimeInfo.hour = time.wHour;
			LogData30.TimeInfo.min = time.wMinute;
			LogData30.TimeInfo.sec = time.wSecond;
			*/
			GetNativeTime(pMI->TerminalID, &LogData30.TimeInfo);
			
			if (pMI->IsMealMode)
			{
				LogData30.TimeInfo.dummy = pMI->nMealType;
			}
			
			LogData30.UserID = pMI->MatchedResult.UserID;
			LogData30.MatchedTime = pMI->MatchedResult.MatchedTime;
			LogData30.TemplateCount = pMI->MatchedResult.TemplateCount;
			//서버 인증 결과 저장
			BOOL IsPicture = ph.Param3[4];
			
			LOG_PROPERTY	lp;
			lp.creator = '0'; // 서버인증
			lp.savetype = '0'; // 실시간저장
			lp.viatemp = '0'; // UNIS_Temp 안거침
			lp.actadmin = '0'; // 관리자 개입없음



			if(SaveTerminalAccessLog(pMI->TerminalID, (BYTE*)&LogData30, 1, JOB_PROC_INSERT, IsPicture, lp) != 1)
			{
				// Error 처리 하지 않음 
				// 인증성공 시 DB상태와 관계없이 출입은 해야하므로 에러로그만 남기도 단말기에는 인증성공과 동시에 AuthThread에서 성공 패킷 바로보냄
				message_output("Fail to save Access LOG.!!!(made by Server)");
			}

			
			// MCP040의 서버 인증은 오직 ID or Card 방식만 지원되기 때문에 이곳으로 오지는 않는다.
			if(UseAntipassback(pMI->TerminalID, pMI->PassbackLevel) == TRUE)
			{
				// 안티패스백 사용시 구역 저장
				if(LogData30.Result == 0x00 || LogData30.Result == RESULT_DURESS || LogData30.Result == RESULT_SOFTPASSBACK)
				{
					char logTime[SIZE_DATETIME+1];
					sprintf(logTime, "%04d%02d%02d%02d%02d%02d", 
						LogData30.TimeInfo.year,LogData30.TimeInfo.mon,LogData30.TimeInfo.day,
						LogData30.TimeInfo.hour,LogData30.TimeInfo.min,LogData30.TimeInfo.sec);
					ChangeAnitpassbackStatus(LogData30.UserID, pMI->TerminalID, (CTerminalSocket*)pMI->pTerminalSocket, logTime);
				}
			}
			
			ph.Start = START_MARK;
			ph.Command =	0x13;
			ph.TerminalID = pMI->TerminalID;
			ph.Param1 =	LogData30.UserID;

			ph.Param3[0] = LogData30.Mode;
			ph.Param3[1] = LogData30.MatchingType;
			ph.Param3[2] = LogData30.Result;
			ph.Param3[4] = IsVisitor(LogData30.UserID); // Visitor
			ph.ExtraDataLen = sizeof(PK_LOG_DATA_30);
			ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
			ph.ExtraCheckSum = 0;
			ph.ExtraCheckSum |= GetExtraCheckSum((BYTE*)&LogData30, ph.ExtraDataLen);
			
			memset(Data, 0, sizeof Data);
			memcpy(Data, &ph, LEN_HEADER);
			memcpy(&Data[LEN_HEADER], &LogData30, sizeof(PK_LOG_DATA_30));
			g_MainFrame->m_pClientPool->SendToAllClient((BYTE*)Data, LEN_HEADER+ph.ExtraDataLen, 0);
			
			((CTerminalSocket*)pMI->pTerminalSocket)->SendGetCapturedFingerprintImage(&LogData30);
			((CTerminalSocket*)pMI->pTerminalSocket)->SendGetCapturedFingerprintImage_Debug(&LogData30);

			// 협박지문인경우 알람 처리. 2015.1.7 이재우
			if(pMI->MatchedResult.Result == RESULT_DURESS)
			{
				SendToClientTerminalState(0, pMI->TerminalID, pMI->MatchedResult.UserID, 4, 48, TRUE);
			}
			
		}
		
		break;
	}
	
	return 0;
}

// 왜 커밋 에러 나지?
IMPLEMENT_DYNCREATE(CMainFrame, CFrameWnd);

/////////////////////////////////////////////////////////////////////////////
// CMainFrame
CMainFrame::CMainFrame()
{

	
	m_nCmdIndex = 0;
	g_pTransThread = NULL;
	g_pTempLogThread = NULL;
	g_pCustomThread = NULL;
	g_pMailThread = NULL;
	g_pCheckThread = NULL;
	g_pImkeyThread = NULL;

	InitializeCriticalSection(&theApp.cSocket.cs);
	InitializeCriticalSection(&theApp.tSocket.cs);

	g_hEventMsgOut = CreateEvent(NULL, TRUE, FALSE, NULL);
	g_pMsgOutThread = NULL;
	g_lstMsgOut.RemoveAll();
	InitializeGCS(GCS_MSGOUT, "csMsgOut");
	
	m_pTerminalPool = new CTerminalSocketPool(*this);
	m_pClientPool = new CClientSocketPool(*this);
	
	// Initialize Global CS
	InitializeGCS(GCS_AUTH, "csAuth");
	InitializeGCS(GCS_LOGREQ, "csLogReq");
	InitializeGCS(GCS_PICTURE, "csPicture");

	InitializeGCS(GCS_TCMDDOWN, "csCmdDown"); // pack #1.

	m_dwAVGtime = 0;
	m_uCancel = 0;
	m_uSuccess = 0;
	m_uFail = 0;
	m_uTimeout = 0;
	m_nWorker = 0;
	m_dwLogCount = 0;
	memset(m_ClientIDs, 0, sizeof(m_ClientIDs));
	
	m_hUCBioAPI = NULL;
	m_hUCBioAPIForVerify = NULL;
	m_hWELib = NULL;
	m_pRFID = NULL;
	m_pUser = NULL;
	m_pTerminal = NULL;
	m_pAccessCtrl = NULL;
	m_pAccessGroupShift = NULL;
	m_pBranch = NULL;
	m_bTerminate = FALSE;
	m_pAuthThread = NULL;
	m_pCmdDownThread = NULL;
	m_pWorkerThread = NULL;
//	m_pTrafficThread = NULL;
	m_pNTServiceThread = NULL;
	m_fTerminalServer = FALSE;
	m_fClientServer = FALSE;

	memset(&theApp.m_sc, 0, sizeof(SERVER_CONFIG));
	memset(&g_DBServerInfo, 0, sizeof(DBSERVER_INFO));
	
	// NT service thread
	m_hNTServiceEvent = CreateEvent(NULL, TRUE, FALSE, NULL);
	
	// Authentication management thread
	m_hAuthEvent = CreateEvent(NULL, TRUE, FALSE, NULL);
	
	// Worker thread ( Load Upload, ... )
	for(int i = 0; i < MAX_EVENT_OBJ; i ++)
	{
		m_hWorkerEvents[i] = CreateEvent(NULL, TRUE, FALSE, NULL);
	}
	
	m_hLogWaitEvent = CreateEvent(NULL, TRUE, FALSE, NULL);
//	m_hTrafficeEvent = CreateEvent(NULL, TRUE, FALSE, NULL);
	

#ifdef _DDNS
	m_pDDNSSock = NULL;
#endif	


#ifdef _NVR	//hwang
	m_fNVRServer = FALSE;
	m_pNVRSocket = NULL;
#endif

	m_pMobileKeyProcessor = NULL;
	m_nFirstLogonTerminal = 0;
}

CMainFrame::~CMainFrame()
{
	SAFE_DELETE(m_pNTServiceThread);
#ifdef _DDNS
	SAFE_DELETE(m_pDDNSSock);
#endif
}

BEGIN_MESSAGE_MAP(CMainFrame, CFrameWnd)
//{{AFX_MSG_MAP(CMainFrame)
ON_MESSAGE(WM_SERVER_INITIALIZE, OnServerInitialize)
ON_MESSAGE(WM_WINSOCK_TERMINAL, OnWinSockTerminal)
ON_MESSAGE(WM_WINSOCK_CLIENT, OnWinSockClient)
#ifdef _NVR
ON_MESSAGE(WM_NVR, OnNvrEngineMessage)
#endif //_NVR
ON_MESSAGE(WM_THREAD_REQUEST, OnThreadMessage)
ON_MESSAGE(WM_RELOAD_MEMORYPOOL, OnReloadMemoryPool)

ON_WM_CREATE()
ON_WM_TIMER()
ON_WM_CLOSE()
ON_WM_COPYDATA()
//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMainFrame message handlers
int CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct) 
{
	g_MainFrame = this;

	bStopProcess = false;

	
	if (CFrameWnd::OnCreate(lpCreateStruct) == -1)
		return -1;
	// TODO: Add your specialized creation code here

	m_Arg.argc = 2;
	m_Arg.argv[1] = ((CACServerApp*)AfxGetApp())->m_lpCmdLine;
	m_Arg.hWnd = m_hWnd;	


	/*
	// 2014.09.16 이재우
	// Norton antivirus 프로그램에서 UNIS_Server를 삭제한다고 하여 관련 자료를 DEVPIA에서 찾아보니 아래와같은 사례 발견하여
	   OS Version 체크 부분을 삭제함. 다행히 기존에 사용되는 부분이 없었음.

	<사례>
	OS 버전을 체크해서 해당 버전에 맞는 소프트웨어를 설치 하도록 콘솔로 Setup.exe를 만들었습니다.
	제가 사용하는 pc에는 V3 lite 가 설치 되어있습니다.
	제 PC에서 설치등 테스트를 했을 때 문제가 없었습니다.
	단지, norton 이 설치된 pc는 OS버전을 체크하는 setup.exe를 실행하면 바이러스로 간주해서 삭제 해버립니다.
	setup.exe는 OS의 종류와 32/64 bit 만을 확인하는 코드입니다.
	VS2010 win32 콘솔로 작업했습니다.

	해결 방법이 없는지요?
	행복한 주말 보내세요*^^*

	// NT계열과 98계열을 구분하여 처리하기 위함이다.
	m_dwPlatformId = GetOsVersion();
	if(m_dwPlatformId == VER_PLATFORM_WIN32_NT)
	{
		// OS별 처리를 한다.
	}
	*/


	//CreateDirectoryWithFullPath("D:\\TAILGATE\\Event");

	// Message Thread 생성
	g_pMsgOutThread = new CMsgOutThread(*this);
	


#ifndef _DEBUG
	m_pNTServiceThread = new CNTServiceThread(*this);
#endif
	
	
	m_fInitializeServer = false;
	
	// 환경 변수 읽기(.ini File)
	GetInitInfoFromIniFile();
	
	message_output("Start UNIS Server.!!!", theApp.m_szAppVersion);
	
	
	WatchDog_Enable(false);
	
	// UNIS_Temp 체크(없으면 생성함)
	DBCheckOdbcEntry_Temp();
	DBConnect_Temp();

	// UNIS_Enter 연결 시도
	DBConnect_Enter();

	// UNIS_Trans 연결 시도
	DBConnect_Trans();

	// UNIS 체크(main DB)
	if(DBConnect_Main())
	{
		if(InitializeServer() == true)
		{
			m_fInitializeServer = true;
		}
		else
		{
			message_output("Fail to Initialize Server in Mainframe.!!!");
			DBDisconnect_Main();
		}
	}
	else
	{
		message_output("[UNIS_Main]DBConnect failed in Mainframe.!!!");
	}

	// 추가 독립형 DB 연결(Log, Cmd, Synch)
	DBConnect_Log();
	DBConnect_Cmd();
	DBConnect_Synch();

//#ifdef _CMD		//2015-12-10	황덕하
	DBConnect_Worker();
//#endif	//_CMD

	// Alias UDB 연결
	DBConnect_Alias();
	
	// Export UDB 연결
	if(theApp.dbExportInfo.ExportNum > 0)
	{
		for(int i = 0; i < theApp.dbExportInfo.ExportNum; i ++)
		{
			if(theApp.dbExportInfo.info[i].IsUsed)
			{
				CString strMsg; strMsg.Format("Try connect Export DB.!!!", theApp.dbExportInfo.info[i].OdbcName); message_output(strMsg);
				if(DBConnect_Export(i) == FALSE) 
				{
					CString strMsg; strMsg.Format("Fail to connect Export DB[%s].!!!", theApp.dbExportInfo.info[i].OdbcName); message_output(strMsg);
				}
				else
				{
					CString strMsg; strMsg.Format("Success to connect Export DB[%s].!!!", theApp.dbExportInfo.info[i].OdbcName); message_output(strMsg);
				}
			}
		}
	}
	
	// 단말기 & 클라이언트 접속 허용(메인 & 임시 DB 정상시만 허용함)
	if(theApp.udbMain.fStateDB == true && theApp.udbTemp.fStateDB == true)
	{

		SendMessage(WM_WINSOCK_TERMINAL, SERVER_START, 0); // TerminalServerStart();

		SendMessage(WM_WINSOCK_CLIENT, SERVER_START, 0);  // ClientServerStart();
	}
	
	// CheckThread 가 동작중일때만 WatchDog변경시킴(데이타베이스 상태 체크는 CheckThread에서 수행함)
	bCheckThread = true; // DB Check Tread 감지함
	
	// 서버 홀딩 방지용 Wath Dog 기능
	SetTimer(TIMER_ID_WATCH_DOG, TIME_WATCH_DOG_SEC*1000, NULL); // Watch Dog 주기적으로 Write함
	
	// 주기적인 프로세서 감시(주기적으로 처리할 별도 프로세서 사용)
	SetTimer(TIMER_ID_CHECK_PROCESS, TIME_CHECK_PROCESS_SEC*1000, NULL); // 주기적으로 Process 체크
	
	// 단말기 연결 관리 타이머
	SetTimer(TIMER_ID_CHECK_SOCKET, TIME_CHECK_SOCKET_SEC*1000, NULL); // 주기적으로 단말의 연결을 체크
	



	g_pCheckThread = new CCheckThread(*this);
	g_pTransThread = new CTransThread(*this);
	g_pTempLogThread = new CTempLogThread(*this);
	g_pCustomThread = new CCustomThread(*this);
	g_pMailThread = new CMailThread(*this);

	//모바일키 동기화 스레드
	g_pImkeyThread = new CMobileKeySyncThread(*this);
	
	m_objTzi.EnumZones();
	
	WatchDog_Enable(true);
#ifdef _DDNS
	m_pDDNSSock = new CDDNSSocket(*this);
	
	m_bDDNS = m_pDDNSSock->Create(0, SOCK_DGRAM, IPPROTO_UDP, AF_UNSPEC);
	if(m_bDDNS == TRUE)
	{
		m_bDDNS = m_pDDNSSock->AsyncSelect(FD_READ | FD_CLOSE); 
		message_output("DDNS Socket Create !!!");
	}	
	else
	{
		message_output("DDNS Socket Create Error");
	}
#endif

	// NVR 라이센스 체크
//#ifndef _NO_NVR	
#ifdef _NVR
//	CString strLock;
//	if(theApp.GetUSBLockString(strLock))
//	{
//		if(!theApp.m_sc.NvrLicense.LicenseFlag.UsbLock) 
//			theApp.m_sc.NvrLicense.LicenseFlag.UsbLock = theApp.CompareUSBLockKey(strLock, "u_n");
//		if(theApp.m_sc.NvrLicense.LicenseFlag.UsbLock)
//			message_output("NVR Usb lock is found !!!");
//	}


#endif

	return true;
}

void CMainFrame::DestroyObjects(void)
{
	bStopProcess = true;
	int i = 0;

	message_output("Stop processing UNIS Server !!!");
	
	WatchDog_Enable(false);
	
	// Timer 종료
	KillTimer(TIMER_ID_WATCH_DOG);
	KillTimer(TIMER_ID_CHECK_PROCESS);
	KillTimer(TIMER_ID_CHECK_SOCKET);
	
	KillTimer(TIMER_ID_IMKEY_SERIAL);
	


	message_output("Destroy Threads.!!!");

	// DB 단절 전에 스레드 종료작업 함(내부에 DB 관련 작업있음)
	if(g_pCheckThread)
	{
		g_pCheckThread->m_br = FALSE;
		SAFE_DELETE(g_pCheckThread);
	}
	if(g_pTransThread)
	{
		g_pTransThread->m_br = FALSE;
		SAFE_DELETE(g_pTransThread);
	}
	if(g_pTempLogThread)
	{
		g_pTempLogThread->m_br = FALSE;
		SAFE_DELETE(g_pTempLogThread);
	}
	if(g_pCustomThread)
	{
		g_pCustomThread->m_br = FALSE;
		SAFE_DELETE(g_pCustomThread);
	}
	if(g_pMailThread)
	{
		g_pMailThread->m_br = FALSE;
		SAFE_DELETE(g_pMailThread);
	}
	if(g_pImkeyThread)	//MobileKey Sync
	{
		g_pImkeyThread->m_br = FALSE;
		SAFE_DELETE(g_pImkeyThread);
	}

	// 실행 중인 쓰레드 종료
	TerminateThreads();

	/**********************************************************/
	// 사용중인 메모리 오브젝트 삭제
	// BioAPI Terminate
	if(m_hUCBioAPI)
	{
		UCBioAPI_ClearFastSearchDB(m_hUCBioAPI);
		UCBioAPI_TerminateFastSearchEngine(m_hUCBioAPI);
		UCBioAPI_Terminate(m_hUCBioAPI);
	}
	
	// 데몬 중지
	SendMessage(WM_WINSOCK_TERMINAL, SERVER_STOP, 0); // TerminalServerStop();
	SendMessage(WM_WINSOCK_CLIENT, SERVER_STOP, 0);  // ClientServerStop();
	
	if(m_hWELib) FreeLibrary(m_hWELib);
	
	CloseHandle(m_hNTServiceEvent);
	CloseHandle(m_hAuthEvent);
	for(i = 0; i < MAX_EVENT_OBJ; i ++) CloseHandle(m_hWorkerEvents[i]);
	CloseHandle(m_hLogWaitEvent);
//	CloseHandle(m_hTrafficeEvent);

	// Delete Global CS
	DeleteGCS(GCS_AUTH);
	DeleteGCS(GCS_LOGREQ);
	DeleteGCS(GCS_PICTURE);

	DeleteGCS(GCS_TCMDDOWN); // pack #1.

	// Socket Pool 삭제
	SAFE_DELETE(m_pTerminalPool);
	SAFE_DELETE(m_pClientPool);

	SAFE_DELETE(m_pRFID);
	SAFE_DELETE(m_pUser);
	SAFE_DELETE(m_pTerminal);
	SAFE_DELETE(m_pAccessCtrl);
	SAFE_DELETE(m_pAccessGroupShift);
	SAFE_DELETE(m_pBranch);

	message_output("Disconnect Database. !!!");
	DBDeleteConnectSystem(); // DB 연결 정보 삭제
	// DB 연결 해지는 최후에 하도록 함
	DBDisconnect_Log();
	DBDisconnect_Cmd();
	DBDisconnect_Synch();

	DBDisconnect_Main();
	DBDisconnect_Temp();
	DBDisconnect_Enter();

	// Alias 해지
	DBDisconnect_Alias();

	// Export 해지
	

	for(i = 0; i < theApp.dbExportInfo.ExportNum; i ++)
	{
		if(theApp.dbExportInfo.info[i].IsUsed)
			DBDisconnect_Export(i);
	}


	// 로그 처리부분 맨나중에 처리
	g_pMsgOutThread->m_br = FALSE;
	SetEvent(g_hEventMsgOut);
	g_pMsgOutThread->WaitForTermination(5000);
	
	while(g_lstMsgOut.GetCount())
	{
		free(g_lstMsgOut.GetTail());
		g_lstMsgOut.RemoveTail();
	}
	
	DeleteGCS(GCS_MSGOUT);
	SAFE_DELETE(g_pMsgOutThread);
	CloseHandle(g_hEventMsgOut);
	// 이제부턴 로그처리 안됨 ==> 직접 Write해야함
	message_write("Terminate Message LOG.!!!");
	
	for(POSITION pos = g_ExportList.GetHeadPosition(); pos != NULL && !g_ExportList.IsEmpty();)
	{
		LGFASHION_EXPORT_DATA* pExportData = (LGFASHION_EXPORT_DATA*)g_ExportList.GetAt(pos);
		
		if(pExportData) delete pExportData;
		g_ExportList.GetNext(pos);
	}
	g_ExportList.RemoveAll();
	message_write("Destroy All Objects.!!!");

	DeleteCriticalSection(&theApp.cSocket.cs);
	DeleteCriticalSection(&theApp.tSocket.cs);
}

void CMainFrame::OnClose() 
{
	message_write("Close UNIS Server. --Good bye ---");
	//DestroyObjects();
	CFrameWnd::OnClose();
}

void CMainFrame::CreateThreads()
{
	m_pAuthThread = new CAuthThread(*this);
	m_pWorkerThread = new CWorkerThread(*this);
	m_pCmdDownThread = new CCmdDownThread(*this);
	//Mobile Key
	m_pMobileKeyProcessor = new CMobileKeyProcessor(*this);
//	g_pMobileKeyProcessor = new CMobileKeyProcessor(*this);
}

void CMainFrame::InitiallizeMemoryPools(void)
{
	if(AllocTerminal() == RSP_OK)
	{
		if(AllocAccessCtrl() == RSP_OK)
		{
			AllocUserData();
		}
	}
	AllocAccessGroupShiftData();

}

BOOL CMainFrame::OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct) 
{
	// TODO: Add your message handler code here and/or call default
	switch(pCopyDataStruct->dwData)
	{
	case WM_CLOSE:
		DestroyObjects();
		OnClose();
		break;
	}
	return TRUE;
}

void CMainFrame::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default


	if(nIDEvent == TIMER_ID_CHECK_SOCKET)
	{
		// 단말기 연결 관리
		KillTimer(nIDEvent);
		if(theApp.udbMain.fConnSvr == true) // Main DB 연결시만 체크
		{
			m_pTerminalPool->CheckTimeOut();
			//m_pBranch->CheckSensorStatus();
		}
		SetTimer(TIMER_ID_CHECK_SOCKET, TIME_CHECK_SOCKET_SEC*1000, NULL); // 주기적으로 단말의 연결을 체크
	}
	
	if(nIDEvent == TIMER_ID_WATCH_DOG)
	{
		KillTimer(nIDEvent);
		if(bCheckThread)
		{
			WatchDog_Check();
			bCheckThread = false;
		}
		

		SetTimer(TIMER_ID_WATCH_DOG, TIME_WATCH_DOG_SEC*1000, NULL);
	}
	
	if(nIDEvent == TIMER_ID_CHECK_PROCESS)
	{
		KillTimer(nIDEvent);
		if(theApp.udbMain.fConnSvr == true)
		{

		}
		SetTimer(TIMER_ID_CHECK_PROCESS, TIME_CHECK_PROCESS_SEC*1000, NULL);
	}
	
	
#ifdef _EXTERNALCONTROL
	if(nIDEvent==4278)
	{
		BOOL rc = FALSE;

		CString strCaption;
		strCaption.Format("UnionOneClick");	
		HWND hWndTemp = ::FindWindow(NULL, strCaption);

		if(!::IsWindow(hWndTemp))
		{
			STARTUPINFO si = { 0 };
			si.cb = sizeof(si);
			si.dwFlags = STARTF_USESHOWWINDOW;
			si.wShowWindow = SW_HIDE;
			
			PROCESS_INFORMATION pi = { 0 };
			char  szCmdLine[1024];	

			sprintf(szCmdLine, "%s\\UnionOneClick.exe", theApp.m_szINIPath);
			rc = ::CreateProcess(NULL, (LPTSTR)szCmdLine, NULL, NULL, FALSE, 
				NORMAL_PRIORITY_CLASS, NULL, NULL, &si, &pi);		
		}		
	}
#endif


	if(nIDEvent == TIMER_ID_IMKEY_SERIAL)
	{
		KillTimer(TIMER_ID_IMKEY_SERIAL);
		CTerminalSocket *pTerminal = m_pTerminalPool->FindBiggerID(m_nFirstLogonTerminal);		
		if(pTerminal != NULL)
		{
			m_nFirstLogonTerminal = pTerminal->m_TerminalInfo.TerminalID;
			pTerminal->SendReqSerialOfTerminal(m_nFirstLogonTerminal);			
			SetTimer(TIMER_ID_IMKEY_SERIAL, TIME_CHECK_IMKEY_SERIAL_SEC, NULL);
		}
		
	}
	
}






///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// Polling Thread Function
//
///////////////////////////////////////////////////////////////////////////////////////////////////////

MATCH_INFO * CMainFrame::GetNextVerifyObject(void)
{
	MATCH_INFO *	pMatchInfo = NULL;
	POSITION	pos1 = NULL, pos2 = NULL; 
	
	EnterGCS(GCS_AUTH);
	
	for(pos1 = g_AuthList.GetHeadPosition(); pos1 != NULL && !g_AuthList.IsEmpty();)
	{
		pMatchInfo = (MATCH_INFO *)g_AuthList.GetAt(pos1);
		
		if(pMatchInfo)
		{
			switch(pMatchInfo->bProgress)
			{
			case PROCESS_WAIT:
				pMatchInfo->bProgress = PROCESS_READY; // 상태변경 : 처리준비
				LeaveGCS(GCS_AUTH);
				return pMatchInfo;
			case PROCESS_FINISHED:
			case PROCESS_CANCEL:
				pos2 = pos1;
				g_AuthList.GetNext(pos2);
				g_AuthList.RemoveAt(pos1);
				free(pMatchInfo);
				pMatchInfo = NULL;
				pos1 = pos2;
				continue;
			}
		}
		
		g_AuthList.GetNext(pos1);
	}
	
	LeaveGCS(GCS_AUTH);
	return NULL;
}

void CMainFrame::AllDeleteVerifyObject()
{
	EnterGCS(GCS_AUTH);
	
	for(POSITION pos = g_AuthList.GetHeadPosition(); pos != NULL && !g_AuthList.IsEmpty();)
	{
		MATCH_INFO * pMatchInfo = (MATCH_INFO*)g_AuthList.GetAt(pos);
		free(pMatchInfo);
		pMatchInfo = NULL;
		g_AuthList.GetNext(pos);
	}
	
	g_AuthList.RemoveAll();
	
	LeaveGCS(GCS_AUTH);
	
}

//2007.05.30 added by jaewoo,lee
LOGDATA_REQUEST* CMainFrame::GetNextLogReqObject(void)
{
	LOGDATA_REQUEST*	pLogReq = NULL;
	POSITION	pos1 = NULL, pos2 = NULL; 
	
	EnterGCS(GCS_LOGREQ);
	
	for(pos1 = g_LogReqList.GetHeadPosition(); pos1 != NULL && !g_LogReqList.IsEmpty();)
	{
		pLogReq = (LOGDATA_REQUEST *)g_LogReqList.GetAt(pos1);
		
		if(pLogReq)
		{
			if(pLogReq != NULL && pLogReq->hSocket == NULL)
			{
				pos2 = pos1;
				g_LogReqList.GetNext(pos2);
				g_LogReqList.RemoveAt(pos1);
				pLogReq->hSocket = INVALID_SOCKET;
				free(pLogReq);
				pLogReq = NULL;
				pos1 = pos2;
				continue;
			}
			
			switch(pLogReq->bProgress)
			{
			case PROCESS_WAIT:
				pLogReq->bProgress = PROCESS_READY; // 상태변경 : 처리준비
				goto exit;
			case PROCESS_WORKING:
				goto exit;
			case PROCESS_FINISHED:
			case PROCESS_CANCEL:
				pos2 = pos1;
				g_LogReqList.GetNext(pos2);
				g_LogReqList.RemoveAt(pos1);
				pLogReq->hSocket = INVALID_SOCKET;
				free(pLogReq);
				pLogReq = NULL;
				pos1 = pos2;
				continue;
			}
		}
		g_LogReqList.GetNext(pos1);
	}
	
exit:
	LeaveGCS(GCS_LOGREQ);
	
	return pLogReq;
}

BOOL CMainFrame::IsVisitor(long UserID)
{
	USER_DATA* pUserData = m_pUser->GetUserWithID(UserID);
	if(pUserData)
	{
		return pUserData->UserInfo.UserType; // 0:사원, 1:방문객
	}
	return FALSE;
}

BOOL CMainFrame::IsValidTerminal(long TerminalID)
{


	BOOL bResult = FALSE;
	TERMINAL_INFO* pTerminal = m_pTerminal->Find(TerminalID);
	if(pTerminal) bResult = TRUE;
	

	return bResult;
}

USER_DATA* CMainFrame::FindUserWithRFID(char* pszRFID, DWORD dwRFIDLen)
{
	USER_DATA* pUserData = NULL;
	long UserID = m_pRFID->FindUser(pszRFID);
	
	return m_pUser->GetUserWithID(UserID);
}

USER_DATA* CMainFrame::FindUserWithUID(long UserID)
{
	return m_pUser->GetUserWithID(UserID);
}

void CMainFrame::SendResultToClient(SYSTEMTIME * time, MATCH_INFO * pMatchInfo, BYTE bType)
{
	PACKET_HEADER ph;
	memset(&ph, 0, sizeof PACKET_HEADER);
	
	
	ph.Start = START_MARK;
	ph.Command = 0x11;
	ph.TerminalID = pMatchInfo->TerminalID;
	ph.Param1 = pMatchInfo->UserID;
	ph.Param3[0] = pMatchInfo->bMode;
	ph.Param3[1] = pMatchInfo->bMatchingType;
	ph.Param3[2] = pMatchInfo->MatchedResult.Result;
	ph.Param3[3] |= pMatchInfo->SecuLevel.identify >> 4;
	ph.Param3[3] |= pMatchInfo->SecuLevel.verify & 15;
	ph.Param3[4] = 0;//IsVisitor(pMatchInfo->UID) ? 0x01: 0x00;
	ph.Param3[5] |= 0;//pMatchInfo->MatchedResult->MultiVerifyInfo << 4;
	ph.Param3[5] |= 0;//g_FingerNum & 15;
	ph.Param3[6] = ConvertUserPropertyToAuthValue(pMatchInfo->Property);
	ChangeErrorCodeLongToChar(ChangeCodeResultToError(pMatchInfo->MatchedResult.Result), ph.ErrorCode);
	ph.ExtraDataLen = 0;
	ph.ExtraDataLen = 38;
	
	BYTE * pData;
	pData = (BYTE *) malloc(LEN_HEADER+ph.ExtraDataLen);
	memset(pData, 0, LEN_HEADER+ph.ExtraDataLen);
	memcpy(pData, &ph, LEN_HEADER);
	
	memcpy((char*)&pData[LEN_HEADER], &time->wYear, 2);
	pData[LEN_HEADER+2] = (BYTE)time->wMonth;
	pData[LEN_HEADER+3] = (BYTE)time->wDay;
	pData[LEN_HEADER+4] = (BYTE)time->wHour;
	pData[LEN_HEADER+5] = (BYTE)time->wMinute;
	pData[LEN_HEADER+6] = (BYTE)time->wSecond;
	pData[LEN_HEADER+7] = 0x00;
	
	memcpy(&pData[LEN_HEADER+8], pMatchInfo->MatchedResult.Name, SIZE_NAME);
	
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&pData[LEN_HEADER], ph.ExtraDataLen);
	
	m_pClientPool->SendToAllClient(pData, LEN_HEADER+ph.ExtraDataLen, 0);
	
	free(pData);
}

void CMainFrame::SendMatchedResult(PK_LOG_DATA_30 * LogData30, MATCH_INFO* mi)
{
	PACKET_HEADER ph;
	memset(&ph, 0, sizeof PACKET_HEADER);
	
	ph.Start = START_MARK;
	ph.Command =	CMD_NOTIFY_CERTIFIED_RESULT_2;
	ph.Param1 =	LogData30->UserID;

	ph.TerminalID = mi->TerminalID;
	ph.Param3[0] = LogData30->Mode;
	ph.Param3[1] = LogData30->MatchingType;
	ph.Param3[2] = LogData30->Result;
	ph.Param3[4] = IsVisitor(LogData30->UserID); // Visitor
	
	ph.ExtraDataLen = sizeof(PK_LOG_DATA_30);
	char Data[LEN_HEADER+sizeof(PK_LOG_DATA_30)] ={0,};
	memset(Data, 0, sizeof Data);
	memcpy(Data, &ph, LEN_HEADER);
	memcpy(&Data[LEN_HEADER], LogData30, sizeof(PK_LOG_DATA_30));
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum += GetExtraCheckSum((BYTE*)&LogData30, ph.ExtraDataLen);
	
	m_pClientPool->SendToAllClient((BYTE*)Data, LEN_HEADER+ph.ExtraDataLen, 0);
}

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// Socket Function
//
///////////////////////////////////////////////////////////////////////////////////////////////////////

long CMainFrame::SendPacketGetLogCount(SOCKET hSocket, long TerminalID)
{
	if(theApp.m_sc.AutoUpload == FALSE) return TRUE;
	
	PACKET_HEADER ph;
	memset(&ph, 0, sizeof ph);
	
	ph.Start = START_MARK;
	ph.Command = 0x16;
	ph.TerminalID = TerminalID;
	ph.Param3[0] = 0x01;
	//이재우
	ph.Param3[1] = 0x00;
	//	ph.pr3[1] = 0x02;
	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	return m_pTerminalPool->SendPacketToTerminalWithID(TerminalID, ph);
}



void CMainFrame::ParsingPacket(BYTE * pHeader, BYTE * buf, long nLen)
{
	pHeader[POS_START] = buf[POS_START];								// Start
	pHeader[POS_COMMAND] = buf[POS_COMMAND];							// Command
	memcpy(&pHeader[POS_CID], &buf[POS_CID], LEN_CID);					// CID
	memcpy(&pHeader[POS_TID], &buf[POS_TID], LEN_TID);					// TID
	memcpy(&pHeader[POS_PARAM1], &buf[POS_PARAM1], LEN_PARAM1);			// Param1
	memcpy(&pHeader[POS_PARAM2], &buf[POS_PARAM2], LEN_PARAM2);			// Param2
	memcpy(&pHeader[POS_PARAM3], &buf[POS_PARAM3], LEN_PARAM3);			// Param3
	memcpy(&pHeader[POS_ERRORCODE], &buf[POS_ERRORCODE], LEN_ERRORCODE);// ErrorCode
	memcpy(&pHeader[POS_EXTRADATA], &buf[POS_EXTRADATA], LEN_EXTRADATA);// ExtraData
}

short CMainFrame::GetNextClientId()
{
	int i = 0;
	for(i = 1; i < MAX_CLIENT; i ++)
	{
		if(m_ClientIDs[i] == 0)
		{
			m_ClientIDs[i] = 1;
			break;
		}
	}
	
	return i;
}

DWORD CMainFrame::DBInsertAccessLog(PK_LOG_DATA_30* pLogData)
{
	return 0;
}
DWORD CMainFrame::DBInsertAuditLog(PK_LOG_DATA_30* pLogData)
{
	return 0;
}

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
//	Library Function
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
DWORD CMainFrame::GetOsVersion(void)
{
//+----------	+------------+-------+-------+-------------------------------------------------------+
//| Version		| PlatformId | Major | Minor | other
//+----------	+------------+-------+-------+-------------------------------------------------------+
//| Win95		|      1     |   4   |   0   | 
//| Win98		|      1     |   4   |  10   |
//| WinME		|      1     |   4   |  90   |
//| WinNT351	|      2     |   3   |  51   |
//| WinNT4		|      2     |   4   |   0   |
//| WinXP		|      2     |   5   |   1   |
//| WinCE		|      3     |   ?   |   ?   |
//| WinLH		|      2     |   6   |   0   |
//|	Win7		|      2     |   6   |   1   |  OSVERSIONINFOEX.wProductType == VER_NT_WORKSTATION
//|	Win2008 R2	|      2     |   6   |   1   |  OSVERSIONINFOEX.wProductType != VER_NT_WORKSTATION    
//|	Win2008		|      2     |   6   |   0   |  OSVERSIONINFOEX.wProductType != VER_NT_WORKSTATION    
//| WinVISTA	|      2     |   6   |   0   |  OSVERSIONINFOEX.wProductType == VER_NT_WORKSTATION    
//| Win2003 R2  |      2     |   5   |   2   |	GetSystemMetrics(SM_SERVERR@) != 0	
//| Win2003     |      2     |   5   |   2   |	GetSystemMetrics(SM_SERVERR@) == 0	
//| Win2000     |      2     |   5   |   0   |
//+----------	+------------+-------+-------+-------------------------------------------------------+
	OSVERSIONINFOEX osvi = {0};
	osvi.dwOSVersionInfoSize = sizeof(OSVERSIONINFOEX);
	GetVersionEx((OSVERSIONINFO*)&osvi);	

	
	return osvi.dwPlatformId;
}

BOOL CMainFrame::SetRegKey()
{
	HKEY	hKey;
	
	char version[SIZE_APP_VERSION+1]; memset(version, 0, sizeof version);
	sprintf(version, "%s", theApp.m_szAppVersion);
	if (::RegCreateKey(HKEY_LOCAL_MACHINE, "software\\UNIS_Server", &hKey) == ERROR_SUCCESS) 
	{
		if(::RegSetValueEx(hKey, "VER", 0, REG_EXPAND_SZ, (CONST BYTE*)version, sizeof(version)) == ERROR_SUCCESS)
			return TRUE;
	}
	
	return FALSE;
	
}

BOOL CMainFrame::LoadWSEngineLibrary()
{
	//if(!(m_hWELib = LoadLibrary("WSEngineNT.DLL")))
	/*
	if(!(m_hWELib = LoadLibrary("WSEngine.DLL")))
	{
	return FALSE;
	}	
	
	  pWSEAPI_ServerStart = (WSEAPI_ServerStart_PTR)GetProcAddress(m_hWELib, "WSEAPI_ServerStart");
	  if(!pWSEAPI_ServerStart) return FALSE;
	  pWSEAPI_ServerStop = (WSEAPI_ServerStop_PTR)GetProcAddress(m_hWELib, "WSEAPI_ServerStop");
	  if(!pWSEAPI_ServerStop)	return FALSE;
	  
		pWSEAPI_SendData = (WSEAPI_SendData_PTR)GetProcAddress(m_hWELib, "WSEAPI_SendData");
		if(!pWSEAPI_SendData)	return FALSE;
		
		  pWSEAPI_CloseSocket = (WSEAPI_CloseSocket_PTR)GetProcAddress(m_hWELib, "WSEAPI_CloseSocket");
		  if(!pWSEAPI_CloseSocket)	return FALSE;
	*/
	return TRUE;
	
}

//2007.05.30 added by jaewoo,lee
BOOL CMainFrame::AddLogReqObject(long TerminalID, SOCKET hSocket)
{
	POSITION pos = NULL;
	LOGDATA_REQUEST* pLogReq;
	
	EnterGCS(GCS_LOGREQ);
	for(pos = g_LogReqList.GetHeadPosition(); pos != NULL && !g_LogReqList.IsEmpty();)
	{
		pLogReq = (LOGDATA_REQUEST *)g_LogReqList.GetAt(pos);
		if(pLogReq->TerminalID == TerminalID)
		{
			LeaveGCS(GCS_LOGREQ);
			return FALSE;
		}
		
		g_LogReqList.GetNext(pos);
	}
	
	LOGDATA_REQUEST* pNewLogReq = NULL;
	pNewLogReq = (LOGDATA_REQUEST*)malloc(sizeof LOGDATA_REQUEST);
	
	if(pNewLogReq)
	{
		pNewLogReq->TerminalID = TerminalID;
		pNewLogReq->hSocket = hSocket;
		pNewLogReq->bProgress = 0;
		g_LogReqList.AddTail(pNewLogReq);
		SetEvent(m_hWorkerEvents[EVENT_OBJ_LOGUPLOAD]);
	}
	
	LeaveGCS(GCS_LOGREQ);
	return TRUE;
}

//2007.05.30 added by jaewoo,lee
BOOL CMainFrame::RemoveLogReqObject(long TerminalID)
{
	POSITION	pos = NULL, pos2 = NULL;
	LOGDATA_REQUEST* pLogReq;
	
	EnterGCS(GCS_LOGREQ);
	
	for(pos = g_LogReqList.GetHeadPosition(); pos != NULL && !g_LogReqList.IsEmpty();)
	{
		pLogReq = (LOGDATA_REQUEST *)g_LogReqList.GetAt(pos);
		
		if(pLogReq->TerminalID == TerminalID)
		{
			pos2 = pos;
			g_LogReqList.GetNext(pos2);
			g_LogReqList.RemoveAt(pos);
			pLogReq->hSocket = INVALID_SOCKET;
			free(pLogReq);
			pLogReq = NULL;
			pos = pos2;
			continue;
		}
		
		g_LogReqList.GetNext(pos);
	}
	LeaveGCS(GCS_LOGREQ);
	return TRUE;
}


DWORD CMainFrame::GetUserFinger(long UserID, long* IsWideChar, char* pTextFIR)
{
	long d_IsWideChar;
	BYTE d_TextFIR[SIZE_FINGER+1] = {0,};
	DWORD dwLen;
	char szQuery[1024];
	sprintf(szQuery, "where L_UID = %d", UserID);
	
	//if(theApp.udbMain.fConnSvr == false) DBReconnect();
	
	DWORD dwError = theApp.udbMain.dbRecordRead("iUserFinger", 2, szQuery,
		"L_IsWideChar", COL_LONG, &d_IsWideChar, sizeof LONG, &dwLen,
		"B_TextFIR", COL_LVBINARY, d_TextFIR, sizeof(d_TextFIR), &dwLen);
	
	*IsWideChar = d_IsWideChar;
	memcpy(pTextFIR, d_TextFIR, sizeof(d_TextFIR));
	
	return dwError;
}

BOOL CMainFrame::GetInitInfoFromIniFile()
{
	char	szTemp[128];

	GetPrivateProfileString("Server Config", "UDBServerIP", "127.0.0.1", g_DBServerInfo.szUDBServerIP, sizeof g_DBServerInfo.szUDBServerIP, theApp.m_szINIPath);
	GetPrivateProfileString("Server Config", "UDBServerPort", "9872", szTemp, sizeof szTemp, theApp.m_szINIPath);
	g_DBServerInfo.UDBServerPort = atoi(szTemp);
	
	GetPrivateProfileString("Server Config", "UNIS_ServerPort", "9871", szTemp, sizeof szTemp, theApp.m_szINIPath);
	theApp.m_sc.ClientPort = atoi(szTemp);
	
	GetPrivateProfileString("UNIS Server", "DEBUG_MESSAGE", "N", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bDebugMessage = true;
	else theApp.m_bDebugMessage = false;
	
	theApp.nMaxCmdDown = GetPrivateProfileInt("UNIS Server", "MaxCommandDown", 0, theApp.m_szINIPath);

	// 사용자/단말기 DB와 Memory상 비교 및 DB 정리 작업 수행 시간(1일1회 기본 03:00)
	GetPrivateProfileString("UNIS Server", "SynchDatabaseTime", "03:00", szTemp, sizeof szTemp, theApp.m_szINIPath);
	theApp.dbSynchTime = StrToVal((BYTE*)&szTemp[0], 2, 10) * 60 + StrToVal((BYTE*)&szTemp[3], 2, 10);
	
	GetPrivateProfileString("Trans Database", "UNIS_Enter_ID", theApp.dbMainInfo.LogonID, theApp.unisEnterID, sizeof theApp.unisEnterID, theApp.m_szINIPath);
	GetPrivateProfileString("Trans Database", "UNIS_Enter_PW", theApp.dbMainInfo.LogonPW, theApp.unisEnterPW, sizeof theApp.unisEnterPW, theApp.m_szINIPath);
	
	GetPrivateProfileString("Trans Database", "UNIS_Trans_ID", theApp.dbMainInfo.LogonID, theApp.unisTransID, sizeof theApp.unisTransID, theApp.m_szINIPath);
	GetPrivateProfileString("Trans Database", "UNIS_Trans_PW", theApp.dbMainInfo.LogonPW, theApp.unisTransPW, sizeof theApp.unisTransPW, theApp.m_szINIPath);

	// Main DB 정보 읽기
	GetPrivateProfileString("Main Database Info", "ODBCName", "UNIS", theApp.dbMainInfo.OdbcName, sizeof(theApp.dbMainInfo.OdbcName), theApp.m_szINIPath);
	GetPrivateProfileString("Main Database Info", "IsEncrypt", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	if(szTemp[0] == 'y' || szTemp[0] == 'Y') theApp.dbMainInfo.IsEncrypt = TRUE;
	else theApp.dbMainInfo.IsEncrypt = FALSE;
	if(theApp.dbMainInfo.IsEncrypt == FALSE) 
	{
		// 평문은 그대로 저장함
		GetPrivateProfileString("Main Database Info", "LogonID", "unisuser", theApp.dbMainInfo.LogonID, sizeof(theApp.dbMainInfo.LogonID), theApp.m_szINIPath);
		GetPrivateProfileString("Main Database Info", "LogonPW", "unisamho", theApp.dbMainInfo.LogonPW, sizeof(theApp.dbMainInfo.LogonPW), theApp.m_szINIPath);
	}
	else
	{
		// 암호문은 평문으로 전환하여 저장함
		GetPrivateProfileString("Main Database Info", "LogonID", "", szTemp, sizeof(szTemp), theApp.m_szINIPath);
		DecrytoString(theApp.dbMainInfo.LogonID, szTemp);
		GetPrivateProfileString("Main Database Info", "LogonPW", "", szTemp, sizeof(szTemp), theApp.m_szINIPath);
		DecrytoString(theApp.dbMainInfo.LogonPW, szTemp);
	}

	// Alias DB 정보 읽기
	theApp.dbAliasInfo.aliasCount = GetPrivateProfileInt("Alias Database Info", "AliasCount", 0, theApp.m_szINIPath);
	if(theApp.dbAliasInfo.aliasCount > MAX_ALIAS_UDB) theApp.dbAliasInfo.aliasCount = MAX_ALIAS_UDB;
	GetPrivateProfileString("Alias Database Info", "OdbcName", "", theApp.dbAliasInfo.OdbcName, sizeof(theApp.dbAliasInfo.OdbcName), theApp.m_szINIPath);
	GetPrivateProfileString("Alias Database Info", "LogonID", "", theApp.dbAliasInfo.LogonID, sizeof(theApp.dbAliasInfo.LogonID), theApp.m_szINIPath);
	GetPrivateProfileString("Alias Database Info", "LogonPW", "", theApp.dbAliasInfo.LogonPW, sizeof(theApp.dbAliasInfo.LogonPW), theApp.m_szINIPath);
	GetPrivateProfileString("Alias Database Info", "QueryForCheck", "", theApp.dbAliasInfo.QueryForCheck, sizeof(theApp.dbAliasInfo.QueryForCheck), theApp.m_szINIPath);
	
	// Export DB 정보얻기
	GetExportDatabaseInfo(theApp.m_szINIPath);
	
#ifdef _TAILGATE
	// Tailgate 녹화기록 저장 경로
	GetPrivateProfileString("Server Config", "Recording Path", "D:\\TAILGATE\\Event", theApp.m_sc.RecordingPath, sizeof theApp.m_sc.RecordingPath, theApp.m_szINIPath);
#endif
	// 기타 커스트마이징 정보 얻기


#ifdef _NVR
	GetPrivateProfileString("Server Config", "NVR_ServerPort", "9873", szTemp, sizeof szTemp, theApp.m_szINIPath);
	theApp.m_sc.NVRServerPort = atoi(szTemp);
#endif

	//황덕하 : 2016-01-11
	GetPrivateProfileString("충", "URL", "/v1", theApp.szMobileKeyUrl, sizeof(theApp.szMobileKeyUrl), theApp.m_szINIPath);


	return TRUE;
}

BOOL CMainFrame::GetServerConfig()
{
	DWORD	dwLen, dwError;
	char	szError[11] = {0,};
	
	//	if(theApp.udbMain.fConnSvr == false)
	//		DBReconnect();
	
	// 초기값 지정 by kks
	theApp.m_sc.DoorEvent = 0;

	// 초기 언어값 (언어 변경 비교를 위함)
	int nLanguage = theApp.m_sc.serverlanguage;

#ifdef _NVR
	dwError = theApp.udbMain.dbRecordRead("tConfig", 50, "",   
#else
	dwError = theApp.udbMain.dbRecordRead("tConfig", 48, "",   
#endif //_NVR
		"L_UniqueType", COL_LONG, &theApp.m_sc.UniqueType, sizeof LONG, &dwLen,
		"L_AutoDown", COL_LONG, &theApp.m_sc.AutoDown, sizeof LONG, &dwLen,
		"C_DownTime", COL_CHAR, theApp.m_sc.szDownTime, sizeof theApp.m_sc.szDownTime, &dwLen,
		"L_AutoUp", COL_LONG, &theApp.m_sc.AutoUpload, sizeof LONG, &dwLen,
		"L_AutoDownOnlyConnTerminal", COL_LONG, &theApp.m_sc.AutoDownOnlyConnTerminal, sizeof LONG, &dwLen,
		"L_Fpnum", COL_LONG, &theApp.m_sc.TemplateNumber, sizeof LONG, &dwLen,
		"L_UidCipher", COL_LONG, &theApp.m_sc.UIDCipher, sizeof LONG, &dwLen,
		"L_TidCipher", COL_LONG, &theApp.m_sc.TIDCipher, sizeof LONG, &dwLen,
		"L_UniqueCipher", COL_LONG, &theApp.m_sc.UniqueCipher, sizeof LONG, &dwLen,
//		"L_MinVID", COL_LONG, &theApp.m_sc.MinVisitorID, sizeof LONG, &dwLen,
//		"L_MaxVID", COL_LONG, &theApp.m_sc.MaxVisitorID, sizeof LONG, &dwLen,
//		"L_UseVID", COL_LONG, &theApp.m_sc.UseVisitorID, sizeof LONG, &dwLen,
		"L_tSockPort", COL_LONG, &theApp.m_sc.TerminalPort, sizeof LONG, &dwLen,
		"L_polltime", COL_LONG, &theApp.m_sc.PollTime, sizeof LONG, &dwLen,
		"L_savemode", COL_LONG, &theApp.m_sc.SaveMode, sizeof LONG, &dwLen,
		"L_DoorEvent", COL_LONG, &theApp.m_sc.DoorEvent, sizeof LONG, &dwLen,
		"C_PicturePath", COL_VCHAR, theApp.m_sc.PicturePath, sizeof theApp.m_sc.PicturePath, &dwLen,
		"L_IsUserOverwrite", COL_LONG, &theApp.m_sc.IsUserOverwrite, sizeof theApp.m_sc.IsUserOverwrite, &dwLen,
		"L_TemplateFormat", COL_LONG, &theApp.m_sc.TemplateFormat, sizeof theApp.m_sc.TemplateFormat, &dwLen,
		"L_FingerFormat", COL_LONG, &theApp.m_sc.FingerFormat, sizeof theApp.m_sc.FingerFormat, &dwLen,
		"L_IsAuthorizedFingerSave", COL_LONG, &theApp.m_sc.IsAuthorizedFingerSave, sizeof theApp.m_sc.IsAuthorizedFingerSave, &dwLen,
		"L_IsUnAuthorizedFingerSave", COL_LONG, &theApp.m_sc.IsUnAuthorizedFingerSave, sizeof theApp.m_sc.IsUnAuthorizedFingerSave, &dwLen,
		"C_FingerPath", COL_VCHAR, theApp.m_sc.FingerPath, sizeof theApp.m_sc.FingerPath, &dwLen,
		"L_TransPicture", COL_LONG, &theApp.m_sc.transPicture, sizeof theApp.m_sc.transPicture, &dwLen,
		// 긴급 상황 설정값 얻기
		"L_FireRange", COL_LONG, &theApp.m_sc.fireRange, sizeof(LONG), &dwLen,
		"L_FireOpen", COL_LONG, &theApp.m_sc.fireOpen, sizeof(LONG), &dwLen,
		"L_FireAlarm", COL_LONG, &theApp.m_sc.fireAlarm, sizeof(LONG), &dwLen,
		"L_FireFinish", COL_LONG, &theApp.m_sc.fireFinish, sizeof(LONG), &dwLen,
		"L_PanicRange", COL_LONG, &theApp.m_sc.panicRange, sizeof(LONG), &dwLen,
		"L_PanicOpen", COL_LONG, &theApp.m_sc.panicOpen, sizeof(LONG), &dwLen,
		"L_PanicAlarm", COL_LONG, &theApp.m_sc.panicAlarm, sizeof(LONG), &dwLen,
		"L_PanicFinish", COL_LONG, &theApp.m_sc.panicFinish, sizeof(LONG), &dwLen,
		"L_CrisisRange", COL_LONG, &theApp.m_sc.crisisRange, sizeof(LONG), &dwLen,
		"L_CrisisOpen", COL_LONG, &theApp.m_sc.crisisOpen, sizeof(LONG), &dwLen,
		"L_CrisisAlarm", COL_LONG, &theApp.m_sc.crisisAlarm, sizeof(LONG), &dwLen,
		"L_CrisisFinish", COL_LONG, &theApp.m_sc.crisisFinish, sizeof(LONG), &dwLen,
		"L_Blacklist", COL_LONG, &theApp.m_sc.blacklist, sizeof (LONG), &dwLen,
		"L_AccessLogDays", COL_LONG, &theApp.m_sc.accesslogdays, sizeof (LONG), &dwLen,
		"L_EventLogDays", COL_LONG, &theApp.m_sc.eventlogdays, sizeof (LONG), &dwLen,
		"L_CmdDownDays", COL_LONG, &theApp.m_sc.cmddowndays, sizeof (LONG), &dwLen,
		"C_JpegPath", COL_VCHAR, theApp.m_sc.JpegPath, sizeof theApp.m_sc.JpegPath, &dwLen,
		"L_DownFpnum", COL_LONG, &theApp.m_sc.downFpNum, sizeof LONG, &dwLen,
		"C_FingerOrder", COL_CHAR, theApp.m_sc.fingerOrder, sizeof(theApp.m_sc.fingerOrder), &dwLen,
		"L_BlockingTime", COL_LONG, &theApp.m_sc.blockingTime, sizeof LONG, &dwLen,
#ifdef _NVR
		"L_NvrLivePort", COL_LONG, &theApp.m_sc.NvrLivePort, sizeof(LONG), &dwLen,
		"L_NvrSearchPort", COL_LONG, &theApp.m_sc.NvrSearchPort, sizeof(LONG), &dwLen,
#endif //_NVR
		"L_EncryptedPacket", COL_LONG, &theApp.m_sc.encryptedPacket, sizeof LONG, &dwLen,
		"L_EncryptedUserinfo", COL_LONG, &theApp.m_sc.encryptedUserinfo, sizeof LONG, &dwLen,
		"L_MinVID", COL_LONG, &theApp.m_sc.minVid, sizeof LONG, &dwLen,
		"L_MaxVID", COL_LONG, &theApp.m_sc.maxVid, sizeof LONG, &dwLen,
		"L_UseVID", COL_LONG, &theApp.m_sc.useVid, sizeof LONG, &dwLen,
		"L_DefaultNotAccess", COL_LONG, &theApp.m_sc.defNotAccess, sizeof LONG, &dwLen,
		"L_ServerLanguage", COL_LONG, &theApp.m_sc.serverlanguage, sizeof LONG, &dwLen);	//Hwang: 20151022

	if(RSP_OK == dwError)
	{
		if(theApp.m_sc.PollTime < 10) theApp.m_sc.PollTime = 10; // Poll Time 최소 10초로 한정
		//theApp.m_sc.TemplateFormat = UCBioAPI_TEMPLATE_FORMAT_UNION400;

		if(theApp.m_sc.accesslogdays < 0) theApp.m_sc.accesslogdays = 0;
		if(theApp.m_sc.accesslogdays > 5000) theApp.m_sc.accesslogdays = 5000;
		if(theApp.m_sc.eventlogdays < 0) theApp.m_sc.eventlogdays = 0;
		if(theApp.m_sc.eventlogdays > 5000) theApp.m_sc.eventlogdays = 5000;
		if(theApp.m_sc.cmddowndays < 0) theApp.m_sc.cmddowndays = 0;
		if(theApp.m_sc.cmddowndays > 5000) theApp.m_sc.cmddowndays = 5000;
		
		// 사진 로그 저장 경로 설정
		if(strlen(theApp.m_sc.PicturePath) > 0)
		{
			CreateDirectoryWithFullPath(theApp.m_sc.PicturePath);
		}
		else
		{
			CString strPicturePath;
			strPicturePath.Format("%sPicture", theApp.m_szInstallDir);
			CreateDirectoryWithFullPath(strPicturePath);
			CString strQuery;
			strQuery.Format("update tconfig set C_PicturePath = '%s'", strPicturePath);
			theApp.udbMain.dbExecuteQuery(strQuery);
			sprintf(theApp.m_sc.PicturePath, "%s", strPicturePath);
		}
		
		// 지문 이미지 저장 폴더 생성
		if(theApp.m_sc.IsAuthorizedFingerSave == TRUE || theApp.m_sc.IsUnAuthorizedFingerSave == TRUE)
		{
			if(strlen(theApp.m_sc.FingerPath) > 0)
			{
				CreateDirectoryWithFullPath(theApp.m_sc.FingerPath);
			}
			else 
			{
				CString strFingerPath;
				strFingerPath.Format("%sFingerprint", theApp.m_szInstallDir);
				CreateDirectoryWithFullPath(strFingerPath);
				CString strQuery;
				strQuery.Format("update tconfig set C_FingerPath = '%s'", strFingerPath);
				theApp.udbMain.dbExecuteQuery(strQuery);
				sprintf(theApp.m_sc.FingerPath, "%s", strFingerPath);
			}
		}
		


#ifdef _PEOPLE_COUNT
// 		dwError = theApp.udbMain.dbRecordRead("tPeopleCountConfig", 8, "",
// 			"L_DataProcess", COL_LONG, &theApp.m_sc.PeopleCount.DataProcess, sizeof LONG, &dwLen,
// 			"L_InColor", COL_LONG, &theApp.m_sc.PeopleCount.InOutColors[0], sizeof LONG, &dwLen,
// 			"L_OutColor", COL_LONG, &theApp.m_sc.PeopleCount.InOutColors[1], sizeof LONG, &dwLen,
// 			"L_Zone1Color", COL_LONG, &theApp.m_sc.PeopleCount.ZoneColors[0], sizeof LONG, &dwLen,
// 			"L_Zone2Color", COL_LONG, &theApp.m_sc.PeopleCount.ZoneColors[1], sizeof LONG, &dwLen,
// 			"L_AutoBatch", COL_LONG, &theApp.m_sc.PeopleCount.AutoBatch, sizeof LONG, &dwLen,
// 			"L_BatchTime", COL_LONG, &theApp.m_sc.PeopleCount.BatchTime, sizeof LONG, &dwLen,
// 			"L_ProcessDay", COL_LONG, &theApp.m_sc.PeopleCount.ProcessDay, sizeof LONG, &dwLen);
// 		
// 		if(dwError == RSP_NODATA)
// 		{
// 			theApp.m_sc.PeopleCount.DataProcess = 0;
// 			theApp.m_sc.PeopleCount.InOutColors[0] = RGB( 0x00, 0xFF, 0xFF );
// 			theApp.m_sc.PeopleCount.InOutColors[1] = RGB( 0xFF, 0x00, 0xFF );
// 			theApp.m_sc.PeopleCount.ZoneColors[0] = RGB( 0x00, 0xFF, 0xFF );
// 			theApp.m_sc.PeopleCount.ZoneColors[1] = RGB( 0xFF, 0x00, 0xFF );
// 			
// 			long longLen = 0;
// 			dwError = theApp.udbMain.dbRecordWrite("tPeopleCountConfig", 5,
// 				"L_DataProcess", COL_LONG, &theApp.m_sc.PeopleCount.DataProcess, sizeof(LONG),
// 				"L_InColor", COL_LONG, &theApp.m_sc.PeopleCount.InOutColors[0], sizeof(LONG),
// 				"L_OutColor", COL_LONG, &theApp.m_sc.PeopleCount.InOutColors[1], sizeof(LONG),
// 				"L_Zone1Color", COL_LONG, &theApp.m_sc.PeopleCount.ZoneColors[0], sizeof(LONG),
// 				"L_Zone2Color", COL_LONG, &theApp.m_sc.PeopleCount.ZoneColors[1], sizeof(LONG));
// 		}
#endif

#ifdef _NVR
		// NVR Config
		CString str;
		for(int i = 0; i < MAX_NVR_CHANNEL; i ++)
		{
			str.Format("where L_ChannelID=%d", i+1);
			BYTE retVal = theApp.udbMain.dbRecordRead("tNvrChannelConfig", 15, str,
	//			"L_ChannelID", COL_LONG, &d_ChannelID, sizeof(LONG), &dwLen,
				"L_IsActive", COL_LONG, &m_NvrConfig.camera_info[i].use, sizeof(LONG), &dwLen,
				"C_IpAddr", COL_VCHAR, m_NvrConfig.camera_info[i].ip, sizeof(m_NvrConfig.camera_info[i].ip), &dwLen,
				"L_Port", COL_LONG, &m_NvrConfig.camera_info[i].port, sizeof(LONG), &dwLen,
				"C_ConnectID", COL_VCHAR, m_NvrConfig.camera_info[i].id, sizeof(m_NvrConfig.camera_info[i].id), &dwLen,
				"C_ConnectPwd", COL_VCHAR, m_NvrConfig.camera_info[i].pwd, sizeof(m_NvrConfig.camera_info[i].pwd), &dwLen,
				"L_ImageX", COL_LONG, &m_NvrConfig.camera_info[i].width, sizeof(LONG), &dwLen,
				"L_ImageY", COL_LONG, &m_NvrConfig.camera_info[i].height, sizeof(LONG), &dwLen,
				"L_FPS", COL_LONG, &m_NvrConfig.camera_info[i].fps, sizeof(LONG), &dwLen,
				"L_BPS", COL_LONG, &m_NvrConfig.camera_info[i].bps, sizeof(LONG), &dwLen,
				"C_Uri", COL_VCHAR, m_NvrConfig.camera_info[i].uri, sizeof(m_NvrConfig.camera_info[i].uri), &dwLen,
				"C_MediaUri", COL_VCHAR, m_NvrConfig.camera_info[i].media_uri, sizeof(m_NvrConfig.camera_info[i].media_uri), &dwLen,
				"C_MediaAddr", COL_VCHAR, m_NvrConfig.camera_info[i].media_addr, sizeof(m_NvrConfig.camera_info[i].media_addr), &dwLen,
				"L_PreRecord", COL_LONG, &m_NvrConfig.pre_record[i], sizeof(LONG), &dwLen,
				"L_PostRecord", COL_LONG, &m_NvrConfig.post_record[i], sizeof(LONG), &dwLen,
				"L_RecType", COL_LONG, &m_NvrConfig.use_full_record[i], sizeof(LONG), &dwLen);

			if(retVal == RSP_ERROR)
			{
				return FALSE;
			}
		}
#endif	//_NVR
	

#ifdef _UNIS4	//hwang: 20151022 => 서버의 Language 파일을 실시간으로 반영하기 위함.
		/* 사용 안함
		if(nLanguage != theApp.m_sc.serverlanguage)
		{
			CString strPath;
			// 필요 텍스트 읽기(메일 내용 생성위해 필요함 ==> 실패시 그냥 진행)
			CUCMultiLang *pMultiLang = new CUCMultiLang();
			strPath.Format("%s\\config\\Language.xls", theApp.m_szInstallDir);
			
			FILE *pf = fopen (strPath, "rb");
			if(pf == NULL)
			{
				message_write("Failed to initialize the language file");
			}
			else fclose(pf);
			
			pMultiLang->FreeItem();	//기존것을 지우고 처리함.
			
			//pMultiLang->Load(strPath, nLanguage);
			pMultiLang->Load_Libxl(strPath, nLanguage);

			theApp.GetString((void*)pMultiLang);
			SAFE_DELETE(pMultiLang);
		}
		*/
#endif	//_UNIS4

		// FingerOrder 문제있으면 기본값으로 대치함(2017.06.16 by kks)
		if(strlen(theApp.m_sc.fingerOrder) != 10 || !memcmp(theApp.m_sc.fingerOrder, " ", 1)) strcpy(theApp.m_sc.fingerOrder, DEF_FINGER_ORDER);
		
		return TRUE;
	}
	else
	{
		message_output(theApp.udbMain.ErrorString("[R:tConfig] Fail to get Config.!!!"));
	}
	return FALSE;
}

bool CMainFrame::GetMailConfig()
{
	bool bResult = true;
	DWORD	dwLen;

	BYTE retVal = theApp.udbMain.dbRecordRead("tMailConfig", 25, "",
		"L_MailFlag", COL_LONG, &theApp.m_sc.nMailFlag, sizeof(LONG), &dwLen,
		"C_MailServer", COL_VCHAR, theApp.m_sc.sMailServer, sizeof(theApp.m_sc.sMailServer), &dwLen,
		"L_MailPort", COL_LONG, &theApp.m_sc.nMailPort, sizeof(LONG), &dwLen,
		"C_MailID", COL_VCHAR, theApp.m_sc.sMailID, sizeof(theApp.m_sc.sMailID), &dwLen,
		"C_MailPWD", COL_VCHAR, theApp.m_sc.sMailPWD, sizeof(theApp.m_sc.sMailPWD), &dwLen,
		"C_MailSender", COL_VCHAR, theApp.m_sc.sMailSender, sizeof(theApp.m_sc.sMailSender), &dwLen,
		"C_MailFROM", COL_VCHAR, theApp.m_sc.sMailFROM, sizeof(theApp.m_sc.sMailFROM), &dwLen,
		"C_MailTO", COL_VCHAR, theApp.m_sc.sMailTO, sizeof(theApp.m_sc.sMailTO), &dwLen,
		"C_MailCC", COL_VCHAR, theApp.m_sc.sMailCC, sizeof(theApp.m_sc.sMailCC), &dwLen,
		"C_MailBCC", COL_VCHAR, theApp.m_sc.sMailBCC, sizeof(theApp.m_sc.sMailBCC), &dwLen,
		"L_Disconnect", COL_LONG, &theApp.m_sc.nDisconnect, sizeof(LONG), &dwLen,
		"L_CoverOpen", COL_LONG, &theApp.m_sc.nCoverOpen, sizeof(LONG), &dwLen,
		"L_DoorPick", COL_LONG, &theApp.m_sc.nDoorPick, sizeof(LONG), &dwLen,
		"L_NotClose", COL_LONG, &theApp.m_sc.nNotClose, sizeof(LONG), &dwLen,
		"L_LockError", COL_LONG, &theApp.m_sc.nLockError, sizeof(LONG), &dwLen,
		"L_Emergency", COL_LONG, &theApp.m_sc.nEmergency, sizeof(LONG), &dwLen,
		"L_External", COL_LONG, &theApp.m_sc.nExternal, sizeof(LONG), &dwLen,
		"L_Blacklist", COL_LONG, &theApp.m_sc.nBlacklist, sizeof(LONG), &dwLen,
		"L_CounterError", COL_LONG, &theApp.m_sc.nCounterError, sizeof(LONG), &dwLen,
//		"L_TailGateError", COL_LONG, &theApp.m_sc.nTailGateError, sizeof(LONG), &dwLen,
		"L_MatchingFail", COL_LONG, &theApp.m_sc.nMatchingFail, sizeof(LONG), &dwLen,
		"L_AttachPicture", COL_LONG, &theApp.m_sc.nAttachPicture, sizeof(LONG), &dwLen,
		"L_Security", COL_LONG, &theApp.m_sc.nSecurity, sizeof(LONG), &dwLen,
		"L_DuressFinger", COL_LONG, &theApp.m_sc.nDuress, sizeof(LONG), &dwLen,
		"L_ACU", COL_LONG, &theApp.m_sc.nACU, sizeof(LONG), &dwLen,
		"L_NoPermission", COL_LONG, &theApp.m_sc.nNoPermission, sizeof(LONG), &dwLen
		); // ACU Alarm
	
	if(retVal != RSP_OK)
	{
		bResult = false;
		message_output(theApp.udbMain.ErrorString("[R:tMailConfig] Fail to get Mail_Config.!!!"));
	}

#ifdef _DEBUG
	ACU_MAIL_AUTHORITY acuMail;
	memcpy(&acuMail, &theApp.m_sc.nACU, sizeof(theApp.m_sc.nACU));
#endif
	
	return bResult;
}

void CMainFrame::RefreshMailConfig()
{
	if(!g_pMailThread) return;
	g_pMailThread->RemoveAllMailList(); // 기존 대기 메일 모두 삭제

	if(GetMailConfig())
	{
		TIME_INFO	ti;
		MakeTimeInfo((BYTE*)&ti);
		if(g_pMailThread) g_pMailThread->AddAdminMailList(theApp.strTestSubject, 0, 0, "", ti, false);	
	}
	return;
}

void CMainFrame::MailingProcess(long cid, long tid, long param1, long logClass, long logDetail, TIME_INFO ti, ALARM_DATA* acuAlarm)
{
	if(theApp.m_sc.nMailFlag == 0) return;
	bool bMailFlag = true;
	// 메일 문구 생성 및 메일 리스트 추가
	CString strDetail("");
	CString strUser("");
	CString strRemark("");
	bool bPicture = false;
	long uid = 0;

	long SensorNo = 0;
	
	if(logClass == 6) 
	{
		SensorNo = LOBYTE(logDetail);
		logDetail = HIBYTE(logDetail);
	}

	switch(logDetail)
	{
	case 11: // 단절
		if(theApp.m_sc.nDisconnect) strDetail = theApp.strDetail11;
		else bMailFlag = false;
		break;
	case 15: // 분리
		if(theApp.m_sc.nCoverOpen) strDetail = theApp.strDetail15;
		else bMailFlag = false;
		break;
	case 25: // 침입
		if(theApp.m_sc.nDoorPick) strDetail = theApp.strDetail25;
		else bMailFlag = false;
		break;
	case 26: // 방치
		if(theApp.m_sc.nNotClose) strDetail = theApp.strDetail26;
		else bMailFlag = false;
		break;
	case 39: // 블랙리스트
		uid = param1;
		bPicture = true;  // Log성 메일(사진 첨부함)
		if(theApp.m_sc.nBlacklist) strDetail = theApp.strDetail39;
		else bMailFlag = false;
		break;
	case 41: // 화재 시작
		if(theApp.m_sc.nEmergency) strDetail = theApp.strDetail41;
		else bMailFlag = false;
		break;
	case 42: // 화재 종료
		if(theApp.m_sc.nEmergency) strDetail = theApp.strDetail42;
		else bMailFlag = false;
		break;
	case 43: // 패닉 시작
		if(theApp.m_sc.nEmergency) strDetail = theApp.strDetail43;
		else bMailFlag = false;
		break;
	case 44: // 패닉 종료
		if(theApp.m_sc.nEmergency) strDetail = theApp.strDetail44;
		else bMailFlag = false;
		break;
	case 45: // 비상 시작
		if(theApp.m_sc.nEmergency) strDetail = theApp.strDetail45;
		else bMailFlag = false;
		break;
	case 46: // 비상 종료
		if(theApp.m_sc.nEmergency) strDetail = theApp.strDetail46;
		else bMailFlag = false;
		break;
	case 48: // 협박지문
		if(theApp.m_sc.nDuress) strDetail = theApp.strDetail49;
		else bMailFlag = false;
		uid = param1;
		break;
	case 51: // 외부신호1 시작
		if(theApp.m_sc.nExternal) strDetail = theApp.strDetail51;
		else bMailFlag = false;
		break;
	case 52: // 외부신호1 종료
		if(theApp.m_sc.nExternal) strDetail = theApp.strDetail52;
		else bMailFlag = false;
		break;
	case 53: // 외부신호2 시작
		if(theApp.m_sc.nExternal) strDetail = theApp.strDetail53;
		else bMailFlag = false;
		break;
	case 54: // 외부신호2 종료
		if(theApp.m_sc.nExternal) strDetail = theApp.strDetail54;
		else bMailFlag = false;
		break;
	case 55: // 외부신호3 시작
		if(theApp.m_sc.nExternal) strDetail = theApp.strDetail55;
		else bMailFlag = false;
		break;
	case 56: // 외부신호3 종료
		if(theApp.m_sc.nExternal) strDetail = theApp.strDetail56;
		else bMailFlag = false;
		break;
	case 57: // 외부신호4 시작
		if(theApp.m_sc.nExternal) strDetail = theApp.strDetail57;
		else bMailFlag = false;
		break;
	case 58: // 외부신호4 종료
		if(theApp.m_sc.nExternal) strDetail = theApp.strDetail58;
		else bMailFlag = false;
		break;
	case 70: // 피플카운트 센서 이상
		if(theApp.m_sc.nCounterError) strDetail = theApp.strDetail70;
		else bMailFlag = false;
		break;
	case 71: // 피플카운트 센서 이상 해제
		if(theApp.m_sc.nCounterError) strDetail = theApp.strDetail71;
		else bMailFlag = false;
		break;
	case 401: // open/close by user
	case 403: // open/close by auto
	case 407: // open/close by remote
	case 409: // open/close by keyswitch
		if(theApp.m_sc.nACU > 0)
		{
#ifdef _UNIS4

			BOOL ret = CheckACUMailAuthority(logClass);
			if(ret)
			{
				CString str;
				str.Format("%s_%d", "TDC_ACU_ALARM_BASE", logDetail);
				if(acuAlarm->Qualifier == 1)
					strDetail.Format("%s %s",theApp.m_pMultiLang->GetTextItem("TDS_OPEN"), theApp.m_pMultiLang->GetTextItem(str.GetBuffer(0)));
				else 
					if(acuAlarm->Qualifier == 3) strDetail.Format("%s %s",theApp.m_pMultiLang->GetTextItem("TDS_CLOSE"), theApp.m_pMultiLang->GetTextItem(str.GetBuffer(0)));
				else 
					strDetail.Format("%s %s", NONE_DEFINED, theApp.m_pMultiLang->GetTextItem(str.GetBuffer(0)));
			}
			else
			{
				bMailFlag = false;
			}
#else
			if(acuAlarm->Qualifier == 1) 
				strDetail.Format("%s %s",theApp.m_pMultiLang->GetTextItem(TDS_OPEN), theApp.m_pMultiLang->GetTextItem(TDC_ACU_ALARM_BASE+logDetail));
			else 
				if(acuAlarm->Qualifier == 3) strDetail.Format("%s %s",theApp.m_pMultiLang->GetTextItem(TDS_CLOSE), theApp.m_pMultiLang->GetTextItem(TDC_ACU_ALARM_BASE+logDetail));
			else 
				strDetail.Format("%s %s", NONE_DEFINED, theApp.m_pMultiLang->GetTextItem(TDC_ACU_ALARM_BASE+logDetail));
#endif
		}
		else
		{
			bMailFlag = false;
		}
		break;	
	default : // 기타 메일 전송 않함
		bMailFlag = false;
		break;

	}
	if(logDetail >= 100 && logDetail < 800)
	{
		if(theApp.m_sc.nACU)
		{
			switch(logDetail) 
			{
			case 401: // open/close by user
			case 403: // open/close by auto
			case 407: // open/close by remote
			case 409: // open/close by keyswitch
				break;
			default:
				{
#ifdef _UNIS4
					CString str;
					str.Format("%s_%d", "TDS_MCP040_ALARM", logDetail);
					strDetail = theApp.m_pMultiLang->GetTextItem(str.GetBuffer(0));
					bMailFlag = true;
#else
					strDetail = theApp.m_pMultiLang->GetTextItem(TDC_ACU_ALARM_BASE+logDetail);
					bMailFlag = true;
#endif
				}

			}
		}
		else
		{
			bMailFlag = false;
		}		
	}	

	if(bMailFlag)
	{
		if(logDetail == 70 || logDetail == 71) // 센서 위치 얻음
		{
			CString strQ;
			char ZoneName[SIZE_NAME+1] = {0,}; long len;

			strQ.Format("where L_TID = %d and L_Zone = %d", tid, SensorNo);
			theApp.udbMain.dbRecordRead("iZoneInfo", 1, strQ, 
				"C_Name", COL_VCHAR, ZoneName, sizeof(ZoneName), &len);
			strRemark.Format("[Sensor Info] %d : %s", SensorNo, ZoneName);
		}
		if(g_pMailThread) g_pMailThread->AddAdminMailList(strDetail, tid, uid, strRemark, ti, bPicture);
	}
}

void CMainFrame::DeleteMemoryPools()
{
	if(m_pUser)	m_pUser->Clear();
	if(m_pTerminal) m_pTerminal->Clear();
	if(m_pBranch) m_pBranch->Clear();
}

void CMainFrame::TerminateThreads()
{
	SAFE_DELETE(m_pAuthThread);
	SAFE_DELETE(m_pWorkerThread);
	SAFE_DELETE(m_pCmdDownThread);
//	SAFE_DELETE(m_pNTServiceThread);
//	SAFE_DELETE(m_pTrafficThread);

	//MobileKey
	SAFE_DELETE(m_pMobileKeyProcessor);
//	SAFE_DELETE(g_pMobileKeyProcessor);
}

///////////////////////////////////////////////////////////////////////////
//
//	AllocUserData()
//	사용자 정보를 메모리 DB로 구성한다.
//
///////////////////////////////////////////////////////////////////////////
bool CMainFrame::ChangeUserInfo(DWORD dwJob, long UserID, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2/*BOOL ChangeFinger, BOOL ChangeRFID*/, DWORD *pImkeyStatus)	//2016.02.19 황덕하 : Imkey 발급후 상태를 받기 위한 처리
{
	// CHANGED_USERDATA_PROPERTY 구조체는 현재 사용하지 않느다.
	
	bool bResult = true;
	UCBioAPI_RETURN ret = 0;
	
	USER_DATA UserData; memset(&UserData, 0, sizeof(USER_DATA));
	DWORD	dwLen = 0;
	
	//	if(theApp.udbMain.fConnSvr == false) DBReconnect();
	
	if(dwJob == JOB_PROC_DELETE)
	{
// 		//모바일키 폐기 요청
// 	    USER_DATA *pUserData = m_pUser->GetUserWithID(UserID);
// 		if(pUserData != NULL)
// 		{
// 			if(pUserData->UserInfo.PropertyEx.mobilekey == 1)
// 			{
// 				char sKeyNo[18 + 1] = {0,};
// 				memcpy(&sKeyNo, &pUserData->UserInfo.ImkeyInfo.KeyNo, sizeof(pUserData->UserInfo.ImkeyInfo.KeyNo));
// 				if(strlen(sKeyNo) > 0)
// 				{
// 					m_pMobileKeyProcessor->MobileKeyDiscard(sKeyNo);
// 				}
// 			}
// 		}
// 		//~
		
		m_pUser->Delete(UserID);
		m_pRFID->Delete(UserID);		

#ifndef _DYNAMIC_MATCHING
		UCBioAPI_RemoveUserFromFastSearchDB(m_hUCBioAPI, UserID);

		CString strMsg;
		strMsg.Format("[JOB_PROC_DELETE, RemoverUserfinger] pUser ID:%d", UserID);
		message_output(strMsg); //by cider
#endif

// #ifdef _CMD_PROCESS	//2015-12-10	황덕하
// 		UserData.UserInfo.UserID = UserID;
// 		UpdateUserToCmdProcess(3, &UserData);
// #endif	//_CMD_PROCESS
		

		return bResult;
	}
	
	char szQuery[1024];
	sprintf(szQuery, "On (a.L_ID = b.L_UID) where a.L_ID = %d", UserID);
	
	long	IsIdentify = 0;
	
	//Mobile Key
	byte d_uuid[SIZE_UUID] = {0,};								long l_uuid;
	char d_mobilephone[SIZE_MOBILEPHONE + 1] = {0,};			long l_mobilephone;
	char d_countrycode[SIZE_COUNTRYCODE + 1] = {0,};			long l_countrycode;
	long d_mobile_keytype = 0;									long l_mobile_keytype;
	char d_imkeyperiod[12*2 + 1] = {0,};				long l_imkeyperiod;
	char d_keyno[18 + 1] = {0,};								long l_keyno;
	long d_nowissue = 0;										long l_nowissue;

	char szUserName[SIZE_USER_NAME+1];
	char szUserUnique[SIZE_USER_UNIQUEID+1];
	char szTerminalPwd[SIZE_TERMINAL_PWD+1];

	DWORD dwError = theApp.udbMain.dbRecordRead("tUser a left outer join iUserMobileKey b", 28, szQuery,		//MobileKey 19->26
		"a.L_Id", COL_LONG, &UserData.UserInfo.UserID, sizeof LONG, &dwLen,
		"a.C_Name", COL_VCHAR, szUserName, sizeof szUserName, &dwLen,
		"a.C_Unique", COL_VCHAR, szUserUnique, sizeof szUserUnique, &dwLen,
		"a.L_Type", COL_LONG, &UserData.UserInfo.UserType, sizeof LONG, &dwLen,
		"a.L_AuthValue", COL_LONG, &UserData.UserInfo.AuthValue, sizeof LONG, &dwLen,
		"a.C_AccessGroup", COL_CHAR, UserData.UserInfo.Authority.AccessGroup, sizeof UserData.UserInfo.Authority.AccessGroup, &dwLen,
		"a.L_OptDateLimit", COL_LONG, &UserData.UserInfo.Authority.OptDateLimint, sizeof LONG, &dwLen,
		"a.C_DateLimit", COL_CHAR, UserData.UserInfo.Authority.DateLimit, sizeof UserData.UserInfo.Authority.DateLimit, &dwLen,
		"a.C_Password", COL_VCHAR, szTerminalPwd, sizeof szTerminalPwd, &dwLen,
		"a.L_Identify", COL_LONG, &IsIdentify, sizeof LONG, &dwLen,
		"a.L_VerifyLevel", COL_LONG, &UserData.AuthData.VerifyLevel, sizeof LONG, &dwLen,
		"a.C_PassbackStatus", COL_CHAR, UserData.UserInfo.PassbackStatus, sizeof UserData.UserInfo.PassbackStatus, &dwLen,
		"a.C_PassbackTime", COL_CHAR, UserData.UserInfo.PassbackTime, sizeof UserData.UserInfo.PassbackTime, &dwLen,
		"a.L_IsNotice", COL_LONG, &UserData.UserInfo.IsMessage, sizeof LONG, &dwLen,
		"a.C_Notice", COL_VCHAR, UserData.UserInfo.Message, sizeof UserData.UserInfo.Message, &dwLen,
		"a.L_BlackList", COL_LONG, &UserData.UserInfo.IsBlackList, sizeof LONG, &dwLen,
		"a.L_ExceptPassback", COL_LONG, &UserData.UserInfo.exceptPassback, sizeof LONG, &dwLen,
		"a.L_FaceIdentify", COL_LONG, &UserData.UserInfo.Face1toN, sizeof LONG, &dwLen,
		"a.L_IrisIdentify", COL_LONG, &UserData.UserInfo.Iris1toN, sizeof LONG, &dwLen,
		"a.B_DuressFinger", COL_LVBINARY, UserData.UserInfo.DuressFinger, sizeof(UserData.UserInfo.DuressFinger), &dwLen,
		"a.L_Partition", COL_LONG, &UserData.UserInfo.Partition, sizeof LONG, &dwLen,
		//MobileKey
		"b.L_NowIssue", COL_LONG, &d_nowissue, sizeof(LONG), &l_nowissue,
		"b.B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid,
		"b.C_MobilePhone", COL_VCHAR, d_mobilephone, sizeof(d_mobilephone), &l_mobilephone,
		"b.C_CountryCode", COL_VCHAR, d_countrycode, sizeof(d_countrycode), &l_countrycode,
		"b.L_KeyType", COL_LONG, &d_mobile_keytype, sizeof(LONG), &l_mobile_keytype,
		"b.C_ImkeyPeriod", COL_CHAR, d_imkeyperiod, sizeof(d_imkeyperiod), &l_imkeyperiod,
		"b.C_KeyNo", COL_VCHAR, d_keyno, sizeof(d_keyno), &l_keyno);

	if(dwJob == JOB_PROC_INSERT || dwJob == JOB_PROC_MODIFY || dwJob == JOB_PROC_BLACKLIST || dwJob == JOB_PROC_RELEASE)
	{
		if(RSP_OK == dwError)
		{
			if(theApp.m_bDebugMessage)
				message_output("[ChangeUserInfo] Read User OK");

			if(theApp.m_sc.encryptedUserinfo)
			{
				DecrytoString( UserData.UserInfo.Name, szUserName);
				DecrytoString( UserData.UserInfo.UniqueID, szUserUnique);
				DecrytoString(UserData.AuthData.Password, szTerminalPwd);
			}
			else
			{
				_snprintf(UserData.UserInfo.Name, SIZE_NAME, szUserName);
				_snprintf(UserData.UserInfo.UniqueID, SIZE_UNIQUEID, szUserUnique);
				_snprintf(UserData.AuthData.Password, SIZE_PASSWORD, szTerminalPwd);
			}

			strcpy(UserData.UserInfo.Office, NONE_DEFINED);
			strcpy(UserData.UserInfo.Post, NONE_DEFINED);
			strcpy(UserData.UserInfo.authCode, NONE_DEFINED);

#if 1	//인증수단 확장
			BYTE byData[2];				memset(byData, 0x00, sizeof(byData));
			USER_PROPERTY up;			memset(&up, 0x00, sizeof(up));
			USER_PROPERTY_EX up_ex;		memset(&up_ex, 0x00, sizeof(up_ex));
			memcpy(byData, &UserData.UserInfo.AuthValue, sizeof(byData));
			memcpy(&up, &byData[0], sizeof(USER_PROPERTY));
			memcpy(&up_ex, &byData[1], sizeof(USER_PROPERTY_EX));
			memcpy(&UserData.UserInfo.Property, &up, sizeof(USER_PROPERTY));
			memcpy(&UserData.UserInfo.PropertyEx, &up_ex, sizeof(USER_PROPERTY_EX));
#endif

			CString strQ;
			strQ.Format("where L_UID = %d", UserData.UserInfo.UserID);
			if(UserData.UserInfo.UserType == 0) // 사원
			{
				theApp.udbMain.dbRecordRead("tEmploye", 3, strQ,	
					"C_Office", COL_VCHAR, UserData.UserInfo.Office, sizeof(UserData.UserInfo.Office), &dwLen,
					"C_Post", COL_VCHAR, UserData.UserInfo.Post, sizeof(UserData.UserInfo.Post), &dwLen,
					"C_Authority", COL_CHAR, UserData.UserInfo.authCode, sizeof(UserData.UserInfo.authCode), &dwLen);
			}
			else // 방문객
			{
				theApp.udbMain.dbRecordRead("tVisitor", 2, strQ, 
					"C_Office", COL_VCHAR, UserData.UserInfo.Office, sizeof(UserData.UserInfo.Office), &dwLen,
					"C_Post", COL_VCHAR, UserData.UserInfo.Post, sizeof(UserData.UserInfo.Post), &dwLen);
			}
			

			//모바일키
			if(up_ex.mobilekey == 1)	//인증수단에 모바일키가 있다면
			{
				CString strTemp, strStartDate, strEndDate;
				strTemp = d_imkeyperiod;
				if( strlen(strTemp) > 0 )
				{
					strStartDate = strTemp.Mid(0, 12);
					strEndDate = strTemp.Mid(12, 12);
				}

				//사용자의 모바일키 출입기간을 메모리사용자에도 적용
				
				// 					//DB에도 적용
				// 					sprintf(szQuery, "where L_ID = %d", UserData.UserInfo.UserID);
				// 					theApp.udbMain.dbRecordUpdate("tUser", 1, szQuery,
				// 						"C_TempImkeyPeriod", COL_VCHAR, d_imkeyperiod, strlen(d_imkeyperiod));					
				
				SEND_MOBILEKEY_TO_USER_INFO stSendMobileKeyUserInfo;
				memset(&stSendMobileKeyUserInfo, 0, sizeof(SEND_MOBILEKEY_TO_USER_INFO));
				
				stSendMobileKeyUserInfo.nType = d_mobile_keytype;
				strcpy(stSendMobileKeyUserInfo.szCountryCode, d_countrycode);
				strcpy(stSendMobileKeyUserInfo.szEndDay, strEndDate);
				//strcpy(stSendMobileKeyUserInfo.szMobileAdminPwd, "1111");
				strcpy(stSendMobileKeyUserInfo.szPhoneNo, d_mobilephone);
				strcpy(stSendMobileKeyUserInfo.szStartDay, strStartDate);
				sprintf(stSendMobileKeyUserInfo.szUserid, "%d", UserData.UserInfo.UserID);
				strcpy(stSendMobileKeyUserInfo.szUserName, UserData.UserInfo.Name);	

				memcpy(&UserData.UserInfo.ImkeyInfo.UUID, d_uuid, sizeof(d_uuid));
				strcpy(UserData.UserInfo.ImkeyInfo.KeyNo, d_keyno);
								
				//if(strlen(d_uuid) <= 0)	//UUID가 없다면...... 신규 발급 (무조건 폐기하고 새로 발급만 가능)
				if( (strlen((char *)d_uuid) == 0 || d_uuid == NULL) && (d_nowissue == 1) && (strlen(d_mobilephone) > 0)  && (strlen(d_imkeyperiod) > 0) )	//UUID가 없다면...... 신규 발급 (무조건 폐기하고 새로 발급만 가능)
				{
					DWORD dwStatus = m_pMobileKeyProcessor->GetStatus();
					if(dwStatus == STATUS_MOBILE_KEY_NORMAL)	//관리자로그인, 서버키 처리까지 완료되었다면
					{
						DWORD dwRet = m_pMobileKeyProcessor->SendMobileKeyToUser(&UserData, &stSendMobileKeyUserInfo);
						*pImkeyStatus = dwRet;
					}
					else
					{
						if (pImkeyStatus != NULL)		// 모바일 카드 발급되지 않은 상태에서 사용자 업로드 시 UNIS서버 죽는 현상 181105 otk
							*pImkeyStatus = dwStatus;
					}
				}
			}
			//~
			
#if 0	//인증수단 확장 : 위에서 이미 처리함
			GetUserPropertyFromAuthType(UserData.UserInfo.AuthType, &UserData.UserInfo.Property);
			UserData.UserInfo.Property.identify = IsIdentify;
#endif
			
			char	d_textfir[SIZE_FINGER+1]={0,}; long l_textfir = 0;
			long	IsWideChar = 0;
			UCBioAPI_INPUT_FIR InputFIR; memset(&InputFIR, 0, sizeof(UCBioAPI_INPUT_FIR));
			UCBioAPI_FIR_TEXTENCODE TextFIR; memset(&TextFIR, 0, sizeof(UCBioAPI_FIR_TEXTENCODE));
			RFID_INFO RFID;
			
			DWORD dwError;
			
			sprintf(szQuery, "where L_UID = %d", UserID);
			
			if(UserData.UserInfo.Property.finger)
			{
				dwError = theApp.udbMain.dbRecordRead("iUserFinger", 2, szQuery,
					"L_IsWideChar", COL_LONG, &IsWideChar, sizeof LONG, &dwLen,
					"B_TextFIR", COL_LVBINARY, d_textfir, sizeof(d_textfir), &l_textfir);
				if(RSP_OK == dwError)
				{
					if(l_textfir > 0 && UserData.UserInfo.Property.identify)
					{
#ifdef _DYNAMIC_MATCHING
						BYTE* pTextFIR = (BYTE*)new BYTE[l_textfir];
						memset(pTextFIR, 0, l_textfir);
						memcpy(pTextFIR, d_textfir, l_textfir);
						UserData.AccessData.pUserFinger = pTextFIR;
						UserData.AccessData.dwFingerSize = l_textfir;
#else
						TextFIR.IsWideChar = IsWideChar;
						TextFIR.TextFIR = (UCBioAPI_CHAR_PTR)d_textfir;
						InputFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
						InputFIR.InputFIR.TextFIR = &TextFIR;
#endif
					}
				}
			}
			
			if(dwJob != JOB_PROC_INSERT) //메모리에 사용자 정보가 없을경우 추가로 변경함 2016.07.25 
			{
				USER_DATA* pUserData = m_pUser->GetUserWithID(UserData.UserInfo.UserID);
				if(pUserData == NULL) dwJob = JOB_PROC_INSERT;
			}

			switch(dwJob)
			{
				case JOB_PROC_INSERT:
				{
					CString strMsg;
					strMsg.Format("[ChangeUserInfo] UserData ID:%d, Name:%s", UserData.UserInfo.UserID, UserData.UserInfo.Name);
					if(theApp.m_bDebugMessage)
						message_output(strMsg);
					
					USER_DATA* pUser = m_pUser->Add(&UserData);
				
					strMsg.Format("[ChangeUserInfo] pUser ID:%d, Name:%s", pUser->UserInfo.UserID, pUser->UserInfo.Name);
					if(theApp.m_bDebugMessage)
						message_output(strMsg);

// #ifdef _CMD_PROCESS	//2015-12-10	황덕하
// 					UpdateUserToCmdProcess(1, &UserData);	//Add
// #endif	//_CMD_PROCESS


					if(l_textfir > 0 && UserData.UserInfo.Property.finger && UserData.UserInfo.Property.identify)
					{
#ifndef _DYNAMIC_MATCHING
						ret = AddFIRToFastSearchEngine(m_hUCBioAPI, &InputFIR, UserID, NULL); 
						strMsg.Format("[JOB_PROC_INSERT, AddUserfinger] pUser ID:%d", UserID);
						message_output(strMsg); //by cider
#endif
					}
					if(UserData.UserInfo.Property.card || UserData.UserInfo.Property.cardid || UserData.UserInfo.Property.fpcard)
					{
						dwError = theApp.udbMain.dbFetchRead("iUserCard", 1, szQuery, "C_CardNum", COL_CHAR, RFID.szRFID, sizeof RFID.szRFID, &dwLen);
						if(RSP_OK == dwError)
						{
							while(theApp.udbMain.dbFetchGet() == RSP_OK)
							{
								RFID.UserID = UserID;
								m_pRFID->Add(&RFID);
							}
						}
						theApp.udbMain.dbFetchEnd();
					}
					break;
				}
				case JOB_PROC_MODIFY:
				case JOB_PROC_BLACKLIST:
				case JOB_PROC_RELEASE:
				{
					UCBioAPI_RETURN ret;
					m_pUser->Modify(&UserData);
// #ifdef _CMD_PROCESS	//2015-12-10	황덕하
// 					UpdateUserToCmdProcess(2, &UserData);	//Modify
// #endif	//_CMD_PROCESS


#ifndef _DYNAMIC_MATCHING
					ret = UCBioAPI_RemoveUserFromFastSearchDB(m_hUCBioAPI, UserID);
					
					if(l_textfir > 0 && UserData.UserInfo.Property.identify && UserData.UserInfo.Property.finger)
					{
						ret = AddFIRToFastSearchEngine(m_hUCBioAPI, &InputFIR, UserID, NULL);
						CString strMsg;
						strMsg.Format("[JOB_PROC_MODIFY, AddUserfinger] pUser ID:%d", UserID);
						message_output(strMsg); //by cider
					}
#endif
					if(UserData.UserInfo.Property.card  || UserData.UserInfo.Property.cardid || UserData.UserInfo.Property.fpcard)
					{
						m_pRFID->Delete(UserID);
						dwError = theApp.udbMain.dbFetchRead("iUserCard", 1, szQuery, "C_CardNum", COL_CHAR, RFID.szRFID, sizeof RFID.szRFID, &dwLen);
						if(RSP_OK == dwError)
						{
//							if(UserData.UserInfo.Property.card) // 모든 카드사용자 pool에 추가함 by kks
							while(theApp.udbMain.dbFetchGet() == RSP_OK)
							{
								RFID.UserID = UserID;
								m_pRFID->Add(&RFID);
							}
						}
						theApp.udbMain.dbFetchEnd();
					}
					break;
				}
			}
		}
		else if(RSP_NODATA == dwError)
		{
			message_output("[ChangeUserInfo] Read User Fail (No Data)");
		}
		else
		{
			message_output("[ChangeUserInfo] Read User Fail");
		}
	}
	return bResult;
}

BOOL CMainFrame::ChangeTerminalInfo(DWORD dwJob, long TerminalID)
{
	BOOL bResult = TRUE;
	
	TERMINAL_INFO TerminalInfo;
	memset(&TerminalInfo, 0, sizeof(TERMINAL_INFO));
	DWORD dwError, dwLen;
	long    d_AuthType = 0;
	
	char d_FirmwareVer[SIZE_VERSION + 1] = {0,};

	//	if(theApp.udbMain.fConnSvr == false) DBReconnect();
	
	if(dwJob == JOB_PROC_DELETE)
	{
		m_pTerminal->Delete(TerminalID);
		CTerminalSocket* pObject = m_pTerminalPool->FindWithID(TerminalID);
		if(pObject) m_pTerminalPool->DeleteSocket(pObject);

		// MCP040 Reader 정보 삭제
		CString str;
		str.Format("delete from iPassback where L_TID=%d", TerminalID);
		theApp.udbMain.dbExecuteQuery(str);

		return bResult;
	}
	
	TerminalInfo.tzIndex = 0xFFFFFFFF;
	TerminalInfo.tzBias = 0xFFFFFFFF;
	memset(TerminalInfo.tzKeyName, 0, sizeof(TerminalInfo.tzKeyName));
	
	char szQuery[1024];
	sprintf(szQuery, "where L_ID = %d", TerminalID);

	dwError = theApp.udbMain.dbRecordRead("tTerminal", 16, szQuery,
		"L_Id", COL_LONG, &TerminalInfo.TerminalID, sizeof LONG, &dwLen,
		"L_Passback", COL_LONG, &TerminalInfo.PassbackLevel, sizeof LONG, &dwLen,
		"C_AreaIn", COL_CHAR, TerminalInfo.AreaIn, sizeof TerminalInfo.AreaIn, &dwLen,
		"C_AreaOut", COL_CHAR, TerminalInfo.AreaOut, sizeof TerminalInfo.AreaOut, &dwLen,
		"C_Office", COL_VCHAR, TerminalInfo.officeCode, sizeof TerminalInfo.officeCode, &dwLen,
		"L_FnWork", COL_LONG, &TerminalInfo.fnWork, sizeof LONG, &dwLen,
		"L_FnMeal", COL_LONG, &TerminalInfo.fnMeal, sizeof LONG, &dwLen,
		"L_FnSchool", COL_LONG, &TerminalInfo.fnSchool, sizeof LONG, &dwLen,
		"L_InstallType", COL_LONG, &TerminalInfo.install, sizeof LONG, &dwLen,
		"L_tzUseFlag", COL_LONG, &TerminalInfo.tzUseFlag, sizeof LONG, &dwLen,
		"L_tzIndex", COL_LONG, &TerminalInfo.tzIndex, sizeof DWORD, &dwLen,
		"L_tzBias", COL_LONG, &TerminalInfo.tzBias, sizeof LONG, &dwLen,
		"C_tzKeyName", COL_VCHAR, TerminalInfo.tzKeyName, sizeof TerminalInfo.tzKeyName, &dwLen,
		"L_SoftPassback", COL_LONG, &TerminalInfo.SoftPassback, sizeof LONG, &dwLen,
		"L_AuthType", COL_LONG, &d_AuthType, sizeof LONG, &dwLen,
		"C_Version", COL_VCHAR, d_FirmwareVer, sizeof(d_FirmwareVer), &dwLen);

	if(RSP_OK == dwError)
	{
#if 1	//황덕하: 20160527
		unsigned short at = GetTerminalAuth(d_FirmwareVer);
#else
		unsigned short at = (unsigned short) d_AuthType;
#endif
		memcpy(&TerminalInfo.AuthProperty, &at, sizeof(at));

		switch(dwJob)
		{
			case JOB_PROC_INSERT:
				m_pTerminal->Add(&TerminalInfo);
				break;
			case JOB_PROC_MODIFY:
			{
				/*
				long ReaderID = 0;
				ACU_PASSBACK acuPassback; memset(&acuPassback, 0, sizeof(ACU_PASSBACK));
				
				CTerminalSocket* pTerminal = m_pTerminalPool->FindWithID(TerminalID);

				if(pTerminal)
				{
					CString str;
					str.Format("where L_TID=%d", TerminalID);
					BYTE retVal = theApp.udbMain.dbFetchRead("iPassback", 5, str,
						"L_RID", COL_LONG, &ReaderID, sizeof(LONG), &dwLen,
						"C_AreaIn", COL_VCHAR, acuPassback.AreaIn, sizeof(acuPassback.AreaIn), &dwLen,
						"C_AreaOut", COL_VCHAR, acuPassback.AreaOut, sizeof(acuPassback.AreaOut), &dwLen,
						"L_Type", COL_LONG, &acuPassback.Type, sizeof(LONG), &dwLen,
						"C_LockoutTime", COL_VCHAR, acuPassback.LockoutTime, sizeof(acuPassback.LockoutTime), &dwLen);
					if(RSP_OK == dwError)
					{
						
						while(theApp.udbMain.dbFetchGet() == RSP_OK)
						{
							memcpy(&pTerminal->m_curACUStatus.reader_ver[ReaderID].passback, &acuPassback, sizeof(ACU_PASSBACK));
						}
						theApp.udbMain.dbFetchEnd();

					}
				}
				*/

				m_pTerminal->Modify(&TerminalInfo);

				CTerminalSocket* pObject = m_pTerminalPool->FindWithID(TerminalID);
				if(pObject) 
				{
					
					pObject->GetWorkingTimeWithTerminalID();
					
					// 단말기로 시간 동기화
					TERMINAL_INFO* pTerminal = m_pTerminal->Find(TerminalID);
					if(pTerminal)
					{
						PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));
						ph.Start = START_MARK;
						ph.Command = 0x09;
						ph.TerminalID = TerminalID;
						TIME_INFO ti; memset(&ti, 0, sizeof(TIME_INFO));
						
						TIME_ZONE_INFORMATION tziNative; memset(&tziNative, 0, sizeof(TIME_ZONE_INFORMATION));
						BOOL ret = GetNativeTime(TerminalID, &ti, &tziNative);
						memcpy(ph.Param3, &ti, sizeof(TIME_INFO));
						memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
						
						if(ret == TRUE)
						{
							ph.ExtraDataLen = sizeof(TIME_ZONE_INFORMATION);
							ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&tziNative, ph.ExtraDataLen);
						}
						else
						{
							ph.ExtraDataLen = 0;
							ph.ExtraCheckSum = 0;
						}
						
						ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
						if(ret == TRUE) m_pTerminalPool->SendPacketToTerminal(pObject, ph, (BYTE*)&tziNative);
						else m_pTerminalPool->SendPacketToTerminal(pObject, ph);
					}
				}
				break;
			}
		}
	}
	else
	{
		bResult = false;
	}
	
	return bResult;
}

DWORD CMainFrame::AllocUserData()
{
	DWORD	dwLen, dwError;
	char	szError[11] = {0,};
	
	m_pUser->Clear();
	
	USER_DATA UserData;
	memset(&UserData, 0, sizeof(USER_DATA));
	
	//	if(theApp.udbMain.fConnSvr == false) DBReconnect();
	long IsIdentify =0;	

	char szUserName[SIZE_USER_NAME + 1] = { 0, };
	char cUnique[SIZE_USER_UNIQUEID + 1] = { 0, };
	//char cRemotePwd[SIZE_USER_REMOTEPWD+1];
	char cTerminalPwd[SIZE_TERMINAL_PWD + 1] = { 0, };

	dwError = theApp.udbMain.dbFetchRead("tUser a left outer join iUserMobileKey b", 24, "On (a.L_ID = b.L_UID) order by a.L_ID",	//19->22
		"a.L_Id", COL_LONG, &UserData.UserInfo.UserID, sizeof LONG, &dwLen,
		"a.C_Name", COL_VCHAR, szUserName, sizeof szUserName, &dwLen,
		"a.C_Unique", COL_VCHAR, cUnique, sizeof cUnique, &dwLen,
		"a.L_Type", COL_LONG, &UserData.UserInfo.UserType, sizeof LONG, &dwLen,
		"a.L_AuthValue", COL_LONG, &UserData.UserInfo.AuthValue, sizeof LONG, &dwLen,
		"a.C_AccessGroup", COL_CHAR, UserData.UserInfo.Authority.AccessGroup, sizeof UserData.UserInfo.Authority.AccessGroup, &dwLen,
		"a.L_OptDateLimit", COL_LONG, &UserData.UserInfo.Authority.OptDateLimint, sizeof LONG, &dwLen,
		"a.C_DateLimit", COL_CHAR, UserData.UserInfo.Authority.DateLimit, sizeof UserData.UserInfo.Authority.DateLimit, &dwLen,
		"a.C_Password", COL_VCHAR, cTerminalPwd, sizeof cTerminalPwd, &dwLen,
		"a.L_Identify", COL_LONG, &IsIdentify, sizeof LONG, &dwLen,
		"a.L_VerifyLevel", COL_LONG, &UserData.AuthData.VerifyLevel, sizeof LONG, &dwLen,
		"a.C_PassbackStatus", COL_CHAR, UserData.UserInfo.PassbackStatus, sizeof UserData.UserInfo.PassbackStatus, &dwLen,
		"a.C_PassbackTime", COL_CHAR, UserData.UserInfo.PassbackTime, sizeof UserData.UserInfo.PassbackTime, &dwLen,
		"a.L_IsNotice", COL_LONG, &UserData.UserInfo.IsMessage, sizeof LONG, &dwLen,
		"a.C_Notice", COL_VCHAR, UserData.UserInfo.Message, sizeof UserData.UserInfo.Message, &dwLen,
		"a.L_BlackList", COL_LONG, &UserData.UserInfo.IsBlackList, sizeof LONG, &dwLen,
		"a.L_ExceptPassback", COL_LONG, &UserData.UserInfo.exceptPassback, sizeof LONG, &dwLen,
		"a.L_FaceIdentify", COL_LONG, &UserData.UserInfo.Face1toN, sizeof LONG, &dwLen,
		"a.L_IrisIdentify", COL_LONG, &UserData.UserInfo.Iris1toN, sizeof LONG, &dwLen,
		"a.B_DuressFinger", COL_LVBINARY, UserData.UserInfo.DuressFinger, sizeof(UserData.UserInfo.DuressFinger), &dwLen,
		"a.L_Partition", COL_LONG, &UserData.UserInfo.Partition, sizeof LONG, &dwLen,
		//MobileKey
		"b.C_ImkeyPeriod", COL_VCHAR, UserData.UserInfo.ImkeyInfo.Period, sizeof(UserData.UserInfo.ImkeyInfo.Period), &dwLen,
		"b.L_IssueCount", COL_LONG, &UserData.UserInfo.ImkeyInfo.IssueCount, sizeof LONG, &dwLen,		
		"b.B_UUID", COL_LVBINARY, UserData.UserInfo.ImkeyInfo.UUID, sizeof(UserData.UserInfo.ImkeyInfo.UUID), &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(theApp.m_sc.encryptedUserinfo)
			{
				DecrytoString(UserData.UserInfo.Name, szUserName);
				DecrytoString(UserData.UserInfo.UniqueID, cUnique);
				DecrytoString(UserData.AuthData.Password, cTerminalPwd);
			}
			else
			{
				_snprintf(UserData.UserInfo.Name, SIZE_NAME, szUserName);
				_snprintf(UserData.UserInfo.UniqueID, SIZE_UNIQUEID, cUnique);
				_snprintf(UserData.AuthData.Password, SIZE_PASSWORD, cTerminalPwd);
			}

			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}


#if 1	//인증수단 확장
			BYTE byData[2];				memset(&byData, 0x00, sizeof(byData));
			USER_PROPERTY up;			memset(&up, 0x00, sizeof(up));
			USER_PROPERTY_EX up_ex;		memset(&up_ex, 0x00, sizeof(up_ex));
			memcpy(&byData, &UserData.UserInfo.AuthValue, sizeof(byData));
			memcpy(&up, &byData[0], sizeof(USER_PROPERTY));
			memcpy(&up_ex, &byData[1], sizeof(USER_PROPERTY_EX));
			memcpy(&UserData.UserInfo.Property, &up, sizeof(USER_PROPERTY));
			memcpy(&UserData.UserInfo.PropertyEx, &up_ex, sizeof(USER_PROPERTY_EX));
#else
			GetUserPropertyFromAuthType(UserData.UserInfo.AuthType, &UserData.UserInfo.Property);
			UserData.UserInfo.Property.identify = IsIdentify;
#endif
			//message_output("AllowcUserData", UserData.UserInfo.UserID); // debug

			m_pUser->Add(&UserData);
			memset(&UserData, 0, sizeof(USER_DATA));
		}
		theApp.udbMain.dbFetchEnd();


		dwError = AllocFingerprintData();
		if(RSP_OK != dwError) return dwError;
		dwError = AllocCardData();
		if(RSP_OK != dwError) return dwError;
	}
	else
	{
		theApp.udbMain.dbFetchEnd();
		dwError = theApp.udbMain.GetErrorCode(szError);
		message_output("Fail to Alloc User Data.!!!!");
	}
	
	// 사원 및 방문객 정보 셋팅
	m_pUser->GetUserExtraInfo();

	return RSP_OK;
}


DWORD CMainFrame::AllocTerminal()
{
	DWORD	dwLen, dwError;
	char	szError[11] = {0,};
	long    d_NvrChannel[4] = {0,};
	long    d_AuthType = 0;
		
	char	d_FirmwareVer[SIZE_VERSION + 1] = {0,};


	m_pTerminal->Clear();
	
	TERMINAL_INFO TerminalInfo;
	memset(&TerminalInfo, 0, sizeof(TERMINAL_INFO));
	//	if(theApp.udbMain.fConnSvr == false) DBReconnect();
	TerminalInfo.tzIndex = 0xFFFFFFFF;
	TerminalInfo.tzBias = 0xFFFFFFFF;
	memset(TerminalInfo.tzKeyName, 0, sizeof(TerminalInfo.tzKeyName));
	
#ifdef _NVR
	dwError = theApp.udbMain.dbFetchRead("tTerminal", 19, "",
#else
	dwError = theApp.udbMain.dbFetchRead("tTerminal", 16, "",
#endif	//_NVR
		"L_Id", COL_LONG, &TerminalInfo.TerminalID, sizeof LONG, &dwLen,
		"L_Passback", COL_LONG, &TerminalInfo.PassbackLevel, sizeof LONG, &dwLen,
		"C_AreaIn", COL_CHAR, TerminalInfo.AreaIn, sizeof TerminalInfo.AreaIn, &dwLen,
		"C_AreaOut", COL_CHAR, TerminalInfo.AreaOut, sizeof TerminalInfo.AreaOut, &dwLen,
		"C_Office", COL_VCHAR, TerminalInfo.officeCode, sizeof TerminalInfo.officeCode, &dwLen,
		"L_FnWork", COL_LONG, &TerminalInfo.fnWork, sizeof LONG, &dwLen,
		"L_FnMeal", COL_LONG, &TerminalInfo.fnMeal, sizeof LONG, &dwLen,
		"L_FnSchool", COL_LONG, &TerminalInfo.fnSchool, sizeof LONG, &dwLen,
		"L_InstallType", COL_LONG, &TerminalInfo.install, sizeof LONG, &dwLen,
		"L_tzUseFlag", COL_LONG, &TerminalInfo.tzUseFlag, sizeof LONG, &dwLen,
		"L_tzIndex", COL_LONG, &TerminalInfo.tzIndex, sizeof LONG, &dwLen,
		"L_tzBias", COL_LONG, &TerminalInfo.tzBias, sizeof LONG, &dwLen,
		"C_tzKeyName", COL_VCHAR, TerminalInfo.tzKeyName, sizeof TerminalInfo.tzKeyName, &dwLen,
		"L_SoftPassback", COL_LONG, &TerminalInfo.SoftPassback, sizeof LONG, &dwLen,
#ifdef _NVR
		"L_NvrChannel1", COL_LONG, &d_NvrChannel[0], sizeof LONG, &dwLen,
		"L_NvrChannel2", COL_LONG, &d_NvrChannel[1], sizeof LONG, &dwLen,
		"L_NvrChannel3", COL_LONG, &d_NvrChannel[2], sizeof LONG, &dwLen,
		"L_NvrChannel4", COL_LONG, &d_NvrChannel[3], sizeof LONG, &dwLen,
#endif //_NVR
		"L_AuthType", COL_LONG, &d_AuthType, sizeof LONG, &dwLen,
		"C_Version", COL_VCHAR, d_FirmwareVer, sizeof(d_FirmwareVer), &dwLen
		);

#ifdef _NVR
		for(int i = 0; i < MAX_NVR_CHANNEL; i ++)
			TerminalInfo.NvrChannel[i] = d_NvrChannel[i];
#endif //_NVR

	if(RSP_OK == dwError)
	{
		memset(&d_FirmwareVer, 0x00, sizeof(d_FirmwareVer));

		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			unsigned short at = (unsigned short) d_AuthType;

#if 1	//황덕하: 20160527: 단말기에서 지원하는 인증수단 처리 => 현재는 로그온 패킷이 아닌 펌웨어 이름으로 임시 처리함
			at = GetTerminalAuth(d_FirmwareVer);
			memcpy(&TerminalInfo.AuthProperty, &at, sizeof(at));
#else
			memcpy(&TerminalInfo.AuthProperty, &at, sizeof(at));
#endif

			m_pTerminal->Add(&TerminalInfo);
			
			// 초기 값으로 설정한다.
			memset(&TerminalInfo, 0, sizeof(TERMINAL_INFO));
			TerminalInfo.tzIndex = 0xFFFFFFFF;
			TerminalInfo.tzBias = 0xFFFFFFFF;
			TerminalInfo.tzUseFlag = 0;
			memset(TerminalInfo.tzKeyName, 0, sizeof(TerminalInfo.tzKeyName));
		}
	}
	else
	{
		dwError = theApp.udbMain.GetErrorCode(szError);
	}
	theApp.udbMain.dbFetchEnd();
	return 0;	
}

DWORD CMainFrame::AllocBranch()
{
	m_pBranch->Clear();
	CString strLog;
	
	long nBranch = 0;
	DWORD dwLen;
	DB_BRANCH_INFO Branch; memset(&Branch, 0, sizeof(DB_BRANCH_INFO));
	CString strQuery;
	strQuery.Format("where a.C_Code = b.C_Code order by a.C_Code");
	
	BYTE retVal = theApp.udbMain.dbFetchRead("cOffice a, iWorkTime b", 9, strQuery,
		"a.C_Code", COL_CHAR, Branch.Code, sizeof Branch.Code, &dwLen,
		"a.C_Name", COL_VCHAR, Branch.Name, sizeof Branch.Name, &dwLen,
		"b.C_Sun", COL_CHAR, Branch.WorkTimeInfo.WorkTime[0].Period, sizeof(Branch.WorkTimeInfo.WorkTime[0].Period), &dwLen,
		"b.C_Mon", COL_CHAR, Branch.WorkTimeInfo.WorkTime[1].Period, sizeof(Branch.WorkTimeInfo.WorkTime[0].Period), &dwLen,
		"b.C_Tue", COL_CHAR, Branch.WorkTimeInfo.WorkTime[2].Period, sizeof(Branch.WorkTimeInfo.WorkTime[0].Period), &dwLen,
		"b.C_Wed", COL_CHAR, Branch.WorkTimeInfo.WorkTime[3].Period, sizeof(Branch.WorkTimeInfo.WorkTime[0].Period), &dwLen,
		"b.C_Thu", COL_CHAR, Branch.WorkTimeInfo.WorkTime[4].Period, sizeof(Branch.WorkTimeInfo.WorkTime[0].Period), &dwLen,
		"b.C_Fri", COL_CHAR, Branch.WorkTimeInfo.WorkTime[5].Period, sizeof(Branch.WorkTimeInfo.WorkTime[0].Period), &dwLen,
		"b.C_Sat", COL_CHAR, Branch.WorkTimeInfo.WorkTime[6].Period, sizeof(Branch.WorkTimeInfo.WorkTime[0].Period), &dwLen);
	
	while(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(strcmp(Branch.Code, NONE_DEFINED) == 0) continue;
			//for(int i = 0; i < 7; i ++) Branch.LastRcvTm[i] = CTime::GetCurrentTime();
			m_pBranch->Add(&Branch);
			nBranch++;
		}
	}
	theApp.udbMain.dbFetchEnd();
	
	if(retVal == RSP_ERROR) 
	{
		return 0;
	}
	
	m_pBranch->MakeZoneInfo();
	
	return nBranch;
}

DWORD CMainFrame::AllocAccessCtrl()
{
	CString strQuery;
	char	szError[11] = {0,};
	char	d_Code[SIZE_CODE4+1]={0,};
	char	d_AccessCode[SIZE_CODE4+1]={0,};
	char	d_AccessCode2[SIZE_CODE4+1]={0,};
	char	d_AccessCode3[SIZE_CODE4+1]={0,};
	char	d_AccessCode4[SIZE_CODE4+1]={0,};
	char	d_Timezone[SIZE_TIMEZONE+1]={0,};
	char	d_Holiday[SIZE_CODE4+1]={0,};
	char	d_TimezoneCode[8][SIZE_CODE4+1]={0,};
	//long	d_AuthFlag = 0;
	long	d_authvalue = 0;
	char	d_Remark[SIZE_REMARK+1]={0,};
	long	d_Type;
	long	d_TerminalID;
	DWORD	dwError, dwLen;
	
	m_pAccessCtrl->Clear();
	
	if(theApp.udbMain.fStateDB == false) DBReconnect_Main();
	
	// Timezone
	strQuery.Format("where a.C_Code = b.C_Code and L_Flag = 1 ORDER BY a.C_Code, b.C_Timezone");
	dwError = theApp.udbMain.dbFetchRead("cTimezone a, iTimezone b", 4, strQuery,
		"a.C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		//"a.L_AuthType", COL_LONG, &d_AuthFlag, sizeof d_AuthFlag, &dwLen,
		"a.L_AuthValue", COL_LONG, &d_authvalue, sizeof(LONG), &dwLen,
		"a.C_Remark", COL_VCHAR, d_Remark, sizeof d_Remark, &dwLen,
		"b.C_Timezone", COL_CHAR, d_Timezone, sizeof d_Timezone, &dwLen);
	
	if(RSP_OK == dwError)
	{
		int i = 0;
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			
			CString strTimezone;
			strTimezone = d_Timezone;
			TIMEZONE* pTZ = (TIMEZONE*)m_pAccessCtrl->Find(d_Code, 'Z');
			if(pTZ)
			{
				pTZ->Term[i].Start = atoi(strTimezone.Left(4));
				pTZ->Term[i++].End = atoi(strTimezone.Right(4));
				//pTZ->AuthValue = d_AuthFlag; // UNIS_Server에서는 Timezone 체크를 위하여 AuthValue에 AuthType 값을 저장하여 사용한다.(전송용 구조체를 재사용하다 보니)
				pTZ->AuthValue = d_authvalue; // UNIS_Server에서는 Timezone 체크를 위하여 AuthValue에 AuthType 값을 저장하여 사용한다.(전송용 구조체를 재사용하다 보니)
				for(int i = 0; i < 12; i ++)
				{
					CString strCheckArrary, strCheck;
					strCheckArrary = d_Remark;
					if(strCheckArrary.GetLength() > 0)
					{
						strCheck = strCheckArrary.Mid(i*3, 3);

						if(atoi(strCheck) > 0)
						{
							switch(i)
							{
							case 0: pTZ->AdaptFlag.zone1 = 1; break;
							case 1: pTZ->AdaptFlag.zone2 = 1; break;
							case 2: pTZ->AdaptFlag.zone3 = 1; break;
							case 3: pTZ->AdaptFlag.zone4 = 1; break;
							case 4: pTZ->AdaptFlag.zone5 = 1; break;
							case 5: pTZ->AdaptFlag.zone6 = 1; break;
							case 6: pTZ->AdaptFlag.zone7 = 1; break;
							case 7: pTZ->AdaptFlag.zone8 = 1; break;
							case 8: pTZ->AdaptFlag.zone9 = 1; break;
							case 9: pTZ->AdaptFlag.zone10 = 1; break;
							case 10: pTZ->AdaptFlag.zone11 = 1; break;
							case 11: pTZ->AdaptFlag.zone12 = 1; break;
							};
						}
					}
				}
				
			}
			else
			{
				i = 0;
				TIMEZONE tz; memset(&tz, 0, sizeof(TIMEZONE));
				tz.Term[i].Start = atoi(strTimezone.Left(4));
				tz.Term[i++].End = atoi(strTimezone.Right(4));
				memcpy((char*)&tz.TimezoneCode, d_Code, SIZE_CODE4);
				//tz.AuthValue = d_AuthFlag; // UNIS_Server에서는 Timezone 체크를 위하여 AuthValue에 AuthType 값을 저장하여 사용한다.(전송용 구조체를 재사용하다 보니)
				tz.AuthValue = d_authvalue; // UNIS_Server에서는 Timezone 체크를 위하여 AuthValue에 AuthType 값을 저장하여 사용한다.(전송용 구조체를 재사용하다 보니)
				for(int i = 0; i < 12; i ++)
				{
					CString strCheckArrary, strCheck;
					strCheckArrary = d_Remark;
					if(strCheckArrary.GetLength() > 0)
					{
						strCheck = strCheckArrary.Mid(i*3, 3);

						if(atoi(strCheck) > 0)
						{
							switch(i)
							{
							case 0: tz.AdaptFlag.zone1 = 1; break;
							case 1: tz.AdaptFlag.zone2 = 1; break;
							case 2: tz.AdaptFlag.zone3 = 1; break;
							case 3: tz.AdaptFlag.zone4 = 1; break;
							case 4: tz.AdaptFlag.zone5 = 1; break;
							case 5: tz.AdaptFlag.zone6 = 1; break;
							case 6: tz.AdaptFlag.zone7 = 1; break;
							case 7: tz.AdaptFlag.zone8 = 1; break;
							case 8: tz.AdaptFlag.zone9 = 1; break;
							case 9: tz.AdaptFlag.zone10 = 1; break;
							case 10: tz.AdaptFlag.zone11 = 1; break;
							case 11: tz.AdaptFlag.zone12 = 1; break;
							};
						}
					}
				}
				m_pAccessCtrl->Add(&tz);
			}
		}
		
		theApp.udbMain.dbFetchEnd();
	}
	else
	{
		theApp.udbMain.GetErrorCode(szError);
		theApp.udbMain.dbFetchEnd();
		return dwError;
	}
	
	// Access Time
	dwError = theApp.udbMain.dbFetchRead("cAccessTime", 10, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Holiday", COL_CHAR, d_Holiday, sizeof d_Holiday, &dwLen,
		"C_Sun", COL_CHAR, d_TimezoneCode[0], sizeof d_TimezoneCode[0], &dwLen,
		"C_Mon", COL_CHAR, d_TimezoneCode[1], sizeof d_TimezoneCode[1], &dwLen,
		"C_The", COL_CHAR, d_TimezoneCode[2], sizeof d_TimezoneCode[2], &dwLen,
		"C_Wed", COL_CHAR, d_TimezoneCode[3], sizeof d_TimezoneCode[3], &dwLen,
		"C_Thu", COL_CHAR, d_TimezoneCode[4], sizeof d_TimezoneCode[4], &dwLen,
		"C_Fri", COL_CHAR, d_TimezoneCode[5], sizeof d_TimezoneCode[5], &dwLen,
		"C_Sat", COL_CHAR, d_TimezoneCode[6], sizeof d_TimezoneCode[6], &dwLen,
		"C_Hol", COL_CHAR, d_TimezoneCode[7], sizeof d_TimezoneCode[7], &dwLen);
	
	if(RSP_OK == dwError)
	{
		int i = 0;
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			ACCESSCTRL_TIME at; memset(&at, 0, sizeof(ACCESSCTRL_TIME));
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) != 0)
			{
				memcpy(&at.AccessTimeCode, d_Code, SIZE_CODE4);
				memcpy(&at.Sun, d_TimezoneCode[0], SIZE_CODE4);
				memcpy(&at.Mon, d_TimezoneCode[1], SIZE_CODE4);
				memcpy(&at.Tue, d_TimezoneCode[2], SIZE_CODE4);
				memcpy(&at.Wed, d_TimezoneCode[3], SIZE_CODE4);
				memcpy(&at.Thu, d_TimezoneCode[4], SIZE_CODE4);
				memcpy(&at.Fri, d_TimezoneCode[5], SIZE_CODE4);
				memcpy(&at.Sat, d_TimezoneCode[6], SIZE_CODE4);
				memcpy(&at.Hol, d_TimezoneCode[7], SIZE_CODE4);
				memcpy(&at.HolidayCode, d_Holiday, SIZE_CODE4);
				m_pAccessCtrl->Add(&at);
			}
		}
		theApp.udbMain.dbFetchEnd();
	}
	else
	{
		theApp.udbMain.GetErrorCode(szError);
		theApp.udbMain.dbFetchEnd();
		return dwError;
	}
	// Access Area
	strQuery.Format("where a.C_Code = b.C_Code and L_Flag = 1 ORDER BY a.C_Code, b.L_TID");
	dwError = theApp.udbMain.dbFetchRead("cAccessArea a, iAccessArea b", 6, strQuery,
		"a.C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"a.C_AccessTime", COL_CHAR, d_AccessCode, sizeof d_AccessCode, &dwLen,
		"a.C_AccessTime2", COL_CHAR, d_AccessCode2, sizeof d_AccessCode2, &dwLen,
		"a.C_AccessTime3", COL_CHAR, d_AccessCode3, sizeof d_AccessCode3, &dwLen,
		"a.C_AccessTime4", COL_CHAR, d_AccessCode4, sizeof d_AccessCode4, &dwLen,
		"b.L_TID", COL_LONG, &d_TerminalID, sizeof LONG, &dwLen);
	
	if(RSP_OK == dwError)
	{
		int i = 0;
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			ACCESS_AREA * pAA = (ACCESS_AREA*)m_pAccessCtrl->Find(d_Code, 'A');
			if(pAA)
			{
				memcpy(&pAA->AccessAreaCode, d_Code, SIZE_CODE4);
				pAA->IsActive = TRUE;
				pAA->TerminalID[i++] = d_TerminalID;
				memcpy(pAA->AccessTime[0].szCode, d_AccessCode, SIZE_CODE4);
				memcpy(pAA->AccessTime[1].szCode, d_AccessCode2, SIZE_CODE4);
				memcpy(pAA->AccessTime[2].szCode, d_AccessCode3, SIZE_CODE4);
				memcpy(pAA->AccessTime[3].szCode, d_AccessCode4, SIZE_CODE4);
			}
			else
			{
				i = 0;
				ACCESS_AREA aa; memset(&aa, 0, sizeof(ACCESS_AREA));
				memcpy(&aa.AccessAreaCode, d_Code, SIZE_CODE4);
				aa.IsActive = TRUE;
				aa.TerminalID[i++] = d_TerminalID;
				memcpy(aa.AccessTime[0].szCode, d_AccessCode, SIZE_CODE4);
				memcpy(aa.AccessTime[1].szCode, d_AccessCode2, SIZE_CODE4);
				memcpy(aa.AccessTime[2].szCode, d_AccessCode3, SIZE_CODE4);
				memcpy(aa.AccessTime[3].szCode, d_AccessCode4, SIZE_CODE4);
				m_pAccessCtrl->Add(&aa);
			}
		}
		theApp.udbMain.dbFetchEnd();
	}
	else
	{
		theApp.udbMain.GetErrorCode(szError);
		theApp.udbMain.dbFetchEnd();
		return dwError;
	}	
	// Holidays
	strQuery.Format("where a.C_Code=b.C_Code ORDER BY a.C_Code, b.C_Holiday");
	dwError = theApp.udbMain.dbFetchRead("cHoliday a, iHoliday b", 2, strQuery,
		"a.C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"b.C_Holiday", COL_CHAR, d_Holiday, sizeof d_Holiday, &dwLen);
	
	if(RSP_OK == dwError)
	{
		int i = 0;
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			HOLIDAYS * pH = (HOLIDAYS*)m_pAccessCtrl->Find(d_Code, 'H');
			if(pH)
			{
				memcpy(&pH->HolidaysCode, d_Code, SIZE_CODE4);
				pH->Holidays[i++].Holiday = (short)atoi(d_Holiday);
				//memcpy(&pH->Holidays[i++], d_Holiday, SIZE_CODE4);
			}
			else
			{
				i = 0;
				HOLIDAYS h; memset(&h, 0, sizeof(HOLIDAYS));
				memcpy(&h.HolidaysCode, d_Code, SIZE_CODE4);
				//memcpy(&h.Holidays[i++], d_Holiday, SIZE_CODE4);
				h.Holidays[i++].Holiday = (short)atoi(d_Holiday);
				m_pAccessCtrl->Add(&h);
			}
		}
		theApp.udbMain.dbFetchEnd();
	}
	else
	{
		theApp.udbMain.GetErrorCode(szError);
		theApp.udbMain.dbFetchEnd();
		return dwError;
	}
	// Access Group
	strQuery.Format("where a.C_Code=b.C_Code and b.L_Type=1 ORDER BY a.C_Code, b.L_Type, b.C_AccessCode");
	dwError = theApp.udbMain.dbFetchRead("cAccessGroup a, iAccessGroup b", 3, strQuery,
		"a.C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen, // Group Code
		"b.L_Type", COL_LONG, &d_Type, sizeof LONG, &dwLen,
		"b.C_AccessCode", COL_CHAR, d_AccessCode, sizeof d_AccessCode, &dwLen);	// Access Area Code
	
	if(RSP_OK == dwError)
	{
		int i = 0, j = 0;
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			ACCESS_GROUP_S* pAG = (ACCESS_GROUP_S*)m_pAccessCtrl->Find(d_Code, 'G');
			if(pAG)
			{
				if(strncmp(d_Code, (char*)&pAG->AccessGroupCode, SIZE_CODE4) == 0)
				{
					memcpy((char*)&pAG->AccessArea[j++], d_AccessCode, SIZE_CODE4);
				}
			}
			else
			{
				i = 0; j = 0;
				ACCESS_GROUP_S ag; memset(&ag, 0, sizeof(ACCESS_GROUP_S));
				memcpy(&ag.AccessGroupCode, d_Code, SIZE_CODE4);
				ag.IsActive = TRUE;
				memcpy(&ag.AccessArea[j++], d_AccessCode, SIZE_CODE4);
				m_pAccessCtrl->Add(&ag);
			}
		}
	}
	theApp.udbMain.dbFetchEnd();
/*
	strQuery.Format("where a.C_Code = b.C_Code ORDER BY a.C_Code, b.L_Type, b.C_AccessCode");
	dwError = theApp.udbMain.dbFetchRead("cAccessGroup a, iAccessGroup b", 3, strQuery,
	"a.C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
	"b.L_Type", COL_LONG, &d_Type, sizeof LONG, &dwLen,
	"b.C_AccessCode", COL_CHAR, d_AccessCode, sizeof d_AccessCode, &dwLen);	
	
	if(RSP_OK == dwError)
	{
		int i = 0, j = 0;
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(m_bTerminate)
			{	
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			ACCESS_GROUP_S* pAG = (ACCESS_GROUP_S*)m_pAccessCtrl->Find(d_Code, 'G');
			if(pAG)
			{
				if(strncmp(d_Code, (char*)&pAG->AccessGroupCode, SIZE_CODE4) == 0)
				{
					if(d_Type == 0)
						memcpy((char*)&pAG->AccessTime[i++], d_AccessCode, SIZE_CODE4);
					else
						memcpy((char*)&pAG->AccessArea[j++], d_AccessCode, SIZE_CODE4);
				}
			}
			else
			{
				i = 0; j = 0;
				ACCESS_GROUP_S ag; memset(&ag, 0, sizeof(ACCESS_GROUP_S));
				memcpy(&ag.AccessGroupCode, d_Code, SIZE_CODE4);
				ag.IsActive = TRUE;
				if(d_Type == 0)
					memcpy(&ag.AccessTime[i++], d_AccessCode, SIZE_CODE4);
				else
					memcpy(&ag.AccessArea[j++], d_AccessCode, SIZE_CODE4);
		
				m_pAccessCtrl->Add(&ag);
			}
		 }
		 theApp.udbMain.dbFetchEnd();
	}
*/
	
	return 0;
}

DWORD CMainFrame::AllocFingerprintData()
{
	DWORD	dwLen, dwError;
	char	szError[11] = {0,};
	char	d_textfir[SIZE_FINGER+1]={0,}; long l_textfir = 0;	

	// 지문 데이터
	long nRegFingerCount = 0;
	long UserID = 0, IsWideChar = 0;
	
	message_output("AllocFingerprintData started.");

	if(theApp.udbMain.fStateDB == false) DBReconnect_Main();
	
	dwError = theApp.udbMain.dbFetchRead("iUserFinger", 3, "",
		"L_UID", COL_LONG, &UserID, sizeof LONG, &dwLen,
		"L_IsWideChar", COL_LONG, &IsWideChar, sizeof LONG, &dwLen,
		"B_TextFIR", COL_LVBINARY, d_textfir, sizeof(d_textfir), &l_textfir);
	
	if(RSP_OK == dwError)
	{
#ifndef _DYNAMIC_MATCHING
		UCBioAPI_ClearFastSearchDB(m_hUCBioAPI);
#endif
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			// UserData에 지문 데이터 추가
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			USER_DATA* pUserData = m_pUser->GetUserWithID(UserID);
			if(pUserData)
			{
				if(l_textfir > 0)
				{
					if(pUserData->UserInfo.Property.identify && pUserData->UserInfo.Property.finger)
					{
#ifdef _DYNAMIC_MATCHING
						BYTE* pTextFIR = (BYTE*)new BYTE[l_textfir];
						memset(pTextFIR, 0, l_textfir);
						memcpy(pTextFIR, d_textfir, l_textfir);
						pUser->AccessData.pUserFinger = pTextFIR;
#else
						UCBioAPI_INPUT_FIR InputFIR;
						UCBioAPI_FIR_TEXTENCODE TextFIR;
						TextFIR.IsWideChar = IsWideChar;
						TextFIR.TextFIR = (UCBioAPI_CHAR_PTR)d_textfir;
						InputFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
						InputFIR.InputFIR.TextFIR = &TextFIR;

						UCBioAPI_RETURN ret = AddFIRToFastSearchEngine(m_hUCBioAPI, &InputFIR, UserID, NULL);
						if(ret == UCBioAPIERROR_NONE) nRegFingerCount++;
						else message_output("AddFIRToFastSearchEngine failed.!!!", UserID);
						memset(d_textfir, 0, sizeof(d_textfir));
#endif
					}
				}
			}
			else
			{
				message_output("Fail to Find UserData.!!!", UserID);
			}
		}		
	}
	else
	{
		dwError = theApp.udbMain.GetErrorCode(szError);
	}
	theApp.udbMain.dbFetchEnd();
	UCBioAPI_UINT32 nTemplateCount = 0;
	UCBioAPI_GetFpCountFromFastSearchDB(m_hUCBioAPI, &nTemplateCount);
	message_output("AllocFingerprintData finished.(UserCount, TemplateCount)", nRegFingerCount, nTemplateCount);
	return 0;
}


DWORD CMainFrame::AllocCardData()
{
	DWORD	dwLen, dwError;
	char	szError[11] = {0,};
	
	if(m_pRFID) m_pRFID->Clear();
	
	// 카드 데이터
	RFID_INFO RFID;
	
	if(theApp.udbMain.fStateDB == false) DBReconnect_Main();
	
	dwError = theApp.udbMain.dbFetchRead("iUserCard", 2, "order by L_UID",
		"C_CardNum", COL_CHAR, RFID.szRFID, sizeof RFID.szRFID, &dwLen,
		"L_UID", COL_LONG, &RFID.UserID, sizeof LONG, &dwLen);
	
	if(RSP_OK == dwError)
	{
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			USER_DATA* pUserData = m_pUser->GetUserWithID(RFID.UserID);
			if(pUserData)
			{
// 지문카드도 카드사용자로 추가 ==> by kks
				if(pUserData->UserInfo.Property.card || pUserData->UserInfo.Property.cardid || pUserData->UserInfo.Property.fpcard)
				{
					m_pRFID->Add(&RFID);
				}
				memset(&RFID, 0, sizeof(RFID_INFO));
			}
		}
	}
	if(RSP_ERROR == dwError)
	{
		dwError = theApp.udbMain.GetErrorCode(szError);
	}
	
	theApp.udbMain.dbFetchEnd();
	
	return 0;
}

void CMainFrame::AllocAccessGroupShiftData()
{
	m_pAccessGroupShift->Clear();
	if(theApp.udbMain.fStateDB == false) DBReconnect_Main();
	
	/*
	ACCESS_GROUP_SHIFT_INFO GroupShift; memset(&GroupShift, 0, sizeof(ACCESS_GROUP_SHIFT_INFO));
	CString str;
	DWORD dwLen;
	//	str.Format("order by C_Date+C_Time DESC");
	str.Format("order by C_Date DESC, C_Time DESC");
	
	  BYTE retVal = theApp.udbMain.dbFetchRead("tAccessGroupShift", 6, str,
	  "L_AdminID", COL_LONG, &GroupShift.AdminID, sizeof LONG, &dwLen,
	  "C_Date", COL_CHAR, GroupShift.Date, sizeof GroupShift.Date, &dwLen,
	  "C_Time", COL_CHAR, GroupShift.Time, sizeof GroupShift.Time, &dwLen,
	  "C_Before", COL_CHAR, GroupShift.Before, sizeof GroupShift.Before, &dwLen,
	  "C_After", COL_CHAR, GroupShift.After, sizeof GroupShift.After, &dwLen,
	  "L_Result", COL_LONG, &GroupShift.Result, sizeof LONG, &dwLen);
	  if(retVal == RSP_OK)
	  {
	  while(theApp.udbMain.dbFetchGet() == RSP_OK)
	  {
	  m_pAccessGroupShift->Add(&GroupShift);
	  }
	  }
	*/
	ACCESS_GROUP_SHIFT_SCHEDULE GroupShift; memset(&GroupShift, 0, sizeof(ACCESS_GROUP_SHIFT_SCHEDULE));
	CString str;
	DWORD dwLen;
	
	str.Format("order by C_BasicDate");
	
	BYTE retVal = theApp.udbMain.dbFetchRead("tAccessShiftSchedule", 4, str,
		"C_AccessGroup", COL_CHAR, GroupShift.TargetGroup, sizeof(GroupShift.TargetGroup), &dwLen,
		"C_BasicDate", COL_CHAR, GroupShift.BasicDate, sizeof(GroupShift.BasicDate), &dwLen,
		"L_SpinDays", COL_LONG, &GroupShift.SpinDays, sizeof(LONG), &dwLen,
		"C_ShiftCode", COL_VCHAR, GroupShift.ShiftGroup, sizeof(GroupShift.ShiftGroup), &dwLen);
	
	if(retVal == RSP_OK)
	{
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			m_pAccessGroupShift->Add(&GroupShift);
		}
	}
	
	theApp.udbMain.dbFetchEnd();
}


long CMainFrame::ComparePassword(long UserID, char* pszPassword)
{
	return m_pUser->ComparePassword(UserID, pszPassword);
}

long CMainFrame::CheckDuressPassword(long UserID, char* pszPassword)
{
	return m_pUser->CheckDuressPassword(UserID, pszPassword);
}

long CMainFrame::CompareRFID(char* pszRFID)
{
	return m_pRFID->CompareRFID(pszRFID);
}

long CMainFrame::CompareRFIDWithUserID(long UserID, char* pszRFID)
{
	return m_pRFID->CompareRFIDWithUserID(UserID, pszRFID);
}


BOOL CMainFrame::CheckAntipassback(MATCH_INFO* pMatchInfo)
{
	char szAreaOut[SIZE_CODE4+1]={0,};

	if(pMatchInfo->MatchedResult.UserID == -1) return ERR_NONE;
		
	if(pMatchInfo->TerminalType.Type == TERMINAL_TYPE_MCP040)
	{
		// MCP040 인경우 Reader별 Passback 정보를 가져온다.

		GetACUPassbackWithReaderID(pMatchInfo->TerminalID, pMatchInfo->ACUReaderID, &pMatchInfo->acuPassback);
		
		if(pMatchInfo->acuPassback.Type == 0) return ERR_NONE; // 안티패스백 사용 안함
		if(UseAntipassbackForACU(pMatchInfo->TerminalID, pMatchInfo->ACUReaderID, &pMatchInfo->acuPassback) == FALSE) return ERR_NONE;
		memcpy(szAreaOut, pMatchInfo->acuPassback.AreaOut, SIZE_CODE4);
	}
	else
	{
		if(pMatchInfo->PassbackLevel == 0) return ERR_NONE; // 안티패스백 사용 안함
		if(UseAntipassback(pMatchInfo->TerminalID, pMatchInfo->PassbackLevel) == FALSE) return ERR_NONE;
		TERMINAL_INFO* pTerminal = m_pTerminal->Find(pMatchInfo->TerminalID);
		if(pTerminal)
			memcpy(szAreaOut, pTerminal->AreaOut, SIZE_CODE4);
		else
			return ERR_ANTIPASSBACK;
	}

	
	
	USER_DATA* pUserData = m_pUser->GetUserWithID(pMatchInfo->MatchedResult.UserID);
	if(pUserData)
	{
	
		if(pUserData->UserInfo.exceptPassback == 1) // 안티패스백 예외 적용자는 무조건 인증
			return ERR_NONE;
		if(strlen(pUserData->UserInfo.PassbackStatus) == 0) 
			return ERR_NONE;
		if(memcmp(pUserData->UserInfo.PassbackStatus, NONE_DEFINED, SIZE_CODE4) == 0)
			return ERR_NONE;
		if(memcmp(pUserData->UserInfo.PassbackStatus, szAreaOut, SIZE_CODE4) ==0)
			return ERR_NONE;
	}

	return ERR_ANTIPASSBACK;
}


BOOL CMainFrame::UseAntipassbackForACU(long TerminalID, UINT ReaderID, ACU_PASSBACK* acuPassback)
{
	if(acuPassback->Type == MCP040_PASSBACK_LEVEL_NOT_USE)  return FALSE;

	if(strlen(acuPassback->AreaIn) == 0 || strlen(acuPassback->AreaOut) == 0) 
		return FALSE;
	if(memcmp(acuPassback->AreaIn, NONE_DEFINED, SIZE_CODE4) == 0)
		return FALSE;
	if(memcmp(acuPassback->AreaOut, NONE_DEFINED, SIZE_CODE4) ==0)
		return FALSE;	
	
	return TRUE;
}


BOOL CMainFrame::UseAntipassback(long TerminalID, long PassbackLevel)
{
	if(PassbackLevel == PASSBACK_LEVEL_NOT_USE) return FALSE;
	
	TERMINAL_INFO* pTerminal = m_pTerminal->Find(TerminalID);
	
	if(pTerminal)
	{
		if(strlen(pTerminal->AreaIn) == 0 || strlen(pTerminal->AreaOut) == 0) 
			return FALSE;
		if(memcmp(pTerminal->AreaIn, NONE_DEFINED, SIZE_CODE4) == 0)
			return FALSE;
		if(memcmp(pTerminal->AreaOut, NONE_DEFINED, SIZE_CODE4) ==0)
			return FALSE;
	}
	return TRUE;
}

BOOL CMainFrame::ChangeAnitpassbackStatus(long UserID, long TerminalID, CTerminalSocket *pTSock, LPCSTR logTime, ACU_PASSBACK* acuPassback)
{
	TERMINAL_INFO* pTerminal = m_pTerminal->Find(TerminalID);

	if(!pTerminal) return FALSE;

	char AreaIn[SIZE_CODE4+1]={0,};
	sprintf(AreaIn, "%s", pTerminal->AreaIn);

	if(pTSock->doorState == 0) // 문 닫힘 ==> 문열리면 passback 적용
	{
		pTSock->lastUID = UserID;
		strcpy(pTSock->lastTime, logTime);
	}
	else
	{
		pTSock->lastUID = 0; // 이전의 사용자는 초기화됨
		if(acuPassback) sprintf(AreaIn, "%s", acuPassback->AreaIn); // for MCP040 passback
		return (SavePassbackStatus(UserID, AreaIn, logTime));
	}
	return TRUE;
}

bool CMainFrame::SavePassbackStatus(long UserID, LPCSTR pArea, LPCSTR strTime, LOG_PROPERTY* lp)
{                                                                                                                                         
	if(UserID == 0) return TRUE;
	if(theApp.udbMain.fStateDB == false) DBReconnect_Main();
	
	USER_DATA* pUserData = m_pUser->GetUserWithID(UserID);
	if(pUserData)
	{
		if(strcmp(strTime, pUserData->UserInfo.PassbackTime) > 0) // 더 이후 기록임
		{
			char curArea[SIZE_CODE4+1]={0,};

			if(pUserData->UserInfo.exceptPassback == 1) strncpy(curArea, NONE_DEFINED, SIZE_CODE4); // 안티패스백 예외처리자
			else strncpy(curArea, pArea, SIZE_CODE4); // 안티패스백 적용자

			memcpy(pUserData->UserInfo.PassbackStatus, curArea, SIZE_CODE4);
			strcpy(pUserData->UserInfo.PassbackTime, strTime);
			// 실제 DB에 변경작업
			char	q[1024];
			sprintf(q, "where L_Id = %d", UserID);
			BYTE retVal = theApp.udbMain.dbRecordUpdate("tuser", 2, q,
				"C_PassbackStatus", COL_CHAR, curArea, SIZE_CODE4,
				"C_PassbackTime", COL_CHAR, strTime, strlen(strTime));
			if(retVal != RSP_OK)
			{
				message_output("[U:tUser]Fail to update Passback Info.!!!", UserID);
			}
			else
			{
				// Remote Manager로 사용자의 Passback Status 변경 알림. 2015.10.20

				BOOL bSend = FALSE;
				if(lp)
				{
					if(lp->savetype == '0') bSend = TRUE; // 실시간 로그만 보냄
				}
				else
				{
					bSend = TRUE;
				}

				if(bSend == TRUE)
				{
					if(pUserData->UserInfo.UserType == 0)
						BroadcastClientModify(*this, JOB_CLASS_EMPLOYE, JOB_PROC_UPDATED_PASSBACKSTATUS, UserID, 0, 0, (BYTE*)pArea, SIZE_CODE4);
					else
						BroadcastClientModify(*this, JOB_CLASS_VISITOR, JOB_PROC_UPDATED_PASSBACKSTATUS, UserID, 0, 0, (BYTE*)pArea, SIZE_CODE4);
				}

			}
		}
		return TRUE;
	}
	else // 서버에 없는 사용자
	{
		message_output("[PASSBACK_FAIL]Not Exist User Info.!!!", UserID);
		return FALSE;
	}
}


bool CMainFrame::UpdateAntipassbackForUpload(LPCSTR logTime, long tid, long uid, LOG_PROPERTY* lp)
{
	TERMINAL_INFO* pTerminal = m_pTerminal->Find(tid);
	if(pTerminal)
	{
		// In 지정되어 있으면 무조건 성공에 대해서는 In 처리함
		if(strlen(pTerminal->AreaIn) == 0) return true;
		if(memcmp(pTerminal->AreaIn, NONE_DEFINED, SIZE_CODE4) == 0) return true;
		
		return(SavePassbackStatus(uid, pTerminal->AreaIn, logTime, lp));
	}
	else
	{
		message_output("[PASSBACK_FAIL]Not Exist Terminal Info.!!!", tid);
		return false;
	}
}

bool CMainFrame::PictureSaveProcess(LPCSTR sDate, LPCSTR sTime, long nTid, long nUid, long nIsPicture, BYTE *pPicture)
{
	if(nIsPicture == FALSE) return true;

	// 파일명 생성
	CString str;
	str.Format("%s%s-%08d-%08d", sDate, sTime, nTid, nUid);
	if(!WritePictureFile(str, pPicture))
	{
		message_output("Fail to save Picture.!!! ", str);
		return false;
	}
	return true;
}

bool CMainFrame::DBSaveAccessLogToUNIS_Main(LPCSTR sDate, LPCSTR sTime, long nTid, long nUid, LPCSTR sName, LPCSTR sUnique, LPCSTR sOffice, LPCSTR sPost,
											LPCSTR sCard, long nType, long nMode, long nMatch, long nResult, long nIsPicture, long nEtc, long nJobCode, BYTE *pPicture, LOG_PROPERTY lp, long nDevice, long nOverCount, LPCSTR sRecordDataName, long *pRetValue, char *pAttTime, long* pchFlag, BYTE * pLogData)
{
	if(!theApp.udbLog.fStateDB) return false;
	if(theApp.m_sc.SaveMode == 1 && nResult != 0) 
	{
		return true; // 성공기록만 저장
	}


	char szUserName[SIZE_USER_NAME+1]={0,};
	char szUserUnique[SIZE_USER_UNIQUEID+1]={0,};

//#ifdef _CRYPTO
	if(theApp.m_sc.encryptedUserinfo)
	{
		char	szTemp[256];	
		EncrytoString(szTemp, sName);	
		strcpy(szUserName, szTemp);

		memset(szTemp, 0, sizeof(szTemp));
		EncrytoString(szTemp, sUnique);
		sprintf(szUserUnique, szTemp);
	}
//#else
	else
	{
		_snprintf(szUserName, SIZE_NAME, sName);
		_snprintf(szUserUnique, SIZE_UNIQUEID, sUnique);
	}
//#endif
	

	BYTE	retVal;
	CString	str;
	long	uid, IsPicture, len;
	str.Format("where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", sDate, sTime, nTid, nUid);
	retVal = theApp.udbLog.dbRecordRead("tEnter", 2, str,
		"L_UID", COL_LONG, &uid, sizeof LONG, &len,
		"L_IsPicture", COL_LONG, &IsPicture, sizeof LONG, &len);
	int i=0;
	if(retVal == RSP_OK) 
	{
		// 이미 들어있음
		if(IsPicture == 0 && nIsPicture == 1)
		{
			// 이미 저장되어 있지만 사진 추가됨. L_IsPicture 값 업데이트 필요. 2015.04.16 수정 by 이재우
			retVal = theApp.udbMain.dbRecordUpdate("tEnter", 1, str, "L_IsPicture", COL_LONG, &nIsPicture, sizeof(LONG));

		}
		else
		{
			// 중복 로그 남김 modify 2019.09.06
			CString strMsg;
			strMsg.Format("[UNIS_Log] Duplicated Main_LOG[%s,%s,%d,%d].", sDate, sTime, nTid, nUid);
			message_output(strMsg);
		}
		
		return true; 
	}	
	else if(retVal == RSP_ERROR)
	{
		i=1;

	}

	
	// PMIS Webservice는 중복된 값을 체크 할 수 없어 이쪽으로 뺌

	
	// 성공기록중 실시간 이외의 로그는 안티패스백 처리함(실시간은 자체 처리되어서 옴)
	if(nResult == 0 && lp.savetype != '0')
	{
		str.Format("%s%s", sDate, sTime);
		UpdateAntipassbackForUpload(str, nTid, nUid, &lp);
	}

	char strProperty[10]={0,};
	memcpy(strProperty, &lp, sizeof(LOG_PROPERTY));

	//20150206 add by hwang : 위도 경도 정보 추가
	float d_fLatitude = 0;		//위도
	float d_fLongitude = 0;		//경도
	
	double d_Latitude = 0;
	double d_Longitude = 0;
	

	//MobileKey
	char d_mobilephone[SIZE_MOBILEPHONE + 1] = {0,};


	if(pLogData != NULL && nMatch != 7)	//모바일키인경우 위도, 경도 제외
	{
		//memcpy(&d_Latitude, &pLogData30->InTotalCount, 4);
		//memcpy(&d_Longitude, &pLogData30->OutTotalCount, 4);
		memcpy(&d_fLatitude, &pLogData[44], 4);
		memcpy(&d_fLongitude, &pLogData[48], 4);

		d_Latitude = d_fLatitude; // 위도
		d_Longitude = d_fLongitude; // 경도
	}
	else if(nMatch == 7)
	{
		// 모바일 카드 설정이 없는데 모바일 카드 기록이 들어왔을 경우 죽는 현상 수정 181106 otk
		if (pLogData != NULL)
			memcpy(&d_mobilephone, &pLogData[40], 12);		//앞에 카드정보 이후부터 15바이트 사용		
	}


		long nTrans = 0; // 초기는 무조건 0으로 삽입

#ifdef _NVR
		long chFlag[MAX_NVR_CHANNEL]={0,};
		if(pchFlag) memcpy(chFlag, pchFlag, sizeof(chFlag));
		retVal = theApp.udbLog.dbRecordWrite("tEnter", 27,		//26->27
#else
		retVal = theApp.udbLog.dbRecordWrite("tEnter", 23,		//26->27
#endif	//_NVR

		"C_Date", COL_CHAR, sDate, strlen(sDate),
		"C_Time", COL_CHAR, sTime, strlen(sTime),
		"L_TID", COL_LONG, &nTid, sizeof LONG,
		"L_UID", COL_LONG, &nUid, sizeof LONG,
		"C_Name", COL_VCHAR, szUserName, strlen(szUserName),
		"C_Unique", COL_VCHAR, szUserUnique, strlen(szUserUnique),
		"C_Office", COL_VCHAR, sOffice, strlen(sOffice),
		"C_Post", COL_VCHAR, sPost, strlen(sPost),
		"C_Card", COL_VCHAR, sCard, strlen(sCard),
		"L_UserType", COL_LONG, &nType, sizeof LONG,
		"L_Mode", COL_LONG, &nMode, sizeof LONG,
		"L_MatchingType", COL_LONG, &nMatch, sizeof LONG,
		"L_Result", COL_LONG, &nResult, sizeof LONG,
		"L_IsPicture", COL_LONG, &nIsPicture, sizeof LONG,
		"L_Etc", COL_LONG, &nEtc, sizeof LONG,
		"L_JobCode", COL_LONG, &nJobCode, sizeof LONG,
		"C_Property", COL_VCHAR, strProperty, strlen(strProperty),
		"L_Device", COL_LONG, &nDevice, sizeof LONG,
		"L_OverCount", COL_LONG, &nOverCount, sizeof LONG,
		"L_Trans", COL_LONG, &nTrans, sizeof LONG,
#ifdef _NVR
		"L_NvrChannel1", COL_LONG, &chFlag[0], sizeof LONG,
		"L_NvrChannel2", COL_LONG, &chFlag[1], sizeof LONG,
		"L_NvrChannel3", COL_LONG, &chFlag[2], sizeof LONG,
		"L_NvrChannel4", COL_LONG, &chFlag[3], sizeof LONG,
#endif //_NVR
		"D_Latitude", COL_DOUBLE, &d_Latitude, sizeof(double),
		"D_Longitude", COL_DOUBLE, &d_Longitude, sizeof(double),
		"C_MobilePhone", COL_VCHAR, d_mobilephone, strlen(d_mobilephone)	//모바일키 전화번호
		);
			

	#ifdef _NVR	//hwang :NVRServer
			if(m_pNVRSocket != NULL)
			{
				BYTE extData[SOCKET_BUFFSIZE] = {0,};
				BYTE bRec[4] = {0,};
				for(int i = 0; i < 4; i++)
				{
					bRec[i] = chFlag[i];
				}

				PACKET_HEADER ph;
				ph.Start = START_MARK;
				ph.Command = 0xA6;
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
				ph.ExtraDataLen = sizeof(bRec);
				ph.ExtraCheckSum = GetExtraCheckSum(bRec, ph.ExtraDataLen);

				memcpy(&extData, &ph, LEN_HEADER);
				memcpy(&extData[LEN_HEADER], &bRec, sizeof(bRec));

				WSEAPI_SendData(m_pNVRSocket->m_hSocket, extData, LEN_HEADER + ph.ExtraDataLen, 0);
			}
	#endif	//NVRServer		

	// 블랙리스트 인증시도 메일처리 (실시간은 알람처리 병행)
	if(theApp.m_sc.blacklist && nResult == RESULT_BLACK_LIST)
	{
		bool fAlarm; // 블랙리스트 인증시도 알람(실시간만 알람)
		if(lp.savetype == '0') fAlarm = true;
		else fAlarm = false;
		ProcessBlacklistAttemp(sDate, sTime, nTid, nUid, fAlarm);
	}
	// 출입권한 없는 사용자 인증 시도
	else if(theApp.m_sc.nMailFlag && theApp.m_sc.nNoPermission && nResult == RESULT_PERMISSION)
	{
		str.Format("%s%s", sDate, sTime);
		TIME_INFO	ti;
		ti.year = atol(str.Mid(0,4));
		ti.mon = atol(str.Mid(4,2));
		ti.day = atol(str.Mid(6,2));
		ti.hour = atol(str.Mid(8,2));
		ti.min = atol(str.Mid(10,2));
		ti.sec = atol(str.Mid(12,2));
		
		// MCP 구분
		PK_LOG_DATA_30 LogData30;
		memcpy(&LogData30, pLogData, sizeof PK_LOG_DATA_30);
		
		CString strMsg;
		if(LogData30.Device - 2 > 0) // ACU
		{
			long len;
			char szQuery[1024] = {0,};

//			char d_PartitionStatus[12];
//			char d_ZoneStatus[24];
//			char d_LockStatus[12];
//			char d_ReaderStatus[24];
//			char d_ReaderVer1[128];
//			char d_ReaderVer2[128];
//			char d_ReaderVer3[128];
//			char d_ReaderVer4[128];
//			char d_ReaderVer5[128];
//			char d_ReaderVer6[128];
//			char d_ReaderVer7[128];
//			char d_ReaderVer8[128];
			char d_ReaderName0[128];
			char d_ReaderName1[128];
			char d_ReaderName2[128];
			char d_ReaderName3[128];
			char d_ReaderName4[128];
			char d_ReaderName5[128];
			char d_ReaderName6[128];
			char d_ReaderName7[128];
			char d_WiegandName1[128];
			char d_WiegandName2[128];
			char d_WiegandName3[128];
			char d_WiegandName4[128];

			//char szUserName[SIZE_USER_NAME+1];
			sprintf(szQuery, "where L_TID = %d", nTid);				
			byte dwError = theApp.udbMain.dbRecordRead("iACUInfo", 12, szQuery, 					
// 					C_PartitionStatus", COL_VCHAR, d_PartitionStatus, sizeof d_PartitionStatus, &len,
// 					C_ZoneStatus", COL_VCHAR, d_ZoneStatus, sizeof d_ZoneStatus, &len,
// 					C_LockStatus", COL_VCHAR, d_LockStatus, sizeof d_LockStatus, &len,
// 					C_ReaderStatus", COL_VCHAR, d_ReaderStatus, sizeof d_ReaderStatus, &len,
// 					C_ReaderVer1", COL_VCHAR, d_ReaderVer1, sizeof d_ReaderVer1, &len,
// 					C_ReaderVer2", COL_VCHAR, d_ReaderVer2, sizeof d_ReaderVer2, &len,
// 					C_ReaderVer3", COL_VCHAR, d_ReaderVer3, sizeof d_ReaderVer3, &len,
// 					C_ReaderVer4", COL_VCHAR, d_ReaderVer4, sizeof d_ReaderVer4, &len,
// 					C_ReaderVer5", COL_VCHAR, d_ReaderVer5, sizeof d_ReaderVer5, &len,
// 					C_ReaderVer6", COL_VCHAR, d_ReaderVer6, sizeof d_ReaderVer6, &len,
// 					C_ReaderVer7", COL_VCHAR, d_ReaderVer7, sizeof d_ReaderVer7, &len,
// 					C_ReaderVer8", COL_VCHAR, d_ReaderVer8, sizeof d_ReaderVer8, &len,
					"C_ReaderName0", COL_VCHAR, d_ReaderName0, sizeof d_ReaderName0, &len,
					"C_ReaderName1", COL_VCHAR, d_ReaderName1, sizeof d_ReaderName1, &len,
					"C_ReaderName2", COL_VCHAR, d_ReaderName2, sizeof d_ReaderName2, &len,
					"C_ReaderName3", COL_VCHAR, d_ReaderName3, sizeof d_ReaderName3, &len,
					"C_ReaderName4", COL_VCHAR, d_ReaderName4, sizeof d_ReaderName4, &len,
					"C_ReaderName5", COL_VCHAR, d_ReaderName5, sizeof d_ReaderName5, &len,
					"C_ReaderName6", COL_VCHAR, d_ReaderName6, sizeof d_ReaderName6, &len,
					"C_ReaderName7", COL_VCHAR, d_ReaderName7, sizeof d_ReaderName7, &len,
					"C_WiegandName1", COL_VCHAR, d_WiegandName1, sizeof d_WiegandName1, &len,
					"C_WiegandName2", COL_VCHAR, d_WiegandName2, sizeof d_WiegandName2, &len,
					"C_WiegandName3", COL_VCHAR, d_WiegandName3, sizeof d_WiegandName3, &len,
					"C_WiegandName4", COL_VCHAR, d_WiegandName4, sizeof d_WiegandName4, &len
					);

			int nDevice = LogData30.Device - 2;

			switch(nDevice)
			{
			case 0:
				strMsg.Format("Reader %d : %s", nDevice, d_ReaderName0);
				break;
			case 1:
				strMsg.Format("Reader %d : %s", nDevice, d_ReaderName1);
				break;
			case 2:
				strMsg.Format("Reader %d : %s", nDevice, d_ReaderName2);
				break;
			case 3:
				strMsg.Format("Reader %d : %s", nDevice, d_ReaderName3);
				break;
			case 4:
				strMsg.Format("Reader %d : %s", nDevice, d_ReaderName4);
				break;
			case 5:
				strMsg.Format("Reader %d : %s", nDevice, d_ReaderName5);
				break;
			case 6:
				strMsg.Format("Reader %d : %s", nDevice, d_ReaderName6);
				break;
			case 7:
				strMsg.Format("Reader %d : %s", nDevice, d_ReaderName7);
				break;
			case 8:
				strMsg.Format("Wiegand %d : %s", nDevice-8, d_WiegandName1);
				break;
			case 9:
				strMsg.Format("Wiegand %d : %s", nDevice-8, d_WiegandName2);
				break;
			case 10:
				strMsg.Format("Wiegand %d : %s", nDevice-8, d_WiegandName3);
				break;
			case 11:
				strMsg.Format("Wiegand %d : %s", nDevice-8, d_WiegandName4);
				break;
			}		
		}	
		
		//if(g_pMailThread) g_pMailThread->AddAdminMailList(theApp.strMatchingFail, nTid, nUid, "", ti, true);
		if(g_pMailThread) g_pMailThread->AddAdminMailList(theApp.strNoPermission, nTid, nUid, strMsg, ti, true);
	}
	// 인증실패 메일처리
	else if(theApp.m_sc.nMailFlag && theApp.m_sc.nMatchingFail && nResult != RESULT_AUTHORIZED)
	{
		str.Format("%s%s", sDate, sTime);
		TIME_INFO	ti;
		ti.year = atol(str.Mid(0,4));
		ti.mon = atol(str.Mid(4,2));
		ti.day = atol(str.Mid(6,2));
		ti.hour = atol(str.Mid(8,2));
		ti.min = atol(str.Mid(10,2));
		ti.sec = atol(str.Mid(12,2));

		if(g_pMailThread) g_pMailThread->AddAdminMailList(theApp.strMatchingFail, nTid, nUid, "", ti, true);
	}


	if(retVal != RSP_OK)
	{
		CString strMsg;
		strMsg.Format("[UNIS_Log] Fail to save Main_LOG[%s,%s,%d,%d].!!!", sDate, sTime, nTid, nUid);
		message_output(strMsg);
		return false;
	}
	return true;
}

bool CMainFrame::DBSaveAccessLogToUNIS_Enter(LPCSTR sDate, LPCSTR sTime, long nTid, long nUid, LPCSTR sName, LPCSTR sUnique, LPCSTR sOffice, LPCSTR sPost,
											 LPCSTR sCard, long nType, long nMode, long nMatch, long nResult, long nIsPicture, long nEtc, BYTE *pPicture)
{

	if(theApp.udbEnter.regState == 2) return true;  // ODBC 미등록시는 무조건 정상 처리
	if(theApp.udbEnter.regState == 0) return false; // DB 정보 받은적 없음 일단 에러처리함(혹시 DB있으면 temp에서 처리하기 위해
	if(theApp.udbEnter.fStateDB == false) return false;   // 장애시 무조건 에러
	
	if(theApp.m_sc.SaveMode == 1 && nResult != 0) return true; // 성공기록만 저장

	char szUserName[SIZE_USER_NAME+1]={0,};
	char szUserUnique[SIZE_USER_UNIQUEID+1]={0,};
//#ifdef _CRYPTO
	if(theApp.m_sc.encryptedUserinfo)
	{
		char	szTemp[256];	
		EncrytoString(szTemp, sName);
		sprintf(szUserName, szTemp);	
		
		memset(szTemp, 0, sizeof(szTemp));
		EncrytoString(szTemp, sUnique);
		sprintf(szUserUnique, szTemp);		
	}
//#else
	else
	{
		_snprintf(szUserName, SIZE_NAME, sName);	
		_snprintf(szUserUnique, SIZE_UNIQUEID, sUnique);	
	}
//#endif

	CString str;
	long uid, len;
	str.Format("where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", sDate, sTime, nTid, nUid);
	BYTE retVal = theApp.udbEnter.dbRecordRead("tEnter", 1, str, 
		"L_UID", COL_LONG, &uid, sizeof LONG, &len);
	if(retVal == RSP_OK) return true; // 이미 있으면 패스
	else if(retVal == RSP_NODATA)
	{
		// 사진 저장 여부 처리
		long	savePic;
		BYTE	pPicBuff[10000];
		long	nPicSize;
		BYTE	*pPicAddr;
		
		if(theApp.m_sc.transPicture == 0) savePic = 0;
		else
		{
			if(nIsPicture == 0) savePic = 0;
			else // 사진 저장함.
			{
				if(pPicture == NULL) // 사진 읽어오기
				{
					nPicSize = GetPictureImage(pPicBuff, sDate, sTime, nTid, nUid);
					if(nPicSize > MAX_PICTURE_SIZE) nPicSize = MAX_PICTURE_SIZE; //최대 크기 
					
					if(nPicSize == 0)
					{
						savePic = 0; // 사진 저장 없음
						str.Format("[UNIS_Enter] Fail to get picture image[%s,%s,%d,%d].!!!", sDate, sTime, nTid, nUid);
						message_output(str);
					}
					else
					{
						pPicAddr = pPicBuff;
						savePic = 1; // 사진 저장 있음
					}
				}
				else
				{
					memcpy(&nPicSize, &pPicture[4], 4);
					if(nPicSize > MAX_PICTURE_SIZE) nPicSize = MAX_PICTURE_SIZE; //최대 크기 
					pPicAddr = &pPicture[8];
					savePic = 1; // 사진 저장 있음
				}
			}
		}
		if(savePic == 0) nPicSize = 0;
		
		if(savePic == 1) // 사진 저장함
		{
			retVal = theApp.udbEnter.dbRecordWrite("tEnter", 16,
				"C_Date", COL_CHAR, sDate, strlen(sDate),
				"C_Time", COL_CHAR, sTime, strlen(sTime),
				"L_TID", COL_LONG, &nTid, sizeof LONG,
				"L_UID", COL_LONG, &nUid, sizeof LONG,
				"C_Name", COL_VCHAR, szUserName, strlen(szUserName),
				"C_Unique", COL_VCHAR, szUserUnique, strlen(sUnique),
				"C_Office", COL_VCHAR, sOffice, strlen(sOffice),
				"C_Post", COL_VCHAR, sPost, strlen(sPost),
				"C_Card", COL_VCHAR, sCard, strlen(sCard),
				"L_UserType", COL_LONG, &nType, sizeof LONG,
				"L_Mode", COL_LONG, &nMode, sizeof LONG,
				"L_MatchingType", COL_LONG, &nMatch, sizeof LONG,
				"L_Result", COL_LONG, &nResult, sizeof LONG,
				"L_IsPicture", COL_LONG, &savePic, sizeof LONG,
				"L_Etc", COL_LONG, &nEtc, sizeof LONG,
				"B_Picture", COL_LVBINARY, pPicAddr, nPicSize);
		}
		else
		{
			retVal = theApp.udbEnter.dbRecordWrite("tEnter", 15,
				"C_Date", COL_CHAR, sDate, strlen(sDate),
				"C_Time", COL_CHAR, sTime, strlen(sTime),
				"L_TID", COL_LONG, &nTid, sizeof LONG,
				"L_UID", COL_LONG, &nUid, sizeof LONG,
				"C_Name", COL_VCHAR, szUserName, strlen(szUserName),
				"C_Unique", COL_VCHAR, szUserUnique, strlen(szUserUnique),
				"C_Office", COL_VCHAR, sOffice, strlen(sOffice),
				"C_Post", COL_VCHAR, sPost, strlen(sPost),
				"C_Card", COL_VCHAR, sCard, strlen(sCard),
				"L_UserType", COL_LONG, &nType, sizeof LONG,
				"L_Mode", COL_LONG, &nMode, sizeof LONG,
				"L_MatchingType", COL_LONG, &nMatch, sizeof LONG,
				"L_Result", COL_LONG, &nResult, sizeof LONG,
				"L_IsPicture", COL_LONG, &savePic, sizeof LONG,
				"L_Etc", COL_LONG, &nEtc, sizeof LONG);
		}
		if(retVal == RSP_OK) // OK	
		{
			return true; // 저장 성공
		}
		else
		{
			theApp.udbEnter.fStateDB = false;
			str.Format("[UNIS_Enter] Fail to save Enter_LOG[%s,%s,%d,%d].!!!", sDate, sTime, nTid, nUid);
			message_output(str);
			return false;
		}
	}
	else // Error
	{
		theApp.udbEnter.fStateDB = false;
		str.Format("[UNIS_Enter] Fail to check Enter_LOG[%s,%s,%d,%d].!!!", sDate, sTime, nTid, nUid);
		message_output(str);
		return false;
	}
}


bool CMainFrame::DBSaveAccessLogToUNIS_Temp(LPCSTR sDate, LPCSTR sTime, long nTid, long nUid, LPCSTR sName, LPCSTR sUnique, LPCSTR sOffice, LPCSTR sPost,
											LPCSTR sCard, long nType, long nMode, long nMatch, long nResult, long nIsPicture, long nEtc, long nJobCode, LOG_PROPERTY lp, long nDevice, long nOverCount, LPCSTR sRecordDataName, long* pchFlag)
{
	if(theApp.udbTemp.regState != 1 || theApp.udbTemp.fStateDB == false) return false; // ODBC 미등록시는 무조건 비정상 처리
	
	char szUserName[SIZE_USER_NAME+1]={0,};
	char szUserUnique[SIZE_USER_UNIQUEID+1]={0,};
//#ifdef _CRYPTO
	if(theApp.m_sc.encryptedUserinfo)
	{
		char	szTemp[256];	
		EncrytoString(szTemp, sName);
		sprintf(szUserName, szTemp);
		
		memset(szTemp, 0, sizeof(szTemp));
		EncrytoString(szTemp, sUnique);
		sprintf(szUserUnique, szTemp);	
	}
//#else
	else
	{
		_snprintf(szUserName, SIZE_NAME, sName);
		_snprintf(szUserUnique, SIZE_UNIQUEID, sUnique);
	}
//#endif


	CString str;
	long uid, len;
	// Access Log
	str.Format("where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", sDate, sTime, nTid, nUid);
	BYTE retVal = theApp.udbTemp.dbRecordRead("tEnter", 1, str, 
		"L_UID", COL_LONG, &uid, sizeof LONG, &len);
	if(retVal == RSP_OK) return true; // 이미 있으면 패스
	else if(retVal == RSP_NODATA)
	{

		long nTrans = 0; // 초기는 무조건 0으로 삽입

#ifdef _NVR
		long chFlag[MAX_NVR_CHANNEL]={0,};
		if(pchFlag) memcpy(chFlag, pchFlag, sizeof(chFlag)); // NVR 녹화 채널 정보
		retVal = theApp.udbTemp.dbRecordWrite("tEnter", 24,
#else
		retVal = theApp.udbTemp.dbRecordWrite("tEnter", 20,
#endif	//_NVR
			"C_Date", COL_CHAR, sDate, strlen(sDate),
			"C_Time", COL_CHAR, sTime, strlen(sTime),
			"L_TID", COL_LONG, &nTid, sizeof(LONG),
			"L_UID", COL_LONG, &nUid, sizeof(LONG),
			"C_Name", COL_VCHAR, szUserName, strlen(szUserName),
			"C_Unique", COL_VCHAR, szUserUnique, strlen(szUserUnique),
			"C_Office", COL_VCHAR, sOffice, strlen(sOffice),
			"C_Post", COL_VCHAR, sPost, strlen(sPost),
			"C_Card", COL_VCHAR, sCard, strlen(sCard),
			"L_UserType", COL_LONG, &nType, sizeof(LONG),
			"L_Mode", COL_LONG, &nMode, sizeof(LONG),
			"L_MatchingType", COL_LONG, &nMatch, sizeof(LONG),
			"L_Result", COL_LONG, &nResult, sizeof(LONG),
			"L_IsPicture", COL_LONG, &nIsPicture, sizeof(LONG),
			"L_Etc", COL_LONG, &nEtc, sizeof(LONG),
			"L_JobCode", COL_LONG, &nJobCode, sizeof LONG,
			"C_Property", COL_VCHAR, &lp, SIZE_LOG_PROPERTY,
			"L_Device", COL_LONG, &nDevice, sizeof LONG,
			"L_OverCount", COL_LONG, &nOverCount, sizeof LONG,
#ifdef _NVR
			"L_NvrChannel1", COL_LONG, &chFlag[0], sizeof LONG,
			"L_NvrChannel2", COL_LONG, &chFlag[1], sizeof LONG,
			"L_NvrChannel3", COL_LONG, &chFlag[2], sizeof LONG,
			"L_NvrChannel4", COL_LONG, &chFlag[3], sizeof LONG,			
#endif //_NVR
			"L_Trans", COL_LONG, &nTrans, sizeof LONG

			);


		if(retVal == RSP_OK) // OK	
		{
			return true; // 저장 성공
		}
		else
		{
			str.Format("[UNIS_Temp] Fail to save Temp_LOG[%s,%s,%d,%d].!!!", sDate, sTime, nTid, nUid);
			message_output(str);
			return false;
		}
	}
	else // Error
	{
		str.Format("[UNIS_Temp] Fail to check Temp_LOG[%s,%s,%d,%d].!!!", sDate, sTime, nTid, nUid);
		message_output(str);
		return false;
	}
}

bool CMainFrame::DBSaveMealLogToUNIS_Main(long nTid, BYTE bLogType, PK_LOG_DATA_30* LogData30)
{
	BYTE	retVal = RSP_ERROR;
	CString	str;
	long	uid, len;
	char	d_sMenu[3] = {0,};
	long	l_sMenu=0;
	char	sMenu[3] = {0,};
	long	nMealType = -1;
	long	l_sMealType = 0;
	char	sReason[3] = {0,};
	long	d_nMenu1 = 0;
	long	l_nMenu1 = 0;
	long	d_nMenu2 = 0;
	long	l_nMenu2 = 0;
	long	d_nMenu3 = 0;
	long	l_nMenu3 = 0;
	long	d_nMenu4 = 0;
	long	l_nMenu4 = 0;
	long	nMealPay = 0;
	char	sUpmode[2] = {0,};
	long	nMealCount = 1;
	
	char	sDate[30] = {0,};
	char	sTime[30] = {0,};
	char	sStatsDate[30] = {0,};
	long	nUid = 0;
	long	nMode = 0;
	long	nResult = 0;
	
	char szTime1[5] = {0,}, szTime2[5] = {0,};
	long l_szTime1 = 0, l_szTime2 = 0;
	
	char szCurrentTime[5] = {0,};
	
	BOOL	IsFoundMealType = FALSE;
	
	if(LogData30->TimeInfo.year == 65535) return false;
	
	sprintf(sDate, "%04d%02d%02d", LogData30->TimeInfo.year, LogData30->TimeInfo.mon, LogData30->TimeInfo.day);
	sprintf(sTime, "%02d%02d%02d", LogData30->TimeInfo.hour, LogData30->TimeInfo.min, LogData30->TimeInfo.sec);
	nUid = LogData30->UserID;
	nResult = LogData30->Result;
	nMode = LogData30->Mode;
	nMealType = LogData30->TimeInfo.dummy; 

	// meal type 구하기
	nMealType = GetMealType(nUid, sTime);
    if (nMealType < 0) return false;

	if (LogData30->Result == RESULT_AUTHORIZED)
		GetStatsDateForMeal(nUid, nMealType, sDate, sTime, sStatsDate); 
	
	sprintf(sMenu, "%02d", nMode);
	sprintf(sUpmode, "%d", bLogType);
	
	str.Format("where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_UID = %d", sDate, sTime, nTid, nUid);
	retVal = theApp.udbLog.dbRecordRead("tMealEnter", 1, str,
		"L_UID", COL_LONG, &uid, sizeof LONG, &len);
	
	if(retVal == RSP_OK) return true; // 이미 들어있음
	
	switch(nResult)
	{
	case 0:
		strcpy(sReason, "00");
		
		str.Format("where L_MealType = %d order by L_MealType ", nMealType);
		retVal = theApp.udbLog.dbRecordRead("iMealPay", 4, str,
			"L_Menu1", COL_LONG, &d_nMenu1, sizeof LONG, &l_nMenu1,
			"L_Menu2", COL_LONG, &d_nMenu2, sizeof LONG, &l_nMenu2,
			"L_Menu3", COL_LONG, &d_nMenu3, sizeof LONG, &l_nMenu3,
			"L_Menu4", COL_LONG, &d_nMenu4, sizeof LONG, &l_nMenu4
			);
		
		if (retVal == RSP_OK)
		{
			if (!strcmp(sMenu, "01")) {
				nMealPay = d_nMenu1 * nMealCount;
			}
			else if (!strcmp(sMenu, "02")) {
				nMealPay = d_nMenu2 * nMealCount;
			}
			else if (!strcmp(sMenu, "04")) {
				nMealPay = d_nMenu3 * nMealCount;
			}
			else if (!strcmp(sMenu, "05")) {
				nMealPay = d_nMenu4 * nMealCount;
			}
			else
			{
				nMealPay = d_nMenu1 * nMealCount;
			}
		}
		else
		{
			nMealPay = 0;
		}
		
		break;
		
	default:
		sprintf(sReason, "%02d", nResult);
		
		nMealCount = 0;
		nMealPay = 0;
		
		break;
	}
	
	retVal = theApp.udbLog.dbRecordWrite("tMealEnter", 11,
		"C_StatsDate",	COL_CHAR, sStatsDate,	strlen(sStatsDate),
		"C_Date",		COL_CHAR, sDate,		strlen(sDate),
		"C_Time",		COL_CHAR, sTime,		strlen(sTime),
		"L_TID",		COL_LONG, &nTid,		sizeof LONG,
		"L_UID",		COL_LONG, &nUid,		sizeof LONG,
		"L_MealType",	COL_LONG, &nMealType,	sizeof LONG,
		"C_Menu",		COL_CHAR, sMenu,		strlen(sMenu),
		"L_MealPay",	COL_LONG, &nMealPay,	sizeof LONG,
		"C_Reason",		COL_CHAR, sReason,		strlen(sReason),
		"C_Upmode",		COL_CHAR, sUpmode,		strlen(sUpmode),
		"L_MealCount",	COL_LONG, &nMealCount,	sizeof LONG
		);
	
	if(retVal == RSP_OK) return true; // OK	
	else
	{
		CString strMsg;
		strMsg.Format("Fail to save Meal LOG[%s,%s,%d,%d].!!!", sDate, sTime, nTid, nUid);
		message_output(strMsg);
		return false;
	}
	
}

int CMainFrame::SaveTerminalAccessLog(long TerminalID, BYTE * pLogData, DWORD dwLogCount, BYTE bLogType, BOOL IsPicture, LOG_PROPERTY lp, CTerminalSocket* pSocket, long *pRetVaue, char *pAttTime)
{
	// 기록 삽입함. UNIS, UNIS_Enter, UNIS_Temp 모두 처리 ==> by kks
	// UNIS_Temp 장애시 에러리턴
	PK_LOG_DATA_30	LogData30;
	long	nIdx = 0;
	DWORD	dwRet = 0;
	char    d_UserName[SIZE_NAME+1]={0,};
	char    d_Unique[SIZE_UNIQUEID+1]={0,};
	char	d_Office[SIZE_OFFICE_CODE]={0,}; // 가변길이 적용 ==> kks
	char	d_Post[SIZE_POST_CODE]={0,}; // 가변길이 적용 ==> kks
	char	d_Date[30]={0,};
	char	d_Time[30]={0,};
	long	d_UserID;
	long	d_TerminalID;
	long	d_MatchingType;
	long	d_Mode;
	long	d_Result;
	long	d_Type = 1;
	char    d_Card[SIZE_CARDNUM+1]={0,};
	long	d_IsPicture = 0;
	long	d_Etc;
	long    d_JobCode = 0;   // for Customizing
	long    d_chFlag[MAX_NVR_CHANNEL];



#ifdef _NVR	// NVR 채널 정보 설정

	TERMINAL_INFO* pTerminal = m_pTerminal->Find(TerminalID);
	if(pTerminal)
	{
		for(int i = 0; i < MAX_NVR_CHANNEL; i ++) 
		{
			d_chFlag[i] = pTerminal->NvrChannel[i];
			if(m_NvrConfig.use_full_record[i]) d_chFlag[i] = 1; // 전체 녹화 채널도 포함
		}
	}
#endif //_NVR

	bool bSavedLog = true;

	for(int i = 0; i < dwLogCount; i ++)
	{
		if(bLogType == JOB_PROC_UPLOAD) m_dwLogCount ++;//2007.05.30 added by jaewoo,lee
		//int nn = sizeof(PK_LOG_DATA_30);  //64
		memcpy(&LogData30, &pLogData[nIdx], sizeof PK_LOG_DATA_30);
	
#ifdef _PEOPLE_COUNT	
// 		if(LogData30.MatchingType == 0xFF)
// 		{
// 			// Save log for People Count
// 			SavePeopleCountLog(TerminalID, &LogData30);
// 		}
// 		else if(LogData30.MatchingType == 0xF1)
#endif
		if(LogData30.MatchingType == 0xF1)
		{
			// ACU(MCP-040) 알람 이벤트(업로드)
			ALARM_DATA data; memset(&data, 0, sizeof(ALARM_DATA));
			memcpy(&data.Time, &LogData30.TimeInfo, sizeof(TIME_INFO));

			ParsingACUAlarmString((LPCSTR)LogData30.RFID, &data);
			SaveACUAlarm(TerminalID, data, 1);
			
		}
		else
		{
#ifdef _DEBUG
			UploadData_write(&LogData30);
#endif

			if(LogData30.TimeInfo.year != 65535 && LogData30.TimeInfo.mon > 0 && LogData30.TimeInfo.mon < 13 && LogData30.TimeInfo.day > 0 && LogData30.TimeInfo.day < 32
				&& LogData30.TimeInfo.hour < 25 && LogData30.TimeInfo.min < 60 && LogData30.TimeInfo.sec < 60)
			{
				sprintf(d_Date, "%04d%02d%02d", LogData30.TimeInfo.year, LogData30.TimeInfo.mon, LogData30.TimeInfo.day);
				sprintf(d_Time, "%02d%02d%02d", LogData30.TimeInfo.hour, LogData30.TimeInfo.min, LogData30.TimeInfo.sec);
				sprintf(d_Card, "%s", LogData30.RFID);
				d_TerminalID = TerminalID;
				d_UserID = LogData30.UserID;
				d_MatchingType = LogData30.MatchingType;
				d_Result = LogData30.Result;
				d_Mode = LogData30.Mode;
				d_IsPicture = IsPicture;
				d_Etc = LogData30.TimeInfo.dummy; // 식수모드
				d_JobCode = LogData30.JobCode;

				USER_DATA *pUserData = m_pUser->GetUserWithID(d_UserID);
				if(pUserData != NULL)
				{
					strcpy(d_UserName, pUserData->UserInfo.Name);
					strcpy(d_Unique, pUserData->UserInfo.UniqueID);
					d_Type = pUserData->UserInfo.UserType;
					strcpy(d_Office, pUserData->UserInfo.Office);
					strcpy(d_Post, pUserData->UserInfo.Post);
				}
				else
				{
					strcpy(d_UserName, "");
					strcpy(d_Unique, "");
					d_Type = 1; //방문자로 셋팅(사용자 아님 모두 방문자로 셋팅함)
					strcpy(d_Office, "");
					strcpy(d_Post, "");
				}

				//모바일키
				if(LogData30.MatchingType == 7)
				{
					memset(&d_Card, 0, sizeof(d_Card));
					memcpy(&d_Card, &LogData30.RFID, 16);	//UUID	
				}

				// UCC_JJU에서 JobCode는 발급차수 및 수업 교시로 사용함(범위제한 없음)
				if(d_JobCode < 0 || d_JobCode > 99999999) d_JobCode = 0; 

				if(!PictureSaveProcess(d_Date, d_Time, d_TerminalID, d_UserID, d_IsPicture,  (BYTE*)&pLogData[sizeof(PK_LOG_DATA_30)])) d_IsPicture = 0;

				bool bSaveMain = TRUE;
				bool bSaveEnter = TRUE;


				bSaveMain = DBSaveAccessLogToUNIS_Main(d_Date, d_Time, d_TerminalID, d_UserID, d_UserName, d_Unique, d_Office, d_Post, 
					d_Card, d_Type, d_Mode, d_MatchingType, d_Result, d_IsPicture, d_Etc, d_JobCode, (BYTE*)&pLogData[sizeof(PK_LOG_DATA_30)], lp, LogData30.Device, LogData30.Zone/*OverCount*/, "", pRetVaue, pAttTime, d_chFlag, (byte *)&LogData30);
				bSaveEnter = DBSaveAccessLogToUNIS_Enter(d_Date, d_Time, d_TerminalID, d_UserID, d_UserName, d_Unique, d_Office, d_Post, 
					d_Card, d_Type, d_Mode, d_MatchingType, d_Result, d_IsPicture, d_Etc, (BYTE*)&pLogData[sizeof(PK_LOG_DATA_30)]);
			
				if(!bSaveMain || !bSaveEnter)
				{

					bool bSaveTemp = TRUE;

					bSaveTemp = DBSaveAccessLogToUNIS_Temp(d_Date, d_Time, d_TerminalID, d_UserID, d_UserName, d_Unique, d_Office, d_Post, 
						d_Card, d_Type, d_Mode, d_MatchingType, d_Result, d_IsPicture, d_Etc, d_JobCode, lp, LogData30.Device, LogData30.Zone/*OverCount*/);


					if(bSaveTemp == false)
					{
						CString str;
						str.Format("Fail to save UNIS_Temp.(%s,%s,%s,%s)", d_Date, d_Time, Val2Str(d_TerminalID, theApp.m_sc.TIDCipher), Val2Str(d_UserID, theApp.m_sc.UIDCipher));
						message_output(str);
						bSavedLog = false;
					}
				}
				else {
					/* ##식수추가## */
					TERMINAL_INFO *pTerminal = m_pTerminal->Find(d_TerminalID);
					if(pTerminal != NULL && pTerminal->fnMeal)
					{
						DBSaveMealLogToUNIS_Main(d_TerminalID, bLogType, &LogData30);
					}
					
				}
				
				if(theApp.dbExportInfo.ExportNum > 0)
				{
					// 외부 DB로 Export 할 것이 있으면 여기서 한다.
					BASIC_LOG_DATA BasicData; memset(&BasicData, 0, sizeof(BASIC_LOG_DATA));
					memcpy(&BasicData.LogData, pLogData, sizeof(PK_LOG_DATA_30));
					ExportData(d_TerminalID, &BasicData);
				}
				
			}			

		}
		nIdx += sizeof PK_LOG_DATA_30;
	}
	if(bSavedLog) return dwLogCount;
	else return 0;
}

#ifdef _PEOPLE_COUNT
int CMainFrame::SavePeopleCountLog(long TerminalID, PK_LOG_DATA_30 *pLogData)
{
	// People Count
	char	d_Date[SIZE_DATEONLY+1]={0,};
	char	d_Time[SIZE_TIMEONLY+1]={0,};
	long	d_TerminalID;
	long	d_Zone;
	long    d_InTotalCount = 0, d_OutTotalCount = 0;
	long	d_InCount = 0, d_OutCount = 0;
	char	d_office[SIZE_OFFICE_CODE+1]={0,};			long l_office = 0;
	DWORD   dwLen;
	
	//	if(pLogData->TimeInfo.year == 2010 && pLogData->TimeInfo.mon != 11) return 0;
	
	char szQuery[1024] = {0,};
	
	// 사업장 코드를 얻어온다.
	sprintf(szQuery, "where L_Id=%d", TerminalID);
	BYTE dwError = theApp.udbMain.dbRecordRead("tTerminal", 1, szQuery, "C_Office", COL_VCHAR, d_office, sizeof d_office, &l_office);
	
	d_InCount = pLogData->InCount;
	d_OutCount = pLogData->OutCount;
	
	if(pLogData->Reserved1 == 1/*0=Today, 1=Previous day for people count*/) 
	{
		CTime Today(pLogData->TimeInfo.year, pLogData->TimeInfo.mon, pLogData->TimeInfo.day, 0, 0, 0);
		CTimeSpan TimeSpan(1, 0, 0, 0);
		CTime PreDay;
		PreDay = Today - TimeSpan;
		sprintf(d_Date, "%04d%02d%02d", PreDay.GetYear(), PreDay.GetMonth(), PreDay.GetDay());
		sprintf(d_Time, "%02d%02d%02d", pLogData->TimeInfo.hour+24, pLogData->TimeInfo.min, pLogData->TimeInfo.sec);
	}
	else
	{
		sprintf(d_Date, "%04d%02d%02d", pLogData->TimeInfo.year, pLogData->TimeInfo.mon, pLogData->TimeInfo.day);
		sprintf(d_Time, "%02d%02d%02d", pLogData->TimeInfo.hour, pLogData->TimeInfo.min, pLogData->TimeInfo.sec);
	}
	
	d_TerminalID = TerminalID;
	
	sprintf(szQuery, "where C_Date = '%s' and C_Time = '%s' and L_TID = %d and L_Zone = %d", d_Date, d_Time, TerminalID, pLogData->Zone);
	dwError = theApp.udbMain.dbRecordRead("tPeopleEnter", 1, szQuery, "L_Zone", COL_LONG, &d_Zone, sizeof LONG, &dwLen);
	if(RSP_NODATA == dwError)
	{
		d_Zone = pLogData->Zone;
		dwError = theApp.udbMain.dbRecordWrite("tPeopleEnter", 8,
			"C_Date", COL_CHAR, d_Date, strlen(d_Date),
			"C_Time", COL_CHAR, d_Time, strlen(d_Time),
			"L_TID", COL_LONG, &d_TerminalID, sizeof LONG,
			"L_Zone", COL_LONG, &d_Zone, sizeof LONG,
			"L_SensorNo", COL_LONG, &d_Zone, sizeof LONG,
			"L_InCount", COL_LONG, &d_InCount, sizeof LONG,
			"L_OutCount", COL_LONG, &d_OutCount, sizeof LONG,
			"C_Office", COL_VCHAR, d_office, strlen(d_office));
	}
	
	CTerminalSocket* pObject = g_MainFrame->m_pTerminalPool->FindWithID(TerminalID);
	if(pObject)
	{
		
		for(int i = 0; i < MAX_ZONE_PER_TERMINAL; i ++) 
		{
			if(pObject->m_CounterID[i] == d_Zone)
			{
				TERMINAL_STATE	ts;
				ts.state = pObject->m_curState.state;
				
				switch(i)
				{
				case 0: ts.each.counter1 = 0; break;
				case 1: ts.each.counter2 = 0; break;
				case 2: ts.each.counter3 = 0; break;
				case 3: ts.each.counter4 = 0; break;
				}
				
				pObject->m_curState.state = pObject->ProcTerminalState(d_TerminalID, pObject->m_curState, ts, d_Zone);
			}
		}
	}
	
	sprintf(szQuery, "where C_Date = '%s' and L_TID = %d and L_Zone = %d", d_Date, TerminalID, pLogData->Zone);
	
	dwError = theApp.udbMain.dbRecordRead("tDailyCount", 2, szQuery, 
		"L_InCount", COL_LONG, &d_InTotalCount, sizeof LONG, &dwLen,
		"L_OutCount", COL_LONG, &d_OutTotalCount, sizeof LONG, &dwLen);
	if(RSP_NODATA == dwError)
	{
		// Insert
		d_Zone = pLogData->Zone;
		d_InTotalCount = pLogData->InTotalCount;
		d_OutTotalCount = pLogData->OutTotalCount;
		dwError = theApp.udbMain.dbRecordWrite("tDailyCount", 7,
			"C_Date", COL_CHAR, d_Date, strlen(d_Date),
			"L_TID", COL_LONG, &d_TerminalID, sizeof LONG,
			"L_Zone", COL_LONG, &d_Zone, sizeof LONG,
			"L_SensorNo", COL_LONG, &d_Zone, sizeof LONG,
			"C_Office", COL_VCHAR, d_office, strlen(d_office),
			"L_InCount", COL_LONG, &d_InTotalCount, sizeof LONG,
			"L_OutCount", COL_LONG, &d_OutTotalCount, sizeof LONG);
	}
	else if(RSP_OK == dwError)
	{
		// Update
		if(pLogData->InTotalCount > d_InTotalCount || pLogData->OutTotalCount > d_OutTotalCount)
		{
			// 로그 수동 또는 자동 업로드 시 최신 기록 유지를 위하여 Count 체크.
			d_Zone = pLogData->Zone;
			d_InTotalCount = pLogData->InTotalCount;
			d_OutTotalCount = pLogData->OutTotalCount;
			
			sprintf(szQuery, "where C_Date = '%s' and L_TID = %d and L_Zone = %d", d_Date, TerminalID, pLogData->Zone);
			dwError = theApp.udbMain.dbRecordUpdate("tDailyCount", 2, szQuery, 
				"L_InCount", COL_LONG, &pLogData->InTotalCount, sizeof(LONG),
				"L_OutCount", COL_LONG, &pLogData->OutTotalCount, sizeof(LONG));
		}
	}
	
	if(theApp.dbExportInfo.ExportNum > 0)
	{
		// 외부 DB로 Export 할 것이 있으면 여기서 한다.
		BASIC_LOG_DATA BasicData; memset(&BasicData, 0, sizeof(BASIC_LOG_DATA));
		memcpy(&BasicData.LogData, pLogData, sizeof(PK_LOG_DATA_30));
		sprintf(BasicData.Reserved1, "%s", d_office);
		ExportData(TerminalID, &BasicData);
	}
	
	return 0;
}
#endif


int CMainFrame::SaveTerminalAuditLog(long TerminalID, BYTE * pLogData, long nCount)
{
	AUDITLOG_DATA	LogData;
	long			nIdx = 0;
	DWORD			dwRet = 0;
	char	d_DateTime[15]={0,};
	char    d_UserName[129]={0,};
	long	d_UserID;
	long	d_TerminalID;
	//	long	d_Type;
	long	d_AdminID;
	char	d_AdminName[129]={0,};
	
	for(int i = 0; i < nCount; i ++)
	{
		//m_pMain->m_dwLogCount ++;//2007.05.30 added by jaewoo,lee
		
		memcpy(&LogData, &pLogData[nIdx], sizeof AUDITLOG_DATA);
		
		if(LogData.TimeInfo.year != 65535)
		{
			char	szQuery[1025];
			DWORD	dwLen;
			
			sprintf(d_DateTime, "%04d%02d%02d%02d%02d%02d", 
				LogData.TimeInfo.year, LogData.TimeInfo.mon, LogData.TimeInfo.day,
				LogData.TimeInfo.hour, LogData.TimeInfo.min, LogData.TimeInfo.sec);
			d_TerminalID = TerminalID;
			d_UserID = LogData.UserID;
			
			sprintf(szQuery, "where C_EventTime = '%s' and L_TID = %d and L_AdminID = %d", 
				d_DateTime, TerminalID, LogData.UserID);
			
			//if(theApp.udbMain.fConnSvr == false) DBReconnect_Main();
			
			DWORD dwError = theApp.udbMain.dbRecordRead("tAuditTerminal", 1, szQuery, 
				"L_AdminID", COL_LONG, &d_AdminID, sizeof LONG, &dwLen);
			
			if(RSP_OK == dwError)
			{
				// 이미 동일한 데이터가 존재 한다.
			}
			else
			{
				memset(d_AdminName, 0, sizeof(d_AdminName));
				memset(d_UserName, 0, sizeof(d_UserName));
			
				char szUserName[SIZE_USER_NAME+1];
				sprintf(szQuery, "where L_ID = %d", LogData.AdminID);				
				dwError = theApp.udbMain.dbRecordRead("tUser", 1, szQuery, 
					"C_Name", COL_VCHAR, szUserName, sizeof szUserName, &dwLen);
				
				if(theApp.m_sc.encryptedUserinfo)
				{	
					DecrytoString(d_AdminName, szUserName);	}
				else
				{
					_snprintf(d_AdminName, SIZE_NAME, szUserName);
				}

				memset(szUserName, 0x00, sizeof(szUserName));
				sprintf(szQuery, "where L_ID = %d", LogData.UserID);				
				dwError = theApp.udbMain.dbRecordRead("tUser", 1, szQuery, 
					"C_Name", COL_VCHAR, szUserName, sizeof szUserName, &dwLen);
				
				if(theApp.m_sc.encryptedUserinfo)
				{
					DecrytoString(d_UserName, szUserName);
				}
				else
				{
					_snprintf(d_UserName, SIZE_NAME, szUserName);
				}

				dwError = theApp.udbMain.dbRecordWrite("tAuditTerminal", 7,
					"C_EventTime", COL_CHAR, d_DateTime, strlen(d_DateTime),
					"L_TID", COL_LONG, &d_TerminalID, sizeof LONG,
					"L_AdminID", COL_LONG, &LogData.AdminID, sizeof LONG,
					"C_AdminName", COL_VCHAR, d_AdminName, strlen(d_AdminName),
					"L_Type", COL_LONG, &LogData.Type, sizeof LONG,
					"L_UserID", COL_LONG, &d_UserID, sizeof LONG,
					"C_UserName", COL_VCHAR, d_UserName, strlen(d_UserName));
				
				if(dwError == RSP_OK) // OK	
				{
					// 저장 성공
				}
			}
		}
		
		nIdx += sizeof AUDITLOG_DATA;
		
	}
	
	return nCount;
}

bool CMainFrame::InitializeServer()
{
	if(m_fInitializeServer) return true;

	message_output("Start Initialize Server.!!!");

	DBChangeDatabaseLayout();

	Sleep(1000); // DB 레이아웃 반영 시간 필요
	
	if(GetServerConfig() == FALSE)
	{
		message_output("Get Server config failed");
		return false;
	}
	
	if(GetMailConfig() == FALSE)
	{
		// 장애시 로그만 남기고 계속 진행(메일 전송만 실패하겠지뭐)
		message_output("Get Mail config failed");
	}
	
	DBInsertConnectSystem(); // DB 연결 정보 추가

	// 소켓 서버 엔진 로드
	// Load socket server engine
	if(!LoadWSEngineLibrary())
	{
		message_output("Load WSEngine library failed");
		return false;
	}
	// BioAPI Init
	DWORD dwRet = UCBioAPI_Init(&m_hUCBioAPI);
	if(UCBioAPIERROR_NONE == dwRet)
	{
		// 실제 햄스터 없이도 사용가능해야 함 by kks
//		dwRet = UCBioAPI_OpenDevice(m_hUCBioAPI, UCBioAPI_DEVICE_ID_AUTO);
	
		UCBioAPI_SetTemplateFormat(m_hUCBioAPI, theApp.m_sc.TemplateFormat);
		message_output("SetTemplateFormat", theApp.m_sc.TemplateFormat);
		dwRet = UCBioAPI_InitFastSearchEngine(m_hUCBioAPI);

		// NSearch 사용 : 2019-04-11 이재우
		if (dwRet == UCBioAPIERROR_NONE)
		{
			UCBioAPI_FASTSEARCH_INIT_INFO_0 FastInitInfo; memset(&FastInitInfo, 0, sizeof(UCBioAPI_FASTSEARCH_INIT_INFO_0));
			dwRet = UCBioAPI_GetFastSearchInitInfo(m_hUCBioAPI, 0, &FastInitInfo);
			if (dwRet == UCBioAPIERROR_NONE) {
				FastInitInfo.SearchType = UCBioAPI_FASTSEARCH_TYPE_NSEARCH; // UCBioAPI_FASTSEARCH_TYPE_MAXSCORE; //MAXSCORE이 default
				UCBioAPI_SetFastSearchInitInfo(m_hUCBioAPI, 0, &FastInitInfo);
			}
		}
		// NSearch 사용
	}
	else
	{
		message_output("UCBioAPI init I failed");
		return false;
	}
	
#ifdef _MULTI_FASTSEARCH
	dwRet = UCBioAPI_Init(&m_hUCBioAPIForVerify);
	if(UCBioAPIERROR_NONE == dwRet)
	{
	//message_output("UCBioAPI init II failed");
	UCBioAPI_SetTemplateFormat(m_hUCBioAPIForVerify, theApp.m_sc.TemplateFormat);
	dwRet = UCBioAPI_InitFastSearchEngine(m_hUCBioAPIForVerify);
	}
#endif
	
	// 메모리 DB 구성
	m_pRFID = new CRFID();
	m_pUser = new CUser(*this);
	m_pTerminal = new CTerminal();
	m_pAccessCtrl = new CAccessCtrl();
	m_pAccessGroupShift = new CAccessGroupShift(*this);
	
#if 1	//인증수단 확장
	ConvertUserAuthValue();
#endif


	InitiallizeMemoryPools();
	
	// Create worker thread
	CreateThreads();
	

	m_fInitializeServer = true;
	
	message_output("Finish Initialize Server.!!!");
	return true;
}

BOOL CMainFrame::FindPictureFromLocalDisk(CString strPicName)
{
	CString strIdxName, strFullName;
	strIdxName = strPicName.Left(10);
	
	strFullName.Format("%s\\%s\\%s.idx", theApp.m_sc.PicturePath, strPicName.Left(8), strIdxName);
	
	FILE* IdxPtr = fopen(strFullName, "r+b");
	if(IdxPtr == NULL) return FALSE;
	
	PICTURE_INDEX pidx; memset(&pidx, 0, sizeof(PICTURE_INDEX));
	
	fseek(IdxPtr, 0, SEEK_END);
	int FileSize = ftell(IdxPtr);
	if(FileSize < sizeof(PICTURE_INDEX))
	{
		if(IdxPtr) fclose(IdxPtr);
		return FALSE;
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
		if(IdxPtr) fclose(IdxPtr);
		return TRUE;
	}
	
	if(IdxPtr) fclose(IdxPtr);
	return FALSE;
}

bool CMainFrame::WritePictureProc(long tid, BYTE *pBuffer)
{
	PK_LOG_DATA_30	LogData30;
	memcpy(&LogData30, pBuffer, sizeof PK_LOG_DATA_30);
	
	// 파일명 생성
	CString strTime;
	strTime.Format("%04d%02d%02d%02d%02d%02d-%08d-%08d",
		LogData30.TimeInfo.year, LogData30.TimeInfo.mon, LogData30.TimeInfo.day,
		LogData30.TimeInfo.hour, LogData30.TimeInfo.min, LogData30.TimeInfo.sec,
		tid, LogData30.UserID);
	
	if(!WritePictureFile(strTime, pBuffer + sizeof(PK_LOG_DATA_30)))
	{
		message_output("[ERROR]  Fail to Write picture process.!!!", strTime);
		return false;
	}
	

	bool bResult = true;
	BYTE retVal;
	
	CString strWhere;
	strWhere.Format("where C_Date = '%04d%02d%02d' and C_Time = '%02d%02d%02d' and L_UID = %d and L_TID = %d", 
		LogData30.TimeInfo.year, LogData30.TimeInfo.mon, LogData30.TimeInfo.day, 
		LogData30.TimeInfo.hour, LogData30.TimeInfo.min, LogData30.TimeInfo.sec,
		LogData30.UserID, tid);
	
	CString strUpdate;
	strUpdate.Format("update tEnter set L_IsPicture = 1 %s", strWhere);

	// UNIS 사진 플래그 변경
	if(theApp.udbLog.dbExecuteQuery(strUpdate) != RSP_OK) bResult = false;
	// UNIS_TEMP 사진 플래그 변경
	if(theApp.udbTemp.regState == 1) // 등록시만 처리
	{
		if(theApp.udbTemp.fStateDB)
		{
			if(theApp.udbTemp.dbExecuteQuery(strUpdate) != RSP_OK) bResult = false;
		}
		else bResult = false;
	}
	// UNIS_Enter 사진 플래그 및 이미지 전송 처리(단 설정에 사진전송 있을경우만)
	if(theApp.m_sc.transPicture == 0) return bResult;
	if(theApp.udbEnter.regState == 1) // 등록되어 있는 경우만 처리
	{
		if(theApp.udbEnter.fConnSvr)
		{
			long isPicture = 0;
			long len;
			

			retVal = theApp.udbEnter.dbRecordRead("tEnter", 1, strWhere,
				"L_IsPicture", COL_LONG, &isPicture, sizeof LONG, &len);
			if(retVal == RSP_OK)
			{
				if(isPicture == 0)
				{
					// 사진 및 플래그 업데이트
					isPicture = 1;
					long nPicSize;
					memcpy(&nPicSize, &pBuffer[sizeof(PK_LOG_DATA_30) + 4], 4);
					BYTE *pPicData = &pBuffer[sizeof(PK_LOG_DATA_30) + 8];
					
					retVal = theApp.udbEnter.dbRecordUpdate("tEnter", 2, strWhere,
						"L_IsPicture", COL_LONG, &isPicture, sizeof LONG,
						"B_Picture", COL_LVBINARY, pPicData, nPicSize);
					if(retVal != RSP_OK) bResult = false;
				}
			}
			else if(retVal == RSP_NODATA) // 기록 아직 없음
			{
				// 그냥 패스
			}
			else bResult = false;

		}
		else bResult = false;
	}
	
	return bResult;
}

BOOL CMainFrame::WritePictureFile(CString strPicName, BYTE *pPicData)
{
	if(pPicData == NULL)
	{
		message_output("[Error]Picture Data is NULL Address.!!!", strPicName);
		return FALSE;
	}

	

	// JPEG 별도 저장시 먼저 저장함
	if (strlen(theApp.m_sc.JpegPath) > 0 )
	{
		EnterGCS(GCS_PICTURE);
		
		CString strDate, strTime, strTerminal, strUser;
		strDate = strPicName.Left(8);
		strTerminal = strPicName.Mid(15, 8);
		strTime = strPicName.Mid(8, 6);
		strUser = strPicName.Right(8);
		
		
		CString strPath;
		strPath = _T("");
		strPath.Format("%s\\%s", theApp.m_sc.JpegPath, strDate);
		CreateDirectory(strPath, NULL);
		
		FILE	*pFile;
		char	fileType[5] ={0,};
		long	fileSize = 0;
		
		memcpy(fileType, &pPicData[0], 4);
		memcpy(&fileSize, &pPicData[4], 4);
		
		strPath.Format("%s\\%s\\%s%s_%s_%s.jpg", theApp.m_sc.JpegPath, strDate, strDate, strTime, strTerminal, strUser);
		
		pFile = fopen(strPath, "wb");
		if(pFile)
		{
			fwrite(&pPicData[8], 1, fileSize, pFile);
			fclose(pFile);
		}
		LeaveGCS(GCS_PICTURE);
	}
	
	if(FindPictureFromLocalDisk(strPicName) == TRUE) return TRUE;
	
	EnterGCS(GCS_PICTURE);
	
	FILE *DataPtr=NULL, *IdxPtr=NULL, *IdxListPtr=NULL;
	PICTURE_INDEX	pi; memset(&pi, 0, sizeof(PICTURE_INDEX));
	PICTURE_HEADER	ph; memset(&pi, 0, sizeof(PICTURE_HEADER));
	
	memcpy(&ph, pPicData, sizeof(PICTURE_HEADER)); // 포맷 : Type(4)+Size(4)+Image
	long nPicDataSize = ph.Size + sizeof(PICTURE_HEADER);
	
	CString strDataPath;
	CString strIdxPath;
	CString strIdxListPath;
	
	// .dat 파일이 존재하는 체크
	strDataPath.Format("%s\\%s\\%s.dat", 
		theApp.m_sc.PicturePath, // Install 경로
		strPicName.Left(8), // Folder명:yyyymmdd
		strPicName.Left(10)); // 파일명:yyyymmddhh (시간 단위로 파일 생성 한다.)
	
	DataPtr = fopen(strDataPath, "r+b");
	if(DataPtr == NULL)
	{
		// 데이터가 없다.
		// 폴더가 없으면 폴더 생성후 파일 생성
		CreateDirectory(strDataPath.Left(strDataPath.GetLength()-15), NULL);
		DataPtr = fopen(strDataPath, "a+b");
		if(DataPtr == NULL)	
		{
			// 데이터 파일 생성 실패시 저장 실패 처리 한다.
			LeaveGCS(GCS_PICTURE);
			message_output("Fail to create Picture Dat File.!!!", strDataPath);
			return FALSE;
		}
	}
	
	strIdxPath = strDataPath;
	strIdxPath.Replace(".dat", ".idx");
	
	IdxPtr = fopen(strIdxPath, "r+b");
	if(IdxPtr == NULL) 
	{
		IdxPtr = fopen(strIdxPath, "a+b");
		if(IdxPtr == NULL)
		{
			if(DataPtr) fclose(DataPtr);
			LeaveGCS(GCS_PICTURE);
			message_output("Fail to create Picture Idx File.!!!", strIdxPath);
			return FALSE;
		}
	}
	
	// Index List에 Index 정보 저장
	strIdxListPath.Format("%s\\Indexdat.idx",
		strDataPath.Left(strDataPath.GetLength()-15));
	
	IdxListPtr = fopen(strIdxListPath, "a+b");
	if(IdxListPtr == NULL)
	{
		if(DataPtr) fclose(DataPtr);
		if(IdxPtr) fclose(IdxPtr);
		LeaveGCS(GCS_PICTURE);
		message_output("Fail to write Picture Index List.!!!", strIdxListPath);
		return FALSE;
	}
	fseek(IdxListPtr, 0L, SEEK_END);
	fwrite(strPicName, 1, strPicName.GetLength(), IdxListPtr);
	fwrite(";", 1, 1, IdxListPtr);
	
	memcpy(pi.szPicName, strPicName, sizeof(pi.szPicName));
	pi.PicSize = nPicDataSize;
	fseek(DataPtr, 0L, SEEK_END);
	pi.Position = ftell(DataPtr);
	
	int nPicCount = 0;
	
	if(pi.Position > 0)
	{
		// 사진정보 파일로 부터 현재 저장된 사진의 수를 구한다.
		fseek(IdxPtr, 0L, SEEK_SET);
		fread(&nPicCount, 1, sizeof(UINT), IdxPtr);
	}
	nPicCount++; // 저장된 사진의 수를 1 더한다.
	
	int nWrite;
	nWrite = fwrite(pPicData, 1, nPicDataSize, DataPtr); // 데이터 파일에 사진을 기록한다.
	if(nWrite < nPicDataSize)
	{
		message_output("Fail to write Picture Data.!!!", strDataPath);
	}
	fseek(IdxPtr, 0L, SEEK_SET);
	nWrite = fwrite(&nPicCount, 1, sizeof(UINT), IdxPtr); // 저장된 사진의 수를 기록한다.
	if(nWrite < sizeof(UINT))
	{
		message_output("Fail to write Picture Count.!!!", strIdxPath);
	}
	fseek(IdxPtr, 0L, SEEK_END);
	nWrite = fwrite(&pi, 1, sizeof(PICTURE_INDEX), IdxPtr); // 사진 정로를 기록한다.
	if(nWrite < sizeof(PICTURE_INDEX))
	{
		message_output("Fail to write Picture Index.!!!", strIdxPath);
	}
	
	if(DataPtr) fclose(DataPtr);
	if(IdxPtr) fclose(IdxPtr);
	if(IdxListPtr) fclose(IdxListPtr);
	
#ifdef _DEBUG
	char szJPG[MAX_PATH+1];
	sprintf(szJPG, "%sPicture\\%s.jpg", theApp.m_szInstallDir, strPicName);
	FILE* fp = fopen(szJPG, "a+b");
	if(fp)
	{
		fwrite(&pPicData[8], 1, ph.Size, fp);
		fclose(fp);
	}
#endif
	
	LeaveGCS(GCS_PICTURE);
	return TRUE;
}


BOOL CMainFrame::CheckTimezone(char *pszCode, MATCH_INFO* pMatchInfo, USER_DATA* pUserData, AUTH_PROPERTY *pZoneProperty)
{
	SYSTEMTIME st;
	BOOL bRet = FALSE;
	BOOL bAdaptFlag = FALSE;
	AUTH_PROPERTY ZoneProperty; memset(&ZoneProperty,0 , sizeof(AUTH_PROPERTY));
	USER_PROPERTY UserProperty; memcpy(&UserProperty, &pUserData->UserInfo.Property, sizeof(USER_PROPERTY));
	USER_PROPERTY_EX UserPropertyEx;	memcpy(&UserPropertyEx, &pUserData->UserInfo.PropertyEx, sizeof(USER_PROPERTY_EX));	
	
	GetLocalTime(&st);
	char szTime[5]={0,};
	sprintf(szTime, "%02d%02d", st.wHour, st.wMinute);
	long Time = atoi(szTime);
	
	if(strncmp(pszCode, NONE_DEFINED, SIZE_CODE4) == 0) return FALSE;
	
	TIMEZONE* pZone = (TIMEZONE*)m_pAccessCtrl->Find(pszCode, 'Z');
	if(pZone)
	{
		for(int i = 0; i < 12; i ++)
		{
			if(Time >= pZone->Term[i].Start && Time <= pZone->Term[i].End) 
			{
				bRet = TRUE;

				if(pZone->AuthValue != 0)
				{
					switch(i)
					{
						case 0: bAdaptFlag = pZone->AdaptFlag.zone1; break;
						case 1: bAdaptFlag = pZone->AdaptFlag.zone2; break;
						case 2: bAdaptFlag = pZone->AdaptFlag.zone3; break;
						case 3: bAdaptFlag = pZone->AdaptFlag.zone4; break;
						case 4: bAdaptFlag = pZone->AdaptFlag.zone5; break;
						case 5: bAdaptFlag = pZone->AdaptFlag.zone6; break;
						case 6: bAdaptFlag = pZone->AdaptFlag.zone7; break;
						case 7: bAdaptFlag = pZone->AdaptFlag.zone8; break;
						case 8: bAdaptFlag = pZone->AdaptFlag.zone9; break;
						case 9: bAdaptFlag = pZone->AdaptFlag.zone10; break;
						case 10: bAdaptFlag = pZone->AdaptFlag.zone11; break;
						case 11: bAdaptFlag = pZone->AdaptFlag.zone12; break;
					};

#if	1	//hwang: 20151027 authValue를 AUTH_PROPERTY로 변환

					if(bAdaptFlag)
					{				
						
						memcpy(&ZoneProperty, &pZone->AuthValue, sizeof(AUTH_PROPERTY));
						
						memcpy(pZoneProperty, &pZone->AuthValue, sizeof(AUTH_PROPERTY));
						
						//20160527: 타임존의 인증수단을 사용자 인증수단에 전달함. 
						
						pMatchInfo->Property.card = ZoneProperty.card;
						pMatchInfo->PropertyEx.face = ZoneProperty.face;
						pMatchInfo->PropertyEx.iris = ZoneProperty.iris;
						pMatchInfo->Property.finger = ZoneProperty.finger;
						pMatchInfo->Property.fpcard = ZoneProperty.fpcard;
						pMatchInfo->PropertyEx.mobilekey = ZoneProperty.mobilekey;
						pMatchInfo->Property.operation = ZoneProperty.operation;
						pMatchInfo->Property.password = ZoneProperty.password;			
					}

#else
					// UNIS_Server에서는 Timezone 체크를 위하여 AuthValue에 AuthType 값을 저장하여 사용한다.(전송용 구조체를 재사용하다 보니)
					ConvertAuthTypeToAuthProperty(pZone->AuthValue-1, &ZoneProperty); 
					//ZoneProperty.identify = pUserData->UserInfo.Property.identify;
#endif
				}
				break;
			}
		}
	}

	if(bRet == TRUE && bAdaptFlag == TRUE)
	{
		switch(pMatchInfo->bMatchingType)
		{
			case MATCHING_TYPE_FP_1_TO_1:
			case MATCHING_TYPE_FP_1_TO_N:
				// OR 조건
				if(!ZoneProperty.operation && !(ZoneProperty.finger && UserProperty.finger)) return FALSE;
				// AND 조건
				if(ZoneProperty.operation && (!ZoneProperty.finger || !UserProperty.finger)) return FALSE;
				break;
			case MATCHING_TYPE_CARD:
				// OR 조건
				if(!ZoneProperty.operation && !(ZoneProperty.card && UserProperty.card)) return FALSE;
				// AND 조건
				if(ZoneProperty.operation)
				{
					if(ZoneProperty.card)
						if(!UserProperty.card) return FALSE;				
				}
				break;
			case MATCHING_TYPE_PASSWORD: // Card & Password & Finger 인경우만 해당됨
				// OR 조건
				if(!ZoneProperty.operation && !(ZoneProperty.password && UserProperty.password)) return FALSE;
				// AND 조건
				if(ZoneProperty.operation && (!ZoneProperty.password || !UserProperty.password)) return FALSE;
				break;
			case MATCHING_TYPE_INVALID: // ID 입력 시는 인증 방식은 지문 또는 비밀번호이다. (2016.06.24 모든 조건 성공)
				// OR 조건: Zone의 finger가 TRUE 이고 User의 Finger가 TRUE 이거나 Zone의 password가 TRUE 이고 User의 password가 TRUE인 경우를 제외하고 실패
//				if(!ZoneProperty.operation && !((ZoneProperty.finger && UserProperty.finger) || (ZoneProperty.password && UserProperty.password))) return FALSE;
				break;
			case MATCHING_TYPE_MOBILEKEY:	//20160310 : 황덕하
				if(!ZoneProperty.operation && !(ZoneProperty.mobilekey && UserPropertyEx.mobilekey)) return FALSE;
				// AND 조건
				if(ZoneProperty.operation && (!ZoneProperty.mobilekey || !UserPropertyEx.mobilekey)) return FALSE;
				break;
			case MATCHING_TYPE_FACE_1_TO_1:	//황덕하: 20160504	
			case MATCHING_TYPE_FACE_1_TO_N:		
				// OR 조건
				if(!ZoneProperty.operation && !(ZoneProperty.face && UserPropertyEx.face)) return FALSE;
				// AND 조건
				if(ZoneProperty.operation && (!ZoneProperty.face || !UserPropertyEx.face)) return FALSE;			
				break;
			case MATCHING_TYPE_IRIS_1_TO_N:
			case MATCHING_TYPE_IRIS_1_TO_1:
				// OR 조건
				if (!ZoneProperty.operation && !(ZoneProperty.iris && UserPropertyEx.iris)) return FALSE;
				// AND 조건
				if (ZoneProperty.operation && (!ZoneProperty.iris || !UserPropertyEx.iris)) return FALSE;
				break;
		}

		// AND 조건
		if(ZoneProperty.operation)
		{
			if(ZoneProperty.card && !UserProperty.card) return FALSE;				// Zone의 card가 TRUE 이고 User의 card가 FALSE 이면 실패
			if(ZoneProperty.finger && !UserProperty.finger) return FALSE;			// Zone의 finger가 TRUE 이고 User의 Finger가 FALSE 이면 실패
			if(ZoneProperty.password && !UserProperty.password) return FALSE;		// Zone의 password가 TRUE 이고 User의 password가 FALSE 이면 실패
		
		}

		//황덕하: 20160504 => AND 조건 추가
		if(ZoneProperty.operation)
		{
			BOOL bResult = FALSE;

			TERMINAL_INFO* pTerminal = m_pTerminal->Find(pMatchInfo->TerminalID);
			if(pTerminal != NULL)
			{
				TERMINAL_AUTHPROPERTY terminal_auth;
				memcpy(&terminal_auth, &pTerminal->AuthProperty, sizeof(TERMINAL_AUTHPROPERTY));
				
				BOOL card = TRUE;
				BOOL fp = TRUE;
				BOOL face = TRUE;
				BOOL iris = TRUE;
				BOOL pw = TRUE;
				BOOL imkey = TRUE;
				
				//Card & FP
				if(ZoneProperty.card && ZoneProperty.finger)
				{
					if(terminal_auth.Card)
					{
						if(ZoneProperty.card && UserProperty.card)	card = TRUE;
						else	card = FALSE;
					}
					else
					{
						card = FALSE;		//지원하지 않으면 강제로 실패? 성공?
						pMatchInfo->Property.card = 0;
					}

					if(terminal_auth.Finger)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_FP_1_TO_N && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.finger && UserProperty.finger)	fp = TRUE;
						else	fp = FALSE;
					}
					else
					{
						fp = FALSE;
						pMatchInfo->Property.finger = 0;
					}
					if(card && fp)	bResult = TRUE;
					else	bResult = FALSE;
				}
				//Card & Face
				if(ZoneProperty.card && ZoneProperty.face)
				{
					if(terminal_auth.Card)
					{
						if(ZoneProperty.card && UserProperty.card)	card = TRUE;
						else	card = FALSE;
					}
					else
					{
						card = FALSE;
						pMatchInfo->Property.card = 0;
					}

					if(terminal_auth.Face)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_N && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.face && UserPropertyEx.face)	face = TRUE;
						else	face = FALSE;
					}
					else
					{
						face = FALSE;
						pMatchInfo->PropertyEx.face = 0;
					}

					if(card && face)	bResult = TRUE;
					else	bResult = FALSE;
				}
				//Card & PW
				if(ZoneProperty.card && ZoneProperty.password)
				{
					if(terminal_auth.Card)
					{
						if(ZoneProperty.card && UserProperty.card)	card = TRUE;
						else	card = FALSE;
					}
					else
					{
						card = FALSE;
						pMatchInfo->Property.card = 0;
					}

					if(terminal_auth.Password)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_PASSWORD && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.password && UserProperty.password)	pw = TRUE;
						else	pw = FALSE;
					}
					else
					{
						pw = FALSE;
						pMatchInfo->Property.password = 0;
					}

					if(card && pw)	bResult = TRUE;
					else	bResult = FALSE;
				}
				//FP & Face
				if(ZoneProperty.finger && ZoneProperty.face)
				{
					if(terminal_auth.Finger)
					{
						if(ZoneProperty.finger && UserProperty.finger)	fp = TRUE;
						else	fp = FALSE;
					}
					else
					{
						fp = FALSE;
						pMatchInfo->Property.finger = 0;
					}

					if(terminal_auth.Face)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_N && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.face && UserPropertyEx.face)	face = TRUE;
						else	face = FALSE;
					}
					else
					{
						face = FALSE;
						pMatchInfo->PropertyEx.face = 0;
					}

					if(fp && face)	bResult = TRUE;
					else	bResult = FALSE;
				}
				//FP & PW
				if(ZoneProperty.finger && ZoneProperty.password)
				{
					if(terminal_auth.Finger)
					{
						if(ZoneProperty.finger && UserProperty.finger)	fp = TRUE;
						else	fp = FALSE;
					}
					else
					{
						fp = FALSE;
						pMatchInfo->Property.finger = 0;
					}

					if(terminal_auth.Password)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_PASSWORD && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.password && UserProperty.password)	pw = TRUE;
						else	pw = FALSE;
					}
					else
					{
						pw = FALSE;
						pMatchInfo->Property.password = 0;
					}

					if(fp && pw)	bResult = TRUE;
					else	bResult = FALSE;
				}
				//Face & PW
				if(ZoneProperty.face && ZoneProperty.password)
				{
					if(terminal_auth.Face)
					{
						if(ZoneProperty.face && UserPropertyEx.face)	face = TRUE;
						else	face = FALSE;
					}
					else
					{
						face = FALSE;
						pMatchInfo->PropertyEx.face = 0;
					}

					if(terminal_auth.Password)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_PASSWORD && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.password && UserProperty.password)	pw = TRUE;
						else	pw = FALSE;
					}
					else
					{
						pw = FALSE;
						pMatchInfo->Property.password = 0;
					}

					if(face && pw)	bResult = TRUE;
					else	bResult = FALSE;
				}
				//Card & FP & Face
				if(ZoneProperty.card && ZoneProperty.finger && ZoneProperty.face)
				{
					if(terminal_auth.Card)
					{
						if(ZoneProperty.card && UserProperty.card)	card = TRUE;
						else	card = FALSE;
					}
					else
					{
						card = FALSE;
						pMatchInfo->Property.card = 0;
					}

					if(terminal_auth.Finger)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_FP_1_TO_N && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.finger && UserProperty.finger)	fp = TRUE;
						else	fp = FALSE;
					}
					else
					{
						fp = FALSE;
						pMatchInfo->Property.finger = 0;
					}

					if(terminal_auth.Face)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_N && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.face && UserPropertyEx.face)	face = TRUE;
						else	face = FALSE;
					}
					else
					{
						face = FALSE;
						pMatchInfo->PropertyEx.face = 0;
					}

					if(card && fp && face)	bResult = TRUE;
					else	bResult = FALSE;
				}
				//Card & FP & PW
				if(ZoneProperty.card && ZoneProperty.finger && ZoneProperty.password)
				{
					if(terminal_auth.Card)
					{
						if(ZoneProperty.card && UserProperty.card)	card = TRUE;
						else	card = FALSE;
					}
					else
					{
						card = FALSE;
						pMatchInfo->Property.card = 0;
					}

					if(terminal_auth.Finger)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_FP_1_TO_N && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.finger && UserProperty.finger)	fp = TRUE;
						else	fp = FALSE;
					}
					else
					{
						fp = FALSE;
						pMatchInfo->Property.finger = 0;
					}

					if(terminal_auth.Password)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_PASSWORD && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.password && UserProperty.password)	pw = TRUE;
						else	pw = FALSE;
					}
					else
					{
						pw = FALSE;
						pMatchInfo->Property.password = 0;
					}

					if(card && fp && pw)	bResult = TRUE;
					else	bResult = FALSE;
				}
				//Card & Face & PW
				if(ZoneProperty.card && ZoneProperty.face && ZoneProperty.password)
				{
					if(terminal_auth.Card)
					{
						if(ZoneProperty.card && UserProperty.card)	card = TRUE;
						else	card = FALSE;
					}
					else
					{
						card = FALSE;
						pMatchInfo->Property.card = 0;
					}

					if(terminal_auth.Face)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_N && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.face && UserPropertyEx.face)	face = TRUE;
						else	face = FALSE;
					}
					else
					{
						face = FALSE;
						pMatchInfo->PropertyEx.face = 0;
					}

					if(terminal_auth.Password)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_PASSWORD && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.password && UserProperty.password)	pw = TRUE;
						else	pw = FALSE;
					}
					else
					{
						pw = FALSE;
						pMatchInfo->Property.password = 0;
					}

					if(card && face && pw)	bResult = TRUE;
					else	bResult = FALSE;
				}
				//FP & Face & PW
				if(ZoneProperty.finger && ZoneProperty.face && ZoneProperty.password)
				{
					if(terminal_auth.Finger)
					{
						if(ZoneProperty.finger && UserProperty.finger)	fp = TRUE;
						else	fp = FALSE;
					}
					else
					{
						fp = FALSE;
						pMatchInfo->Property.finger = 0;
					}

					if(terminal_auth.Face)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_N && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.face && UserPropertyEx.face)	face = TRUE;
						else	face = FALSE;
					}
					else
					{
						face = FALSE;
						pMatchInfo->PropertyEx.face = 0;
					}

					if(terminal_auth.Password)
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_PASSWORD && pMatchInfo->UserID < 0)
						{
							return bResult = FALSE;
						}

						if(ZoneProperty.password && UserProperty.password)	pw = TRUE;
						else	pw = FALSE;
					}
					else
					{
						pw = FALSE;
						pMatchInfo->Property.password = 0;
					}

					if(fp && face && pw)	bResult = TRUE;
					else	bResult = FALSE;
				}
			}

			return bResult;
		}


		//memcpy(&pMatchInfo->Property, &ZoneProperty, sizeof(AUTH_PROPERTY));		

	}
	return bRet;
}

/* 2016.02.15 이재우 주석 처리함.
// DoorID 정보가 bit mask로 변경되기 전 코드
int CMainFrame::CheckAccessPermission(MATCH_INFO* pMatchInfo)
{
	int retVal = ERR_NONE;
	int SoftPassback = FALSE;


	if(CheckAntipassback(pMatchInfo) == ERR_ANTIPASSBACK)
	{
		TERMINAL_INFO* pTerminal = m_pTerminal->Find(pMatchInfo->TerminalID);

		if(pMatchInfo->TerminalType.Type == TERMINAL_TYPE_MCP040)
			if(pMatchInfo->acuPassback.Type == MCP040_PASSBACK_LEVEL_SOFT) SoftPassback = TRUE;
		else
			SoftPassback = pTerminal->SoftPassback;

		if(pTerminal->SoftPassback == TRUE) 
			retVal = ERR_SOFTPASSBACK;
		else
			return ERR_ANTIPASSBACK;
	}
	
	USER_DATA* pUserData = m_pUser->GetUserWithID(pMatchInfo->MatchedResult.UserID);
	if(pUserData == NULL) return ERR_INVALID_USER;
	
	SYSTEMTIME st;
	//GetLocalTime(&st);
	GetNativeTime(pMatchInfo->TerminalID, &st);
	
	// 출입 기간 체크
	if(pUserData->UserInfo.Authority.OptDateLimint != ACCESS_PERIOD_TYPE_NOT_USE)
	{
		
		long CurrDate = 0, StartDate = 0, EndDate = 0;
		CString str;
		str.Format("%04d%02d%02d", st.wYear, st.wMonth, st.wDay);
		CurrDate = atoi(str);
		str = pUserData->UserInfo.Authority.DateLimit;
		StartDate = atoi(str.Mid(0, 8));
		EndDate = atoi(str.Mid(8, 8));
		if(pUserData->UserInfo.Authority.OptDateLimint == ACCESS_PERIOD_TYPE_ALLOW)
		{
			if(!(CurrDate >= StartDate && CurrDate <= EndDate))
			{
				return ERR_PERMISSION;
			}
		}
		else if(pUserData->UserInfo.Authority.OptDateLimint == ACCESS_PERIOD_TYPE_RESTRICT)
		{
			if(CurrDate >= StartDate && CurrDate <= EndDate)
			{
				return ERR_PERMISSION;
			}
		}
	}
	
	// 출입 그룹 권한 체크
	char szShiftCode[SIZE_CODE4+1]={0,};
	char szAccessGroup[SIZE_CODE4+1]={0,};
	
	if(CheckAccessGroupShift(&st, pUserData->UserInfo.Authority.AccessGroup, szShiftCode) == TRUE)
		memcpy(szAccessGroup, szShiftCode, SIZE_CODE4);
	else
		memcpy(szAccessGroup, pUserData->UserInfo.Authority.AccessGroup, SIZE_CODE4);
	
	if(strncmp(szAccessGroup, NONE_DEFINED, SIZE_CODE4) == 0) // 출입그룹 미지정인 경우
	{
		if(theApp.m_sc.defNotAccess == 1) return ERR_PERMISSION; // 출입 그룹 미지정자 출입제한시는 출입불가함 (by kks)
		else return retVal; // 기본방식 ==> 항시 출입허용
	}
	
	ACCESS_GROUP_S* pGroup = (ACCESS_GROUP_S*)m_pAccessCtrl->Find(szAccessGroup, 'G');
	if(pGroup == NULL) return ERR_PERMISSION;
	
	int i = 0, j = 0;
	
	// 출입 구역 및 출입 시간 체크
	BOOL IsAccessArea = FALSE;
	
	// 2015.11.10 이재우 수정
	// 출입구역의 도어 출이시간이 4개로 확장된 부분 적용함.
	int DoorID = 0;
	if(pMatchInfo->DoorID >= 0 && pMatchInfo->DoorID < 4) DoorID = pMatchInfo->DoorID;

	for(i = 0; i < MAX_ACCESS_AREA; i ++)
	{
		ACCESS_AREA* pArea = (ACCESS_AREA*) m_pAccessCtrl->Find((char*)&pGroup->AccessArea[i], 'A');
		if(pArea)
		{
			for(j = 0; j < MAX_TERMINAL; j ++)
			{
				if(pArea->TerminalID[j] == pMatchInfo->TerminalID)
				{
					IsAccessArea = TRUE;
					// 출입 시간 체크

					if(strncmp(pArea->AccessTime[DoorID].szCode, NONE_DEFINED, SIZE_CODE4) == 0) break; // 출입시간이 미지정이면 출입 불가
					
					ACCESSCTRL_TIME* pTime = (ACCESSCTRL_TIME*)m_pAccessCtrl->Find((char*)pArea->AccessTime[DoorID].szCode, 'T');
					if(pTime)
					{
						char	szDay[5]={0,};
						BOOL	IsHoliday = FALSE;
						
						sprintf(szDay, "%02d%02d", st.wMonth, st.wDay);
						
						// 휴일 코드가 등록 되어 있는지 검색
						HOLIDAYS* pHoldays = (HOLIDAYS*)m_pAccessCtrl->Find((char*)&pTime->HolidayCode, 'H');
						if(pHoldays)
						{
							for(j = 0; j < MAX_HOLIDAYS; j++)
							{
								// 오늘이 휴일인지 체크
								long nDay = atoi(szDay);
								if(nDay == pHoldays->Holidays[j].Holiday)
									//if(strncmp(szDay, (char*)&pHoldays->Holidays[j], SIZE_CODE4) == 0)
								{
									// 오늘이 공휴일 (공휴일 코드 적용을 받는다)
									if(CheckTimezone((char*)&pTime->Hol, pMatchInfo, pUserData)) return ERR_NONE;
									IsHoliday = TRUE;
									break;
								}
							}
						}
						
						if(IsHoliday == FALSE)
						{
							// 평일 코드 적용.
							char* pWeek = (char*)&pTime->Sun;
							pWeek = pWeek + st.wDayOfWeek * SIZE_CODE4;
							if(CheckTimezone(pWeek, pMatchInfo, pUserData)) 
								return retVal;
						}
					}
					break;
				}
			}
		}
	}
	
	return ERR_PERMISSION;
}
*/

int CMainFrame::CheckAccessPermission(MATCH_INFO* pMatchInfo, AUTH_PROPERTY *pZoneProperty)
{
	int retVal = ERR_NONE;
	int SoftPassback = FALSE;


	if(CheckAntipassback(pMatchInfo) == ERR_ANTIPASSBACK)
	{
		TERMINAL_INFO* pTerminal = m_pTerminal->Find(pMatchInfo->TerminalID);

		if(pMatchInfo->TerminalType.Type == TERMINAL_TYPE_MCP040)
			if(pMatchInfo->acuPassback.Type == MCP040_PASSBACK_LEVEL_SOFT) SoftPassback = TRUE;
		else
			SoftPassback = pTerminal->SoftPassback;

		if(pTerminal->SoftPassback == TRUE) 
			retVal = ERR_SOFTPASSBACK;
		else
			return ERR_ANTIPASSBACK;
	}
	
	USER_DATA* pUserData = m_pUser->GetUserWithID(pMatchInfo->MatchedResult.UserID);
	if(pUserData == NULL) return ERR_INVALID_USER;
	
	SYSTEMTIME st;

	//GetLocalTime(&st);
	GetNativeTime(pMatchInfo->TerminalID, &st);
	
	// 출입 기간 체크
	if(pUserData->UserInfo.Authority.OptDateLimint != ACCESS_PERIOD_TYPE_NOT_USE)
	{
		
		long CurrDate = 0, StartDate = 0, EndDate = 0;
		CString str;
		str.Format("%04d%02d%02d", st.wYear, st.wMonth, st.wDay);
		CurrDate = atoi(str);
		str = pUserData->UserInfo.Authority.DateLimit;
		StartDate = atoi(str.Mid(0, 8));
		EndDate = atoi(str.Mid(8, 8));
		if(pUserData->UserInfo.Authority.OptDateLimint == ACCESS_PERIOD_TYPE_ALLOW)
		{
			if(!(CurrDate >= StartDate && CurrDate <= EndDate))
			{
				return ERR_PERMISSION;
			}
		}
		else if(pUserData->UserInfo.Authority.OptDateLimint == ACCESS_PERIOD_TYPE_RESTRICT)
		{
			if(CurrDate >= StartDate && CurrDate <= EndDate)
			{
				return ERR_PERMISSION;
			}
		}
	}
	
	// 출입 그룹 권한 체크
	char szShiftCode[SIZE_CODE4+1]={0,};
	char szAccessGroup[SIZE_CODE4+1]={0,};
	
	if(CheckAccessGroupShift(&st, pUserData->UserInfo.Authority.AccessGroup, szShiftCode) == TRUE)
		memcpy(szAccessGroup, szShiftCode, SIZE_CODE4);
	else
		memcpy(szAccessGroup, pUserData->UserInfo.Authority.AccessGroup, SIZE_CODE4);
	
	if(strncmp(szAccessGroup, NONE_DEFINED, SIZE_CODE4) == 0) // 출입그룹 미지정인 경우
	{
		if(theApp.m_sc.defNotAccess == 1) return ERR_PERMISSION; // 출입 그룹 미지정자 출입제한시는 출입불가함 (by kks)
		else return retVal; // 기본방식 ==> 항시 출입허용
	}
	
	ACCESS_GROUP_S* pGroup = (ACCESS_GROUP_S*)m_pAccessCtrl->Find(szAccessGroup, 'G');
	if(pGroup == NULL) return ERR_PERMISSION;
	
	int i = 0, j = 0;
	
	// 출입 구역 및 출입 시간 체크
	BOOL IsAccessArea = FALSE;

	////////////////////////////////////////
	// 2016.02.16 이재우 추가
	BOOL IsDoorPass = FALSE;
	BYTE DoorMask[4] = {0,};
	DoorMask[0] = (pMatchInfo->DoorBitMask & 1) ? 1 : 0;
	DoorMask[1] = (pMatchInfo->DoorBitMask & 2) ? 1 : 0;
	DoorMask[2] = (pMatchInfo->DoorBitMask & 4) ? 1 : 0;
	DoorMask[3] = (pMatchInfo->DoorBitMask & 8) ? 1 : 0;
	////////////////////////////////////////

	for(i = 0; i < MAX_ACCESS_AREA; i ++)
	{
		ACCESS_AREA* pArea = (ACCESS_AREA*) m_pAccessCtrl->Find((char*)&pGroup->AccessArea[i], 'A');
		if(pArea)
		{
			for(j = 0; j < MAX_TERMINAL; j ++)
			{
				if(pArea->TerminalID[j] == pMatchInfo->TerminalID)
				{
					IsAccessArea = TRUE;
					// 출입 시간 체크

					//if(strncmp(pArea->AccessTime[DoorID].szCode, NONE_DEFINED, SIZE_CODE4) == 0) break; // 출입시간이 미지정이면 출입 불가

					for(int door = 0; door < MAX_ACU_DOOR; door ++)
					{
						if(DoorMask[door] == 1 || pMatchInfo->TerminalType.Type != 2)
						{
							if(strncmp(pArea->AccessTime[door].szCode, NONE_DEFINED, SIZE_CODE4) == 0) continue;

							ACCESSCTRL_TIME* pTime = (ACCESSCTRL_TIME*)m_pAccessCtrl->Find((char*)pArea->AccessTime[door].szCode, 'T');
							if(pTime)
							{
								char	szDay[5]={0,};
								BOOL	IsHoliday = FALSE;
								
								sprintf(szDay, "%02d%02d", st.wMonth, st.wDay);
								
								// 휴일 코드가 등록 되어 있는지 검색
								HOLIDAYS* pHoldays = (HOLIDAYS*)m_pAccessCtrl->Find((char*)&pTime->HolidayCode, 'H');
								if(pHoldays)
								{
									for(j = 0; j < MAX_HOLIDAYS; j++)
									{
										// 오늘이 휴일인지 체크
										long nDay = atoi(szDay);
										if(nDay == pHoldays->Holidays[j].Holiday)
											//if(strncmp(szDay, (char*)&pHoldays->Holidays[j], SIZE_CODE4) == 0)
										{
											// 오늘이 공휴일 (공휴일 코드 적용을 받는다)
											if(CheckTimezone((char*)&pTime->Hol, pMatchInfo, pUserData, pZoneProperty)) return ERR_NONE;
											IsHoliday = TRUE;
											break;
										}
									}
								}
								
								if(IsHoliday == FALSE)
								{
									// 평일 코드 적용.
									char* pWeek = (char*)&pTime->Sun;
									pWeek = pWeek + st.wDayOfWeek * SIZE_CODE4;
									if(CheckTimezone(pWeek, pMatchInfo, pUserData, pZoneProperty) == TRUE) 
									{
										if(pMatchInfo->TerminalType.Type != 2) return retVal;
										IsDoorPass = TRUE;
									}
									else
									{
										DoorMask[door] = 0; // 출입권한이 없는 경우 Bit를 0으로 초기화
										//return retVal;
									}
								}
							}
						}

						if(pMatchInfo->TerminalType.Type != 2) break;
					}
					// 출입권한이 없는 Door는 0으로 clear하여 단말기로 전송한다. 
					pMatchInfo->DoorBitMask = 0;
					pMatchInfo->DoorBitMask += DoorMask[0] ? 1: 0;
					pMatchInfo->DoorBitMask += DoorMask[1] ? 2: 0;
					pMatchInfo->DoorBitMask += DoorMask[2] ? 4: 0;
					pMatchInfo->DoorBitMask += DoorMask[3] ? 8: 0;
					if(IsDoorPass) return retVal;
					break;
				}
			}
		}
	}
	
	return ERR_PERMISSION;
}

BOOL CMainFrame::CheckAccessGroupShift(SYSTEMTIME* st, char *pBeforeGroup, char *pAfterGroup)
{
	//CTime ThisTime = CTime::GetCurrentTime();
	
	/*
	char szDate[SIZE_DATEONLY+SIZE_TIMEONLY+1];
	sprintf(szDate, "%04d%02d%02d%02d%02d%02d", st->wYear, st->wMonth, st->wDay,
	st->wHour, st->wMinute, st->wSecond);
	*/
	//char szDate[SIZE_DATEONLY+1];
	//sprintf(szDate, "%04d%02d%02d", st->wYear, st->wMonth, st->wDay);
	CString strToday;
	strToday.Format("%04d%02d%02d", st->wYear, st->wMonth, st->wDay);
	
	ACCESS_GROUP_SHIFT_SCHEDULE* pObject = m_pAccessGroupShift->Find(strToday.GetBuffer(0), pBeforeGroup);
	if(pObject)
	{
		CString strBasicDate;
		strBasicDate = pObject->BasicDate;
		
		CTime Today(atoi(strToday.Mid(0,4)), atoi(strToday.Mid(4,2)), atoi(strToday.Mid(6,2)), 0, 0, 0);
		CTime BasicDate(atoi(strBasicDate.Mid(0,4)), atoi(strBasicDate.Mid(4,2)), atoi(strBasicDate.Mid(6,2)), 0, 0, 0);
		
		CTimeSpan DiffDays = Today - BasicDate;
		long Days = DiffDays.GetDays() % pObject->SpinDays;
		memcpy(pAfterGroup, &pObject->ShiftGroup[Days*SIZE_CODE4], SIZE_CODE4);
		return TRUE;
	}
	return FALSE;
}


void CMainFrame::MakeFastSearchDB(MATCH_INFO *pMatchInfo)
{
	m_pUser->MakeFastSearchDB(pMatchInfo);
}

bool CMainFrame::SendToClientACUAlarm(long cid, long tid, ALARM_DATA data, long logClass, long logDetail)
{
	bool	bResult = true;
	int		param1 = 0;

	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
	// 모든 클라이언트에 변경 알림
	ph.Start = START_MARK;
	ph.Command = CMD_NOTIFY_ACU_ALARM; // ACU(MCP-040) 알람
	ph.ClientID = cid;
	ph.TerminalID = tid;
	ph.Param1 = param1;
	ph.Param2 = MAKELONG((WORD)logDetail, (WORD)logClass);

	/*
	TIME_INFO ti;
	GetNativeTime(tid, &ti);
	*/

	memcpy(ph.Param3, &data.Time, sizeof(TIME_INFO));
	ph.ExtraDataLen = sizeof(ALARM_DATA);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&data, sizeof(ALARM_DATA));
	m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
	m_pClientPool->SendToAllClient((BYTE*)&data, ph.ExtraDataLen, 0);

	// 메일 전송 처리
	MailingProcess(cid, tid, param1, logClass, logDetail, data.Time);
	
	if(theApp.m_bDebugMessage) message_output(tid, "SendToClientACUAlarm - 3");

	return bResult;
}

bool CMainFrame::SendToClientTerminalState(long cid, long tid, long param1, long logClass, long logDetail, bool saveFlag)
{

	bool	bResult = true;
	
	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
	
	
	// 모든 클라이언트에 변경 알림
	ph.Start = START_MARK;
	ph.Command = CMD_NOTIFY_TERMINAL_STATE; //단말 상태 변경
	ph.ClientID = cid;
	ph.TerminalID = tid;
	ph.Param1 = param1;
	ph.Param2 = MAKELONG((WORD)logDetail, (WORD)logClass);

	TIME_INFO ti;
	GetNativeTime(tid, &ti);

	memcpy(ph.Param3, &ti, sizeof(TIME_INFO));

	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
	
	// 메일 전송 처리
	MailingProcess(cid, tid, param1, logClass, logDetail, ti);
	
	if(theApp.m_bDebugMessage) message_output(tid, "SendToClientTerminalState - 3");

	// 정상 출입문 이벤트(열림/닫힘) 저장 판단
	if(saveFlag)  
	{	
		// DB에 내용 저장 
		TIME_INFO st;
		memcpy(&st, ph.Param3, sizeof(st));
		CString strEventTime;
		strEventTime.Format("%04d%02d%02d%02d%02d%02d", st.year, st.mon, st.day, st.hour, st.min, st.sec);
		if(!SaveTerminalState(strEventTime, ph.TerminalID, ph.Param1, logClass, logDetail)) bResult = false;
	}

	return bResult;
}

bool CMainFrame::SendToClientACUState(long cid, long tid, long param1, long TargetID, long logClass, long logDetail, bool saveFlag)
{
	// logClass의 값에 따라 TargetID는 달라진다.
	// 20 = Partition ID (0:system, 1~4)
	// 21 = Zone ID (1~8)
	// 22 = Lock ID (1~4)
	
	bool	bResult = true;
	
	PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
	
	// 모든 클라이언트에 변경 알림
	ph.Start = START_MARK;
	ph.Command = CMD_NOTIFY_ACU_STATE; //단말 상태 변경
	ph.ClientID = cid;
	ph.TerminalID = tid;
	ph.Param1 = param1;
	ph.Param2 = MAKELONG((WORD)logDetail, (WORD)logClass);

	TIME_INFO ti;
	GetNativeTime(tid, &ti);
	ti.dummy = TargetID;

	memcpy(ph.Param3, &ti, sizeof(TIME_INFO));

	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
	
	// 메일 전송 처리
	MailingProcess(cid, tid, param1, logClass, logDetail, ti);
	
	if(theApp.m_bDebugMessage) message_output(tid, "SendToClientTerminalState - 3");

	// 정상 출입문 이벤트(열림/닫힘) 저장 판단
	if(saveFlag)
	{	
		// DB에 내용 저장
		TIME_INFO st;
		memcpy(&st, ph.Param3, sizeof(st));
		CString strEventTime;
		strEventTime.Format("%04d%02d%02d%02d%02d%02d", st.year, st.mon, st.day, st.hour, st.min, st.sec);
		if(!SaveACUState(strEventTime, ph.TerminalID, ph.Param1, TargetID, logClass, logDetail)) bResult = false;
	}

	return bResult;
}

bool CMainFrame::SaveTerminalState(LPCSTR strTime, long tid, long uid, long logClass, long logDetail)
{

	long SensorNo = 0;

	if(logClass == 6) 
	{
		SensorNo = LOBYTE(logDetail);
		logDetail = HIBYTE(logDetail);
	}
	bool bResult = true;

// 	if(logClass == 4 && logDetail == 48) 
// 	{
// 		uid = 0;
// 	}
	// DB에 내용 저장
	BYTE dwError = theApp.udbMain.dbRecordWrite("tTerminalStateLog", 6,
		"C_EventTime", COL_CHAR, strTime, strlen(strTime),
		"L_TID", COL_LONG, &tid, sizeof LONG,
		"L_UID", COL_LONG, &uid, sizeof LONG,
		"L_Class", COL_LONG, &logClass, sizeof LONG,
		"L_Detail", COL_LONG, &logDetail, sizeof LONG,
		"L_SensorNo", COL_LONG, &SensorNo, sizeof LONG);		
	if(dwError != RSP_OK)
	{
		message_output(theApp.udbMain.ErrorString("Fail to save TerminalStateLog.!!!"));
		theApp.udbMain.fStateDB = false;
		bResult = false;
	}
	return bResult;
}

bool CMainFrame::SaveACUState(LPCSTR strTime, long tid, long uid, long TargetID, long logClass, long logDetail)
{
	// logClass의 값에 따라 TargetID는 달라진다.
	// 20 = Partition ID (0:system, 1~4)
	// 21 = Zone ID (1~8)
	// 22 = Lock ID (1~4)

	bool bResult = true;
/*
	long d_targetid=0, d_partition=0, d_account=0;

	// DB에 내용 저장
	BYTE dwError = theApp.udbMain.dbRecordWrite("tTerminalStateLog", 8,
		"C_EventTime", COL_CHAR, strTime, strlen(strTime),
		"L_TID", COL_LONG, &tid, sizeof LONG,
		"L_UID", COL_LONG, &uid, sizeof LONG,
		"L_Class", COL_LONG, &logClass, sizeof LONG,
		"L_Detail", COL_LONG, &logDetail, sizeof LONG,
		"L_TargetID", COL_LONG, &ZoneID, sizeof LONG,
		"L_Partition", COL_VCHAR, &d_partition, sizeof LONG,
		"C_EventInfo", COL_VCHAR, &LockID, sizeof LONG);

	if(dwError != RSP_OK)
	{
		message_output(theApp.udbMain.ErrorString("Fail to save ACUStateLog.!!!"));
		theApp.udbMain.fStateDB = false;
		bResult = false;
	}
*/

	return bResult;
}

bool CMainFrame::SaveACUAlarm(long tid, ALARM_DATA data, int Type)
{
	// Type : 0=real time, 1=upload from terminal
	long logClass, logDetail;
	long d_TargetID = 0;
	long d_Partition = 0;
	long d_Qualifier = 0;
	long d_Account = 0;
//	long LockID = 0;
	long d_uid = 0;
	long d_SensorNo = 0;
	bool bResult = true;

	BYTE	retVal;
	CString	str;
	long	len;
	CString strTime;
	strTime.Format("%04d%02d%02d%02d%02d%02d", data.Time.year, data.Time.mon, data.Time.day, data.Time.hour, data.Time.min, data.Time.sec);

	logClass = GetACUAlarmLogClass(data.Event);
	
	if(logClass == 0) return true; // skip

	logDetail = data.Event;
	d_Partition = data.Partition;
	d_TargetID = data.TargetID;
	d_Account = data.Account;
	d_Qualifier = data.Qualifier;

	str.Format("where C_EventTime = '%s' and L_TID = %d and L_UID = %d and L_Class = %d and L_Detail = %d", strTime, tid, d_uid, logClass, logDetail);
	retVal = theApp.udbMain.dbRecordRead("tTerminalStateLog", 1, str,
		"L_UID", COL_LONG, &d_uid, sizeof LONG, &len);
	if(retVal == RSP_OK) return true; // 이미 들어있음

	// DB에 내용 저장
	BYTE dwError = theApp.udbMain.dbRecordWrite("tTerminalStateLog", 10,
		"C_EventTime", COL_CHAR, strTime, strlen(strTime),
		"L_TID", COL_LONG, &tid, sizeof LONG,
		"L_UID", COL_LONG, &d_uid, sizeof LONG,
		"L_Class", COL_LONG, &logClass, sizeof LONG,
		"L_Detail", COL_LONG, &logDetail, sizeof LONG,
		"L_Account", COL_LONG, &d_Account, sizeof LONG,
		"L_TargetID", COL_LONG, &d_TargetID, sizeof LONG,
		"L_Partition", COL_LONG, &d_Partition, sizeof LONG,
		"L_Qualifier", COL_LONG, &d_Qualifier, sizeof LONG,
		"C_EventInfo", COL_VCHAR, data.Source, SIZE_ACU_ALARM_DATA);

	if(dwError != RSP_OK)
	{
		message_output(theApp.udbMain.ErrorString("Fail to save EventAlarmForACU.!!!"));
		theApp.udbMain.fStateDB = false;
		bResult = false;
	}
	return bResult;
}

bool CMainFrame::ProcessBlacklistAttemp(LPCSTR sDate, LPCSTR sTime, long tid, long uid, bool fAlarm)
{
	bool	bResult = true;

	CString strEventTime;
	strEventTime.Format("%s%s", sDate, sTime);
	
	long logClass = 3; // 사용자 조작
	long logDetail = 39; // 블랙리스트 인증시도
	
	if(fAlarm)
	{
		TIME_INFO	ti;
		ti.year = atol(strEventTime.Mid(0,4));
		ti.mon = atol(strEventTime.Mid(4,2));
		ti.day = atol(strEventTime.Mid(6,2));
		ti.hour = atol(strEventTime.Mid(8,2));
		ti.min = atol(strEventTime.Mid(10,2));
		ti.sec = atol(strEventTime.Mid(12,2));

		// 모든 클라이언트에 알람 알림(단말기 상태 변경으로)
		PACKET_HEADER ph; memset(&ph, 0, sizeof(ph));
		ph.Start = START_MARK;
		ph.Command = CMD_NOTIFY_TERMINAL_STATE; //단말 상태 변경
		ph.ClientID = 0;
		ph.TerminalID = tid;
		ph.Param1 = uid;
		ph.Param2 = MAKELONG((WORD)logDetail, (WORD)logClass);
		memcpy(ph.Param3, &ti, sizeof(TIME_INFO));
		ph.ExtraDataLen = 0;
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum = 0;
		m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
		
		// 메일 전송 처리
		MailingProcess(0, tid, uid, logClass, logDetail, ti);
	}
	
	// 이벤트 무조건 저장
	if(!SaveTerminalState(strEventTime, tid, uid, logClass, logDetail)) bResult = false;
	
	return bResult;
}

void CMainFrame::TerminalDisconnectProc(CTerminalSocket* pObject)
{
	if(pObject == NULL) return;
	
	if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "(S)Process Terminal Disconnect", (long)pObject, pObject->m_hSocket);
	
	pObject->m_ConnectionStatus = STATUS_DISCONNEDTED;
	
	TERMINAL_STATE	ts;
	ts.state = pObject->m_curState.state;
	ts.each.conn = 0; // 단절
	
	pObject->m_curState.state = pObject->ProcTerminalState(pObject->m_TerminalInfo.TerminalID, pObject->m_curState, ts);
	
	// Logon 되어있는 소켓 삭제
	//DBInsertGateLog(pSoc->m_TerminalID, 'D');
	PACKET_HEADER ph; memset(&ph, 0, sizeof ph);
	pObject->MakeHeader(&ph, 0x02);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	
	m_pClientPool->SendToAllClient((BYTE*)&ph, LEN_HEADER, 0);
	
	if(theApp.m_bDebugMessage) message_output(pObject->m_TerminalInfo.TerminalID, "(E)Process Terminal Disconnect", (long)pObject, pObject->m_hSocket);
}

BOOL CMainFrame::TerminalServerStart()
{
	if(m_fTerminalServer) return TRUE;

	if(theApp.udbMain.fStateDB) theApp.udbMain.dbExecuteQuery("Update tTerminal SET L_Status = 0 "); // 단말기 상태 단절전환

	DWORD ret;
	ret = WSEAPI_ServerStart(1, theApp.m_sc.TerminalPort, 0, (WSEAPI_EventHandler)WSEAPINotifyCallbackForTerminal);
	if(ret != WSEAPIERR_NONE)
	{
		message_output("Terminal server start failed");
		m_fTerminalServer = FALSE;
		return FALSE;
	}
	m_fTerminalServer = TRUE;

	message_output("Terminal server is started");
	
	return TRUE;
}

BOOL CMainFrame::TerminalServerStop()
{
	DWORD ret = WSEAPI_ServerStop(theApp.m_sc.TerminalPort);
	m_pTerminalPool->Clear();

	if(m_fTerminalServer == TRUE)
	{
		message_output("Terminal Server Socket is stoped by myself");
		if(theApp.udbMain.fStateDB) theApp.udbMain.dbExecuteQuery("Update tTerminal SET L_Status = 0 "); // 단말기 상태 단절전환
	}
	m_fTerminalServer = FALSE;
	
	return TRUE;
}

BOOL CMainFrame::ClientServerStart()
{
	if(m_fClientServer) return TRUE;
	
	DWORD ret;
	ret = WSEAPI_ServerStart(1, theApp.m_sc.ClientPort, 0, (WSEAPI_EventHandler)WSEAPINotifyCallbackForClient);
	if(ret != WSEAPIERR_NONE)
	{
		message_output("Client server start failed");
		m_fClientServer = FALSE;
		return FALSE;
	}
	m_fClientServer = TRUE;
	message_output("Client server is started");
	return TRUE;
}

BOOL CMainFrame::ClientServerStop()
{
	WSEAPI_ServerStop(theApp.m_sc.ClientPort);
	m_fClientServer = FALSE;
	message_output("Client Server Socket is stoped by myself");
	return TRUE;
}

#ifdef _NVR	//hwang
BOOL CMainFrame::NVRServerStart()
{
	if(m_fNVRServer)	return TRUE;

	DWORD ret;
	ret = WSEAPI_ServerStart(1, theApp.m_sc.NVRServerPort, 0, (WSEAPI_EventHandler)WSEAPINotifyCallbackForNVR);
	if(ret != WSEAPIERR_NONE)
	{
		message_output("NVR server start failed");
		m_fNVRServer = FALSE;
		return FALSE;
	}
	m_fNVRServer = TRUE;
	message_output("NVR Server is Started");
	return TRUE;
}

BOOL CMainFrame::NVRServerStop()
{
	WSEAPI_ServerStop(theApp.m_sc.NVRServerPort);
	return TRUE;
}
#endif	//~hwang

BOOL CMainFrame::CheckBlackList(USER_DATA *pUserData)
{
	if(theApp.m_sc.blacklist == 0) return FALSE;
	if(pUserData == NULL) return FALSE;
	if(pUserData->UserInfo.IsBlackList == 0) return FALSE;
	
	return TRUE;
}

BOOL CMainFrame::GetNativeTime(long TerminalID, TIME_INFO* ti, TIME_ZONE_INFORMATION* ptziNative)
{
	BOOL retVal = FALSE;
	

	if(theApp.m_bDebugMessage) message_output("(S)GetNativeTime");

	TERMINAL_INFO* pTerminal = NULL;
	
	if(m_pTerminal)  
	{
		pTerminal = m_pTerminal->Find(TerminalID);
		if(pTerminal != NULL)
		{
			if(theApp.m_bDebugMessage) message_output(pTerminal->TerminalID, "GetNativeTime");
		}
	}

	if(pTerminal)
	{
		TimeZoneInfo tzi;
		TIME_ZONE_INFORMATION tziNative;
		
		if(m_objTzi.FindTimeZoneFromKeyName(pTerminal->tzKeyName, pTerminal->tzBias, tzi) == TRUE && pTerminal->tzUseFlag == TRUE)
		{
			tziNative = tzi.TziNative();
			if(ptziNative) memcpy(ptziNative, &tziNative, sizeof(TIME_ZONE_INFORMATION));
			MakeTimeInfo((BYTE*)ti, &tziNative);
			retVal = TRUE;
		}
		else 
		{
			MakeTimeInfo((BYTE*)ti);
		}
	}


	if(theApp.m_bDebugMessage) message_output("(E)GetNativeTime");
	return retVal;
}

BOOL CMainFrame::GetNativeTime(long TerminalID, SYSTEMTIME* st)
{
	BOOL retVal = FALSE;
	
	
	TERMINAL_INFO* pTerminal = m_pTerminal->Find(TerminalID);
	if(pTerminal)
	{
		TimeZoneInfo tzi;
		TIME_ZONE_INFORMATION tziNative;
		
		//if(m_objTzi.FindTimeZoneFromIndex(pTerminal->tzIndex, pTerminal->tzBias, tzi) == TRUE)
		if(m_objTzi.FindTimeZoneFromKeyName(pTerminal->tzKeyName, pTerminal->tzBias, tzi) == TRUE && pTerminal->tzUseFlag == TRUE)
		{
			tziNative = tzi.TziNative();
			SYSTEMTIME utc;
			GetSystemTime(&utc);
			SystemTimeToTzSpecificLocalTime(&tziNative, &utc, st);
			retVal = TRUE;
		}
		else
		{
		/*
		if(m_objTzi.GetCurrentTimeZone(tzi) == TRUE)
		{
		tziNative = tzi.TziNative();
		SYSTEMTIME utc;
		GetSystemTime(&utc);
		SystemTimeToTzSpecificLocalTime(&tziNative, &utc, st);
		retVal = TRUE;
		}
			*/
			GetLocalTime(st);
		}
	}

	return retVal;
}

long CMainFrame::IsValidMeal(long nUserID, char* szDate, char* szTime, BYTE* mealType, long nResult)
{
	CString sWhere;
	CString sWhere2;
	CString sQry;
	char szMealCode[SIZE_CODE4+1] = {0,};
	long nMealType = 99;
	char szTime1[6] = {0,}, szTime2[6] = {0,};
	char szPeriod[20] = {0,};
	char szPeriod1[9] = {0,};
	char szPeriod2[9] = {0,};
	long nMealLimit = 0;
	long nDayLimit = 0, nMonthLimit = 0;
	long nMealCount = 0, nDayCount = 0, nMonthCount = 0;
	long l_szMealCode = 0;
	long l_szMealType = 0, l_szTime1 = 0, l_szTime2 = 0, len = 0;
	char szCurrentTime[5] = {0,};
	char szToday[9] = {0,}, szMonth[7] = {0,};
	char szEventDate[9] = {0,};
	char szEventTime[5] = {0,};
	BYTE retVal = RSP_ERROR;
	SYSTEMTIME	ctime;
		
	
	if (szDate == NULL && szTime == NULL)
	{
		GetLocalTime(&ctime);

		sprintf(szEventDate, "%04d%02d%02d", ctime.wYear, ctime.wMonth, ctime.wDay);
		sprintf(szEventTime, "%02d%02d", ctime.wHour, ctime.wMinute); // by cider
	}
	else
	{
		strcpy(szEventDate, szDate);
		strcpy(szEventTime, szTime);
	}
	*mealType = 99;
	
	strcpy(szToday, szEventDate);
	strncpy(szCurrentTime, szEventTime, 4);

	if (nResult != RESULT_AUTHORIZED)
	{
		// 실패시 식수구분이 조식으로 나오는 문제 수정 요청
		sWhere.Format("");
		retVal = theApp.udbMain.dbFetchRead("iMeal", 4, sWhere,
			"L_MealType", COL_LONG, &nMealType, sizeof LONG, &len,
			"L_MealLimit", COL_LONG, &nMealLimit, sizeof LONG, &len,
			"C_MealTime1", COL_CHAR, szTime1, sizeof szTime1, &l_szTime1,
			"C_MealTime2", COL_CHAR, szTime2, sizeof szTime2, &l_szTime2
			);

		if (retVal == RSP_OK)
		{
			while (theApp.udbMain.dbFetchGet() == RSP_OK)
			{
				if (szTime1[0] == '0' && szTime2[0] == '+')
				{
					if (strcmp(szCurrentTime, &szTime1[1]) >= 0 && strcmp(szCurrentTime, "2400") <= 0)
					{
						*mealType = (BYTE)nMealType;
						break;
					}
					else if (strcmp(szCurrentTime, "0000") >= 0 && strcmp(szCurrentTime, &szTime2[1]) <= 0)
					{
						*mealType = (BYTE)nMealType;

						GetDiffDate(szToday, szEventDate, -1);
						break;
					}
				}
				else
				{
					if (strcmp(szCurrentTime, &szTime1[1]) >= 0 && strcmp(szCurrentTime, &szTime2[1]) <= 0)
					{
						*mealType = (BYTE)nMealType;
						if (szTime1[0] == '+' && szTime2[0] == '+')
						{
							GetDiffDate(szToday, szEventDate, -1);
						}
						break;
					}
				}
			}
		}
		theApp.udbMain.dbFetchEnd();
		return nResult;
	}

	long nReturn = 0;
	BOOL IsFoundMealType = FALSE;

	sWhere.Format(" WHERE a.C_Code = b.C_Meal and b.L_UID = %d and a.C_Code <> '****' ", nUserID);
	retVal  = theApp.udbMain.dbRecordRead(" tMealType a, tEmploye b " , 4, sWhere,
		"a.C_Code", COL_CHAR, szMealCode, sizeof szMealCode, &l_szMealCode,
		"a.L_DayLimit", COL_LONG, &nDayLimit, sizeof LONG, &len,
		"a.L_MonthLimit", COL_LONG, &nMonthLimit, sizeof LONG, &len,
		"a.C_Period", COL_CHAR, szPeriod, sizeof szPeriod, &len
		);
	
	if (retVal != RSP_OK)
	{
		return RESULT_FAIL_NOT_EXISTS_MEALCODE;
	}
		
	// 식수시간
	sWhere.Format(" WHERE a.C_Code1 = '%s' and a.C_Code2 = b.C_Code ", szMealCode);
	retVal = theApp.udbMain.dbFetchRead("tMealInfo a, iMeal b", 4, sWhere,
		"b.L_MealType",		COL_LONG,	&nMealType,		sizeof LONG,		&len,
		"b.L_MealLimit",	COL_LONG,	&nMealLimit,	sizeof LONG,		&len,
		"b.C_MealTime1",	COL_CHAR,	szTime1,		sizeof szTime1,		&l_szTime1,
		"b.C_MealTime2",	COL_CHAR,	szTime2,		sizeof szTime2,		&l_szTime2
		);
	
	if (retVal == RSP_OK)
	{
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if (szTime1[0] == '0' && szTime2[0] == '+')
			{
				if (strcmp(szCurrentTime, &szTime1[1]) >= 0 && strcmp(szCurrentTime, "2400") <= 0)
				{
					IsFoundMealType = TRUE;
					*mealType = (BYTE)nMealType;
					break;
				}
				else if (strcmp(szCurrentTime, "0000") >= 0 && strcmp(szCurrentTime, &szTime2[1]) <= 0)
				{
					IsFoundMealType = TRUE;
					*mealType = (BYTE)nMealType;

					GetDiffDate(szToday, szEventDate, -1);
					break;
				}
			}
			else
			{
				if (strcmp(szCurrentTime, &szTime1[1]) >= 0  && strcmp(szCurrentTime, &szTime2[1]) <= 0)
				{
					IsFoundMealType = TRUE;
					*mealType = (BYTE)nMealType;
					if (szTime1[0] == '+' && szTime2[0] == '+')
					{
						GetDiffDate(szToday, szEventDate, -1);
					}
					break;
				}
			}
		}
	}
	theApp.udbMain.dbFetchEnd();
	
	if (!IsFoundMealType) 
	{
		*mealType = 99;
		return RESULT_FAIL_MEALTIME;
	}
	
	// 기간제한
	if (szPeriod[0] == 'Y')
	{
		strncpy(szPeriod1, &szPeriod[2], 8);
		strncpy(szPeriod2, &szPeriod[11], 8);
		if (strcmp(szToday, szPeriod1) < 0 || strcmp(szToday, szPeriod2) > 0)
		{
			return RESULT_FAIL_PERIOD;
		}
	}

	sWhere2.Format("WHERE b.L_result = 0 \
										   and a.C_Date = b.C_Date \
										   and a.C_Time = b.C_Time \
										   and a.L_TID = b.L_TID \
										   and a.L_UID = b.L_UID \
										   and a.L_UID = %d", nUserID);
	
	// 끼니제한
	sWhere.Format(" and a.C_StatsDate = '%s' and a.L_MealType = %d ", szToday, nMealType);
	sWhere = sWhere2 + sWhere;
	
	theApp.udbMain.dbRecordRead("tMealEnter a, tEnter b", 1, sWhere,
		"SUM(a.L_Mealcount)", COL_LONG, &nMealCount, sizeof LONG, &len);
	
	
	// 일제한
	sWhere.Format(" and a.C_StatsDate = '%s' ", szToday);
	sWhere = sWhere2 + sWhere;
	
	theApp.udbMain.dbRecordRead("tMealEnter a, tEnter b", 1, sWhere,
		"SUM(a.L_Mealcount)", COL_LONG, &nDayCount, sizeof LONG, &len);
	
	
	// 월제한
	strncpy(szMonth, szToday, 6);
	sWhere.Format(" and a.C_StatsDate like '%s%%' ", szMonth);
	sWhere = sWhere2 + sWhere;
	
	theApp.udbMain.dbRecordRead("tMealEnter a, tEnter b", 1, sWhere,
		"SUM(a.L_Mealcount)", COL_LONG, &nMonthCount, sizeof LONG, &len);
	
	if (nMealLimit != 0 && nMealLimit <= nMealCount)
	{
		nReturn = RESULT_FAIL_MEAL_LIMIT;
	}
	
	if(nDayLimit  != 0 && nDayLimit <= nDayCount)
	{
		nReturn = RESULT_FAIL_DAY_LIMIT;
	}
	
	if (nMonthLimit != 0 && nMonthLimit <= nMonthCount)
	{
		nReturn = RESULT_FAIL_MONTH_LIMIT;
	}
	
	return nReturn;
}

LRESULT CMainFrame::OnReloadMemoryPool(WPARAM wParam, LPARAM lParam)
{
	// Terminal, Client 통신 단절 ==> Memory Reload ==> Terminal, Client Start
	ClientServerStop();
	TerminalServerStop();

	if(wParam == 0)
	{
		message_output("[Reload] Terminal Memory Pool from Database.!!!");
		AllocTerminal();
	}
	if(wParam == 1)
	{
		message_output("[Reload] User  Memory Pool from Database.!!!");
		AllocUserData();
	}
	
	ClientServerStart();
	TerminalServerStart();
#ifdef _NVR 	//hwang
	NVRServerStart();
#endif
	return 0;
}

long CMainFrame::GetMealType(long uid, char * time)
{	
	long d_mealType;
	char d_mealTime1[6]; long l_mealTime1;
	char d_mealTime2[6]; long l_mealTime2;
	long len;
	

	CString strQuery;
	strQuery.Format("WHERE a.C_Code = b.C_Code2 AND b.C_Code1 = (SELECT C_Meal FROM tEmploye WHERE L_UID = %d)", uid);
	byte retVal = theApp.udbMain.dbFetchRead("iMeal a, tMealInfo b", 3, strQuery,		
		"a.L_MealType"	,COL_LONG, &d_mealType, sizeof(LONG), &len,
		"a.C_MealTime1"	,COL_CHAR, d_mealTime1, sizeof(d_mealTime1), &l_mealTime1,
		"a.C_MealTime2"	,COL_CHAR, d_mealTime2, sizeof(d_mealTime2), &l_mealTime2
		);
	while (retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbFetchGet();
		if (retVal == RSP_OK)
		{			
			CString cmpTime = time;
			cmpTime = cmpTime.Left(4);
			CString time1 = d_mealTime1;
			time1 = time1.Right(4);
			CString time2 = d_mealTime2;
			time2 = time2.Right(4);
			

			if(d_mealTime2[0] == '+')
			{
				if (time1 < cmpTime)
				{
					theApp.udbMain.dbFetchEnd();
					return d_mealType;
				}
			}
			else
			{
				if (time1 < cmpTime && cmpTime < time2)
				{
					theApp.udbMain.dbFetchEnd();
					return d_mealType;
				}
			}
			
		}
	}

	theApp.udbMain.dbFetchEnd();
	
    return -1;
}

void CMainFrame::GetStatsDateForMeal(long pUid, long pMealType, char *pMealDate, char *pMealTime, char *pStatsDate)
{
	BYTE retVal = RSP_ERROR;
	CString str;
	
	char szMealTime[5] = {0,};
	char szMealTime1[6] = {0,};		long l_szMealTime1 = 0;
	char szMealTime2[6] = {0,};		long l_szMealTime2 = 0;
	
	str = pMealTime;
	sprintf(szMealTime, "%04s", str.Left(4));
	
	str.Format("WHERE a.C_Code = b.C_Code2 AND a.L_MealType = %d AND C_Code1 = (SELECT C_Meal FROM tEmploye WHERE L_UID = %d)", pMealType, pUid);
	retVal = theApp.udbMain.dbRecordRead("iMeal a, tMealInfo b", 2, str
		, "a.C_MealTime1"	, COL_CHAR	, szMealTime1	, sizeof szMealTime1	, &l_szMealTime1
		, "a.C_MealTime2"	, COL_CHAR	, szMealTime2	, sizeof szMealTime2	, &l_szMealTime2
		);
	if (retVal == RSP_OK)
	{
		sprintf(pStatsDate, pMealDate);
		
		if (szMealTime2[0] == '+')
		{
			str.Format("%08s%06s", pMealDate, pMealTime);
			
			COleDateTime dtMealTime;
			dtMealTime.SetDateTime(atoi(str.Mid(0, 4)), atoi(str.Mid(4, 2)), atoi(str.Mid(6, 2))
				, atoi(str.Mid(8, 2)), atoi(str.Mid(10, 2)), atoi(str.Mid(12, 2)));
			dtMealTime -= COleDateTimeSpan(1, 0, 0, 0);
			
			if (szMealTime1[0] == '0')
			{
				if (strcmp(szMealTime, "0000") >= 0 && strcmp(szMealTime, &szMealTime2[1]) <= 0)
				{
					sprintf(pStatsDate, "%04d%02d%02d", dtMealTime.GetYear(), dtMealTime.GetMonth(), dtMealTime.GetDay());
				}
			}
			else if (szMealTime1[0] == '+')
			{
				if (strcmp(szMealTime, &szMealTime1[1]) >= 0 && strcmp(szMealTime, &szMealTime2[1]) <= 0)
				{
					sprintf(pStatsDate, "%04d%02d%02d", dtMealTime.GetYear(), dtMealTime.GetMonth(), dtMealTime.GetDay());
				}
			}
		}
	}
	else
	{
		message_output("Fail to Get StatsDate For Meal.!!!");
	}
}

void CMainFrame::RefreshNvrConfig(long ChannelID, int Proc)
{
//#ifdef _NO_NVR
#ifndef _NVR
	return;
#else

	long idx = ChannelID -1;
	DWORD dwLen;
	CString str;
	//UNIONCONFIG NvrConfig; 
	memset(&m_NvrConfig, 0, sizeof(UNIONCONFIG));

	char szPath[MAX_PATH+1];
	sprintf(szPath, "%snvc.ini", theApp.m_szInstallDir);

	
	long nTid;
	long nNvrChannel[4];
	BYTE retVal = theApp.udbMain.dbFetchRead("tTerminal", 5, "",
		"L_ID", COL_LONG, &nTid, sizeof(LONG), &dwLen,
		"L_NvrChannel1", COL_LONG, &nNvrChannel[0], sizeof(LONG), &dwLen,
		"L_NvrChannel2", COL_LONG, &nNvrChannel[1], sizeof(LONG), &dwLen,
		"L_NvrChannel3", COL_LONG, &nNvrChannel[2], sizeof(LONG), &dwLen,
		"L_NvrChannel4", COL_LONG, &nNvrChannel[3], sizeof(LONG), &dwLen);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbFetchGet();
		if(retVal == RSP_OK)
		{
			TERMINAL_INFO* pTerminal = m_pTerminal->Find(nTid);			
			if(pTerminal)
			{
				for(int i = 0; i < 4; i++)
				{
					pTerminal->NvrChannel[i] = nNvrChannel[i];
				}
			}
		}
	}
	theApp.udbMain.dbFetchEnd();

	if(GetServerConfig() == FALSE) return;

	m_NvrConfig.live_port = theApp.m_sc.NvrLivePort;
	m_NvrConfig.search_port = theApp.m_sc.NvrSearchPort;

	if(m_pNVRSocket != NULL)
	{
		BYTE extData[SOCKET_BUFFSIZE] = {0,};

		memcpy(&extData[LEN_HEADER], &m_NvrConfig, sizeof(UNIONCONFIG));

		PACKET_HEADER ph;
		ph.Start = START_MARK;
		ph.Command = 0xA8;
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE *)&ph);
		ph.ExtraDataLen = sizeof(UNIONCONFIG);
		ph.ExtraCheckSum = GetExtraCheckSum(&extData[LEN_HEADER], ph.ExtraDataLen);

		memcpy(&extData[0], &ph, LEN_HEADER);

		if(WSEAPI_SendData(m_pNVRSocket->m_hSocket, extData, LEN_HEADER + ph.ExtraDataLen, 0) == WSEAPIERR_ERROR)
		{
			message_output("RefreshNVRConfig SendData Error!!");
		}
	}


	if(theApp.m_bDebugMessage)	message_output("CMainFrame::RefreshNvrConfig ==> RestartNvrEngine(TRUE)");
#endif
}


void CMainFrame::GetMacAddr(BYTE* pbMacAddr)
{
	PIP_ADAPTER_INFO pAdapterInfo;
	PIP_ADAPTER_INFO pAdapter = NULL;

	ULONG ulOutBufLen = sizeof(IP_ADAPTER_INFO);
	DWORD dwRetVal;

	pAdapterInfo = (PIP_ADAPTER_INFO)malloc(sizeof(IP_ADAPTER_INFO));
	if((dwRetVal=GetAdaptersInfo(pAdapterInfo, &ulOutBufLen)) == ERROR_BUFFER_OVERFLOW)
	{
		free(pAdapterInfo);
		pAdapterInfo = (IP_ADAPTER_INFO *) malloc (ulOutBufLen); 
	}
	if ((dwRetVal = GetAdaptersInfo( pAdapterInfo, &ulOutBufLen)) == NO_ERROR) 
	{
		pAdapter = pAdapterInfo;
		while (pAdapter) 
		{
			memcpy(pbMacAddr, pAdapter->Address, 6);
			pAdapter = pAdapter->Next;
		}
	}
	free(pAdapterInfo);

}


BOOL CMainFrame::GetACUPassbackWithReaderID(long TerminalID, UINT ReaderID, ACU_PASSBACK* acuPassback)
{
	DWORD len;
	CString str; 
	str.Format("where L_TID=%d and L_RID=%d", TerminalID, ReaderID);

	BYTE retVal = theApp.udbMain.dbRecordRead("iPassback", 4, str,
		"C_AreaIn", COL_VCHAR, acuPassback->AreaIn, sizeof(acuPassback->AreaIn), &len,
		"C_AreaOut", COL_VCHAR, acuPassback->AreaOut, sizeof(acuPassback->AreaOut), &len,
		"L_Type", COL_LONG, &acuPassback->Type, sizeof(LONG), &len,
		"C_LockoutTime", COL_VCHAR, acuPassback->LockoutTime, sizeof(acuPassback->LockoutTime), &len);
	if(retVal != RSP_OK)
	{
		return FALSE;
	}

	return TRUE;
}

//hwang : 인증수단 확장
BOOL CMainFrame::ConvertUserAuthValue()
{
	CUDBClient udb2;
	if(udb2.svrConnect(g_DBServerInfo.szUDBServerIP, g_DBServerInfo.UDBServerPort) != RSP_OK)
	{
		message_output("ConvertUserAuthTypeEx - UDB2 svrConnect Fail");
		return FALSE;
	}

	if(udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		message_output("ConvertUserAuthTypeEx - UDB2 dbConnect Fail");
		return FALSE;
	}


	long d_id;				long l_id;
	long d_identify;		long l_identify;
	long d_faceidentify;	long l_faceidentify;
	long d_irisidentify;	long l_irisidentify;
	long d_authtype;		long l_authtype;
	long d_tid;				long l_tid;

	long nPrevUserID = 0;

	CString strTable, strQ;
	strQ.Format("on tu.L_ID = ta.L_UID where tu.L_AuthValue < 0 or tu.L_AuthValue is null");
	strTable.Format("tUser tu left outer join iTerminalAdmin ta");

	USER_PROPERTY up;
	USER_PROPERTY_EX up_ex;
	
	BYTE byAuth[2];
	long d_authvalue;

	BYTE retVal = theApp.udbMain.dbFetchRead(strTable, 6, strQ,
		"tu.L_ID", COL_LONG, &d_id, sizeof(d_id), &l_id,
		"tu.L_Identify", COL_LONG, &d_identify, sizeof(d_identify), &l_identify,
		"tu.L_FaceIdentify", COL_LONG, &d_faceidentify, sizeof(d_faceidentify), &l_faceidentify,
		"tu.L_IrisIdentify", COL_LONG, &d_irisidentify, sizeof(d_irisidentify), &l_irisidentify,
		"tu.L_AccessType", COL_LONG, &d_authtype, sizeof(d_authtype), &l_authtype,
		"ta.L_TID", COL_LONG, &d_tid, sizeof(d_tid), &l_tid);

	while(retVal == RSP_OK)
	{
		memset(&up, 0x00, sizeof(up));
		memset(&up_ex, 0x00, sizeof(up_ex));
		memset(&byAuth, 0x00, sizeof(byAuth));
		d_authvalue = 0;

		retVal = theApp.udbMain.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(nPrevUserID == d_id)
			{
				continue;
			}

			GetUserPropertyFromAuthType(d_authtype, &up);
			
//			if(d_tid > 0)	//관리자가 존재한다면
//			{
//				up.admin = 1;
//			}

			if(d_authtype < 13)
			{
				if(d_identify > 0)
				{
					up.identify = 1;
				}
			}
			else	//얼굴인증 포함.
			{
				if(d_authtype == 25)		//기존 인증수단에서 4개조합인경우 pw를 제외시킨다.(스펙)
				{
					up.password = 0;
				}
				if(d_faceidentify > 0)
				{
					up.identify = 1;
				}
				up_ex.face = 1;
			}
			
			memcpy(&byAuth[0], &up, sizeof(USER_PROPERTY));
			memcpy(&byAuth[1], &up_ex, sizeof(USER_PROPERTY_EX));

			d_authvalue = byAuth[0] << 0;
			d_authvalue += byAuth[1] << 8;

			strQ.Format("where L_ID = %d", d_id);
			udb2.dbRecordUpdate("tUser", 1, strQ,
				"L_AuthValue", COL_LONG, &d_authvalue, sizeof(d_authvalue));

			nPrevUserID = d_id;
		}
	}
	theApp.udbMain.dbFetchEnd();	



	//타임존
	AUTH_PROPERTY auth_property;
	char d_code[SIZE_CODE4 + 1];			long l_code;
	char d_remark[SIZE_REMARK + 1];			long l_remark;	
	long nRemarkCount = 0;
	strQ.Format("where (L_AuthValue < 0 or L_AuthValue is null) and C_Code <> '****'");
	retVal = theApp.udbMain.dbFetchRead("cTimeZone", 3, strQ,
		"C_Code", COL_VCHAR, d_code, sizeof(d_code), &l_code,
		"L_AuthType", COL_LONG, &d_authtype, sizeof(LONG), &l_authtype,
		"C_Remark", COL_VCHAR, d_remark, sizeof(d_remark), &l_remark);

	while(retVal == RSP_OK)
	{
		memset(&auth_property, 0x00, sizeof(auth_property));

		memset(&byAuth, 0x00, sizeof(byAuth));		
		d_authvalue = 0;
		nRemarkCount = 0;

		retVal = theApp.udbMain.dbFetchGet();
		if(retVal == RSP_OK)
		{
			ConvertTimeZoneAuthTypeExToAuthProperty(d_authtype, &auth_property);

			if(d_authtype < 13)
			{

			}
			else	//얼굴인증 포함.
			{
				if(d_authtype == 26)		//기존 인증수단에서 4개조합인경우 pw를 제외시킨다.(스펙)
				{
					auth_property.password = 0;
				}
				auth_property.face = 1;
			}

			memcpy(&byAuth[0], &auth_property, sizeof(AUTH_PROPERTY));			
			
			d_authvalue = byAuth[0] << 0;			
			
			if(strlen(d_remark) > 0)
			{
				nRemarkCount = strlen(d_remark) / 2;
			}

			for(int i = 0; i < nRemarkCount; i++)
			{
				sprintf(&d_remark[i*3], "%03d", d_authvalue);
			}

			strQ.Format("where C_Code = '%s'", d_code);
			udb2.dbRecordUpdate("cTimeZone", 2, strQ,
				"L_AuthValue", COL_LONG, &d_authvalue, sizeof(d_authvalue),
				"C_Remark", COL_VCHAR, d_remark, strlen(d_remark));			
		}
	}
	theApp.udbMain.dbFetchEnd();


	udb2.dbDisconnect();
	udb2.svrDisconnect();

	return TRUE;
}

USER_DATA * CMainFrame::FindUserWithUUID(byte * pUUID)
{
	return m_pUser->FindUUID(pUUID);
}


long CMainFrame::CompareMobileKey(MATCH_INFO *mi, PK_NO_MODE_MKEY_INFO MkeyInfo)
{
	//기간 비교
	COleDateTime nowTime = COleDateTime::GetCurrentTime();	
	CString strNowTime;
	strNowTime.Format("%04d%02d%02d%02d%02d", nowTime.GetYear(), nowTime.GetMonth(), nowTime.GetDay(), nowTime.GetHour(), nowTime.GetMinute());

	int nPlus = 1;			// 기간범위에서 시작일, 종료일의 각 월/일이 -1로 처리되어 오므로     여기에서 각 월, 일을 +1로 처리해야 함.
	char sTemp[2 + 1] = {0,};
	CString strStartDate, strEndDate;	

	for(int i = 0; i < 5; i++)
	{
		if(i == 1 || i == 2)	//월 , 일 이라면
		{
			sprintf(sTemp, "%02d", MkeyInfo.startdate[i] + 1);
			strStartDate += sTemp;
			
			sprintf(sTemp, "%02d", MkeyInfo.enddate[i] + 1);
			strEndDate += sTemp;
		}
		else
		{		
			sprintf(sTemp, "%02d", MkeyInfo.startdate[i]);
			strStartDate += sTemp;
			
			sprintf(sTemp, "%02d", MkeyInfo.enddate[i]);
			strEndDate += sTemp;
		}
	}
	if( atol(strStartDate) <= atol(strNowTime.Mid(2)) && atol(strEndDate) >= atol(strNowTime.Mid(2)) )
	{
		//기간내 범위
	}
	else
	{
		//기간 초과
		CString strMsg;
		strMsg.Format("CompareMobileKey() -> StartDate:[%s] , EndDate:[%s]", strStartDate, strEndDate);
		message_output(strMsg);
		
		if( atol(strStartDate) > atol(strNowTime.Mid(2)) )
			return RESULT_PERIOD_BEFORE;
		else
			return RESULT_PERIOD_EXPIRE;		
	}
	

	// 전화번호 비교
	char mkey_phone[SIZE_MOBILEPHONE + 1] = {0,};
	char real_phone[SIZE_MOBILEPHONE + 1] = {0,};
	memcpy(&mkey_phone, &MkeyInfo.mkeyInfo.phone_num, sizeof(MkeyInfo.mkeyInfo.phone_num));
	memcpy(&real_phone, &MkeyInfo.realInfo.phone_num, sizeof(MkeyInfo.realInfo.phone_num));
	if(strcmp(mkey_phone, real_phone) == 0)
	{
		//성공
	}
	else
	{
		//전화번호 불일치	
		CString strMsg;
		strMsg.Format("MKey PHone:[%s], Real Phone:[%s]", mkey_phone, real_phone);
		message_output(strMsg);
		return RESULT_DISCORD_PHONENUMBER;		
	}

	return RESULT_AUTHORIZED;
}

BYTE CMainFrame::UpdateImkeyInfo(long uid, LPCTSTR keyno, LPCTSTR period)
{
	CString strQ;
	strQ.Format("where L_UID = %d", uid);
	BYTE retVal = theApp.udbMain.dbRecordUpdate("iUserMobileKey", 2, strQ,
		"C_KeyNo", COL_VCHAR, keyno, strlen(keyno),
		"C_ImkeyPeriod", COL_VCHAR, period, strlen(period));
	
	return retVal;
}

// #ifdef _CMD_PROCESS	//2015-12-10	황덕하
// void CMainFrame::UpdateUserToCmdProcess(long nState, USER_DATA *pUserData)
// {
// 	CClientSocket *pCmdSocket = m_pClientPool->FindCmdProcess();
// 	if(pCmdSocket)
// 	{
// 		PACKET_HEADER ph;		
// 		memset(&ph, 0x00, sizeof(PACKET_HEADER));
// 		ph.Start = START_MARK;
// 		ph.Command = CMD_SEND_USER3;
// 		ph.TerminalID = 0;
// 		ph.Param3[3] = nState;		//1: Add, 2: Modify, 3: Delete
// 		ph.ExtraDataLen = 0;//sizeof(USER_DATA);
// 		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
// 		ph.ExtraCheckSum = 0;//GetExtraCheckSum((BYTE*)pUserData, ph.ExtraDataLen);						
// 		m_pClientPool->SendPacketToClient(pCmdSocket, ph, NULL);//(BYTE*)pUserData);
// 	}
// }
// #endif //_CMD_PROCESS

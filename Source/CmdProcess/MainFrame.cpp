// MainFrame.cpp : implementation of the CMainFrame class
//

#include "stdafx.h"
#include "CmdProcess.h"

#include "MainFrame.h"
#include "NTServiceThread.h"
#include "MsgOutThread.h"
#include "Util.h"
#include "CheckThread.h"
#include "DBFunction.h"

#include "TerminalSocket.h"
#include "TerminalSocketPool.h"
#include "CmdDownThread.h"

#include "User.h"
#include "Terminal.h"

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
HANDLE				g_hEventMsgOut;
CPtrList			g_lstMsgOut;
char				g_szInstallPath[MAX_PATH+1];

CCheckThread		*g_pCheckThread;
CMsgOutThread		*g_pMsgOutThread;



/////////////////////////////////////////////////////////////////////////////
// CMainFrame

IMPLEMENT_DYNCREATE(CMainFrame, CFrameWnd)

BEGIN_MESSAGE_MAP(CMainFrame, CFrameWnd)
	//{{AFX_MSG_MAP(CMainFrame)
	ON_MESSAGE(WM_THREAD_REQUEST, OnThreadMessage)
	ON_MESSAGE(UM_SOCKET_CLOSE, OnSocketClose)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_MESSAGE(WM_SERVER_INITIALIZE, OnServerInitialize)
	ON_WM_CREATE()
	ON_WM_COPYDATA()
	ON_WM_TIMER()
	ON_WM_CLOSE()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

static UINT indicators[] =
{
	ID_SEPARATOR,           // status line indicator
	ID_INDICATOR_CAPS,
	ID_INDICATOR_NUM,
	ID_INDICATOR_SCRL,
};

/////////////////////////////////////////////////////////////////////////////
// CMainFrame construction/destruction

CMainFrame::CMainFrame()
{
	// TODO: add member initialization code here
	
	m_nCmdIndex = 0;
	g_pCheckThread = NULL;
	m_pCmdDownThread = NULL;
	m_pCmdMakeThread = NULL;

	g_hEventMsgOut = CreateEvent(NULL, TRUE, FALSE, NULL);
	g_pMsgOutThread = NULL;
	g_lstMsgOut.RemoveAll();

	m_pUser = NULL;
	m_pTerminal = NULL;

	m_bTerminate = FALSE;

	InitializeGCS(GCS_MSGOUT, "csMsgOut");

	m_pTerminalPool = new CTerminalSocketPool(*this);	

	// Initialize Global CS
	InitializeGCS(GCS_AUTH, "csAuth");
	InitializeGCS(GCS_LOGREQ, "csLogReq");
	InitializeGCS(GCS_PICTURE, "csPicture");
	
	InitializeGCS(GCS_TCMDDOWN, "csCmdDown"); // pack #1.

	m_hUCBioAPI = NULL;
//	m_hUCBioAPIForVerify = NULL;
}

CMainFrame::~CMainFrame()
{
	SAFE_DELETE(m_pNTServiceThread);
}

int CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct)
{
	if (CFrameWnd::OnCreate(lpCreateStruct) == -1)
		return -1;

	message_output("CMainFrame::OnCreate() Start");
	
	bStopProcess = false;

	m_Arg.argc = 2;
	m_Arg.argv[1] = ((CCmdProcessApp *)AfxGetApp())->m_lpCmdLine;
	m_Arg.hWnd = m_hWnd;
	
	// NT계열과 98계열을 구분하여 처리하기 위함이다.
	m_dwPlatformId = GetOsVersion();
	
	m_fInitializeServer = false;

#ifndef _DEBUG
	m_pNTServiceThread = new CNTServiceThread(*this);
#endif
	
	
	//g_pCheckThread = new CCheckThread(*this);  위치이동 by cider
	
	// Message Thread 생성
	g_pMsgOutThread = new CMsgOutThread(*this);
	
	
	if(stricmp(m_Arg.argv[1], "-v") == 0 ||
		stricmp(m_Arg.argv[1], "-i") == 0 ||
		stricmp(m_Arg.argv[1], "-u") == 0)
	{
		if(stricmp(m_Arg.argv[1], "-i") == 0)
		{

		}	
		return true;
	}

	if(theApp.pSocket == NULL)
	{
		return 0;
	}
	theApp.pSocket->RegisterWnd(m_hWnd);
	

	//Main DB 연결 시도
	if(DBConnect_Main() == TRUE)
	{
		if(InitializeServer()== TRUE)	
		{
			m_fInitializeServer = true;
		}

		DBConnect_Sub();  //by cider
	}

	g_pCheckThread = new CCheckThread(*this);
	SetTimer(TIMER_ID_CHECKTHREAD, 300000, NULL);  //5분 마다
	// 서버 홀딩 방지용 Wath Dog 기능
	SetTimer(TIMER_ID_WATCH_DOG, TIME_WATCH_DOG_SEC*1000, NULL); // Watch Dog 주기적으로 Write함
	
	WatchDog_Enable(true);

	return 0;
}

BOOL CMainFrame::PreCreateWindow(CREATESTRUCT& cs)
{
	if( !CFrameWnd::PreCreateWindow(cs) )
		return FALSE;
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return TRUE;
}

/////////////////////////////////////////////////////////////////////////////
// CMainFrame diagnostics

#ifdef _DEBUG
void CMainFrame::AssertValid() const
{
	CFrameWnd::AssertValid();
}

void CMainFrame::Dump(CDumpContext& dc) const
{
	CFrameWnd::Dump(dc);
}

#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CMainFrame message handlers


DWORD CMainFrame::GetOsVersion()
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


LRESULT CMainFrame::OnSocketClose(WPARAM wParam, LPARAM lParam)  //BYTE *rcvBuf, long rcvLen)
{
	message_output("OnSocketClose!!!");
	theApp.pSocket->Close();
	theApp.m_bConnect = FALSE;
	theApp.m_bLogon = FALSE;
	theApp.m_bSend = FALSE;
	KillTimer(TIMER_ID_TERMINALLIST);
	m_pTerminalPool->Clear();

	return 0;
}


LRESULT CMainFrame::OnSocketReceive(WPARAM wParam, LPARAM lParam)
{
	BYTE *rcvBuf = (LPBYTE)wParam;
	long rcvLen = (long)lParam;
	
	if(rcvLen < LEN_HEADER) return 0L;

	BYTE recvData[SOCKET_BUFFSIZE];
	int recvLen = 0;

 	recvLen = rcvLen;
 	memcpy(recvData, (void*)rcvBuf, rcvLen);

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	
	switch(ph.Command)
	{
	case CMD_BROADCAST_SYNCH_DATA:
		{
			switch(ph.Param1)
			{
				case JOB_CLASS_CONFIG:
				{
					GetServerConfig();
					break;
				}
				case JOB_CLASS_TERMINAL:
				{
					long nTid = 0;
					memcpy(&nTid, &ph.Param3[0], 4);
					ChangeTerminalInfo(ph.Param2, nTid);
					break;
				}
				case JOB_CLASS_EMPLOYE:
				{
#ifdef _USE_MEMDB // CreateCommandForInsertUser에서 처리함.
					CHANGED_USERDATA_PROPERTY_1 up1;
					memcpy(&up1, &ph.Param3[4], 1);
					long TargetID = 0;
					memcpy(&TargetID, (BYTE*)ph.Param3, sizeof(LONG));
					ChangeUserInfo(ph.Param2, TargetID, &up1, NULL);
#endif
					break;
				}
			}
		}
		break;
	case CMD_TEST_COMMAND:		//Polling check
		{
			theApp.m_nPollingCount = 0;
		}
		break;
	case CMD_REQUEST_CLIENTLOGON:
		{
			if(ph.ErrorCode[0] == '0')	//No Error
			{
				theApp.m_bLogon = TRUE;
				theApp.m_bSend = FALSE;  
				theApp.m_cid = ph.ClientID;
				message_output("Logon Success!!!", ph.ClientID);

				//RequestTerminalInfo();
				SetTimer(TIMER_ID_TERMINALLIST, 120000, NULL); // 2분 후 터미널리스트 요청
				SetTimer(TIMER_ID_SEND, 180000, NULL);  //로그온 3분후 전송
			}
		}
		break;
	//tComma ndDown  응답 => 삭제	
	case CMD_SEND_USER3:
	case CMD_SEND_USER3_FACE:
		{
// 			char szLog[1024];
// 			sprintf(szLog, "recv> tid=%d, cid=%d", ph.TerminalID, ph.ClientID);
// 			message_output(szLog);
			
			if(ph.Param3[3] > 0)	//사용자 메모리DB 갱신
			{
// 				USER_DATA UserData;		memset(&UserData, 0x00, sizeof(UserData));
// 				memcpy(&UserData, &rcvBuf[LEN_HEADER], ph.ExtraDataLen);
// 
// 				switch(ph.Param3[3])
// 				{
// 				case 0x01:
// 					m_pUser->Add(&UserData);
// 					break;
// 				case 0x02:
// 					m_pUser->Modify(&UserData);
// 					break;
// 				case 0x03:
// 					m_pUser->Delete(UserData.UserInfo.UserID);
// 					break;
// 				}
				char szLog[1024];
				sprintf(szLog, "[TEST] ph.Param3[3] > 0");
	 			message_output(szLog);
			}
			else	//CommandDown 삭제용
			{				
				CTerminalSocket *pSocket = m_pTerminalPool->FindWithID(ph.TerminalID);
				if(pSocket != NULL)
				{
					pSocket->DeleteTerminalDownCommand(this, ph);
				}
				else
				{
					char szLog[1024];
					sprintf(szLog, "[TEST] pSocket == NULL");
	 				message_output(szLog);
				}
			}
		}
		break;
	case CMD_NOTIFY_TERMINAL_STATE:
		{
			int a;
			TERMINAL_STATE ts;
			ts.state = ph.Param1;

			if(HIWORD(ph.Param2) == 3) break; // 2016-07-04 이재우:블랙리스트 시도일경우 param2 는 UID 로 넘어와서 단말기 단절로 인식됨. CJ에서 문제가 발생하여 수정함.

			CTerminalSocket *pTerminal = m_pTerminalPool->FindWithID(ph.TerminalID);

			//===================================
			// 단말기 상태값 확인 요청 
			// 180104 otk
			//===================================
//			ChangeTerminalInfo(0, ph.TerminalID);
			//===================================

			if(ts.each.conn == 1)	//연결상태라면
			{
				if(pTerminal == NULL)	//단말기에 없다면...  추가함.
				{
					pTerminal = new CTerminalSocket(this);
					pTerminal->m_ConnectionStatus = STATUS_LOGON;	//로그온 상태로 처리.
					pTerminal->m_TerminalInfo.TerminalID = ph.TerminalID;
					m_pTerminalPool->Add(ph.TerminalID, pTerminal);
				}
			}
			else if(ts.each.conn == 0)	//단절상태라면
			{
				if(pTerminal != NULL)	//단말기가 있다면...  삭제함.
				{
					m_pTerminalPool->RemoveObject(ph.TerminalID);
				}
			}
		}
		break;
    case CMD_NOTIFY_LOGON:
		{
			CTerminalSocket *pTerminal = m_pTerminalPool->FindWithID(ph.TerminalID);
			if(pTerminal == NULL)	//없을 경우 리스트에 추가함.	
			{
				pTerminal = new CTerminalSocket(this);
				pTerminal->m_ConnectionStatus = STATUS_LOGON;	//로그온 상태로 처리.
				pTerminal->m_TerminalInfo.TerminalID = ph.TerminalID;
				m_pTerminalPool->Add(ph.TerminalID, pTerminal);
			}
			int nCount = m_pTerminalPool->TerminalCount();
			char szMsg[1024];
			sprintf(szMsg, "Terminal longon (%d : %d)", ph.TerminalID, nCount);
			message_output(szMsg);
		}
		break;
	case CMD_REQUEST_TERMINALLIST_2:
		{
			char szMsg[1024] = { 0, };

			int idx = BLOCKHEADSIZE;
			int nCount = 0;

			while(idx < BLOCKHEADSIZE + ph.ExtraDataLen)
			{
				TERMINAL_STATUS_2 tst2;
				memcpy(&tst2, &recvData[idx], sizeof(TERMINAL_STATUS_2));	
				idx += sizeof(TERMINAL_STATUS_2);
				//===================================
				// 단말기 상태값 확인 요청 
				// 180104 otk
				//===================================
//				ChangeTerminalInfo(0, tst2.TerminalID);
				//===================================

				CTerminalSocket *pTerminal = m_pTerminalPool->FindWithID(tst2.TerminalID);

				if(tst2.ts.each.conn == 1)	//연결
				{
					if(pTerminal == NULL)	//단말기가 존재한다면
					{
						pTerminal = new CTerminalSocket(this);
						pTerminal->m_ConnectionStatus = STATUS_LOGON;	//로그온 상태로 처리.
						pTerminal->m_TerminalInfo.TerminalID = tst2.TerminalID;	//단말기 ID 부여
						m_pTerminalPool->Add(tst2.TerminalID, pTerminal);
					}
				}
				else if(tst2.ts.each.conn == 0)	//단절
				{
					if(pTerminal != NULL)	//단말기가 존재한다면
					{						
						m_pTerminalPool->DeleteObject(pTerminal);
					}
				}
				nCount++;
				
			}

			sprintf(szMsg, "TerminalInfo Receive (%d)", nCount);
			message_output(szMsg);
		}
		break;
	default:
		break;
	}

	return 0L;
}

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

BOOL CMainFrame::InitializeServer()
{
	if(m_fInitializeServer)	return TRUE;

	message_output("Start Initialize Server!!!");

	if(GetServerConfig() == FALSE)
	{
		message_output("Get SErver Config Failed!");
		return false;
	}

	//BioAPI Init
	DWORD dwRet = UCBioAPI_Init(&m_hUCBioAPI);
	if(UCBioAPIERROR_NONE == dwRet)
	{
		// 실제 햄스터 없이도 사용가능해야 함 by kks
		//		dwRet = UCBioAPI_OpenDevice(m_hUCBioAPI, UCBioAPI_DEVICE_ID_AUTO);
		
		UCBioAPI_SetTemplateFormat(m_hUCBioAPI, theApp.m_sc.TemplateFormat);
		dwRet = UCBioAPI_InitFastSearchEngine(m_hUCBioAPI);
	}
	else
	{
		message_output("UCBioAPI init I failed");
		return false;
	}

// 	dwRet = UCBioAPI_Init(&m_hUCBioAPIForVerify);
// 	if(UCBioAPIERROR_NONE != dwRet)
// 	{
// 		message_output("UCBioAPI init II failed");
// 		dwRet = UCBioAPI_InitFastSearchEngine(m_hUCBioAPIForVerify);
// 	}

// 	// 메모리 DB 구성
 	m_pUser = new CUser(*this);
 	m_pTerminal = new CTerminal();


	AllocTerminal();
	
	/*
	*_USE_MEMDB(사용안함) 정의는 사용자 정보를 메모리 DB로부터 가져와서 처리하는 방식.
	<단점> 
	   -메모리 DB Sync 문제 발생으로 사용자를 단말로 전송 시 Sync 문제 해결을 위해 적정 시간을 Sleep하여야 하기 때문에 대용량 사용자 전송시 누적 지연 발생
      <개선방안> 
	   -단말기 정보 변경 시에는 속도 개선을 위해 메모리 DB로 부터 전송을 시도하며, 사용자 정보 변경 시에는 그 때마다 DB로 부터 읽어 전송함.
	    이 방법은 메모리 DB를 사용 하지 않기 때문에 Sync 문제가 없기 때문에 Sleep 필요 없음.
	*/

//	AllocUserData(); // 단말기 정보 변경 시 필요(속도 개선)
	
	CreateThreads();		

	m_fInitializeServer = true;
	
	message_output("Finish Initialize Server.!!!");
	return true;
}

BOOL CMainFrame::GetServerConfig()
{
	DWORD	dwLen, dwError;
	char	szError[10] = {0,};
	
	//	if(theApp.udbMain.fConnSvr == false)
	//		DBReconnect();
	
	// 초기값 지정 by kks
	theApp.m_sc.DoorEvent = 0;


#ifdef _NVR
	dwError = theApp.udbMain.dbRecordRead("tConfig", 50, "",   
#else
	dwError = theApp.udbMain.dbRecordRead("tConfig", 48, "",   
#endif //_NVR
		"L_UniqueType", COL_LONG, &theApp.m_sc.UniqueType, sizeof LONG, &dwLen,
		"L_AutoDown", COL_LONG, &theApp.m_sc.AutoDown, sizeof LONG, &dwLen,
		"L_AutoDownOnlyConnTerminal", COL_LONG, &theApp.m_sc.AutoDownOnlyConnTerminal, sizeof LONG, &dwLen,
		"C_DownTime", COL_CHAR, theApp.m_sc.szDownTime, sizeof theApp.m_sc.szDownTime, &dwLen,
		"L_AutoUp", COL_LONG, &theApp.m_sc.AutoUpload, sizeof LONG, &dwLen,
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
		dwError = theApp.udbMain.dbRecordRead("tPeopleCountConfig", 8, "",
			"L_DataProcess", COL_LONG, &theApp.m_sc.PeopleCount.DataProcess, sizeof LONG, &dwLen,
			"L_InColor", COL_LONG, &theApp.m_sc.PeopleCount.InOutColors[0], sizeof LONG, &dwLen,
			"L_OutColor", COL_LONG, &theApp.m_sc.PeopleCount.InOutColors[1], sizeof LONG, &dwLen,
			"L_Zone1Color", COL_LONG, &theApp.m_sc.PeopleCount.ZoneColors[0], sizeof LONG, &dwLen,
			"L_Zone2Color", COL_LONG, &theApp.m_sc.PeopleCount.ZoneColors[1], sizeof LONG, &dwLen,
			"L_AutoBatch", COL_LONG, &theApp.m_sc.PeopleCount.AutoBatch, sizeof LONG, &dwLen,
			"L_BatchTime", COL_LONG, &theApp.m_sc.PeopleCount.BatchTime, sizeof LONG, &dwLen,
			"L_ProcessDay", COL_LONG, &theApp.m_sc.PeopleCount.ProcessDay, sizeof LONG, &dwLen);
		
		if(dwError == RSP_NODATA)
		{
			theApp.m_sc.PeopleCount.DataProcess = 0;
			theApp.m_sc.PeopleCount.InOutColors[0] = RGB( 0x00, 0xFF, 0xFF );
			theApp.m_sc.PeopleCount.InOutColors[1] = RGB( 0xFF, 0x00, 0xFF );
			theApp.m_sc.PeopleCount.ZoneColors[0] = RGB( 0x00, 0xFF, 0xFF );
			theApp.m_sc.PeopleCount.ZoneColors[1] = RGB( 0xFF, 0x00, 0xFF );
			
			long longLen = 0;
			dwError = theApp.udbMain.dbRecordWrite("tPeopleCountConfig", 5,
				"L_DataProcess", COL_LONG, &theApp.m_sc.PeopleCount.DataProcess, sizeof(LONG),
				"L_InColor", COL_LONG, &theApp.m_sc.PeopleCount.InOutColors[0], sizeof(LONG),
				"L_OutColor", COL_LONG, &theApp.m_sc.PeopleCount.InOutColors[1], sizeof(LONG),
				"L_Zone1Color", COL_LONG, &theApp.m_sc.PeopleCount.ZoneColors[0], sizeof(LONG),
				"L_Zone2Color", COL_LONG, &theApp.m_sc.PeopleCount.ZoneColors[1], sizeof(LONG));
		}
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
		CString strPath;
		// 필요 텍스트 읽기(메일 내용 생성위해 필요함 ==> 실패시 그냥 진행)
		CUCMultiLang *pMultiLang = new CUCMultiLang();
#ifdef _DEBUG
		strPath.Format("..\\RManager\\Source\\unis.manager\\config\\Language.xls");
#else
		strPath.Format("%s\\config\\Language.xls", theApp.m_szInstallDir);
#endif
		
		//	strPath.Format("%sLanguage.xls", m_szInstallDir);
		
		FILE *pf = fopen (strPath, "rb");
		if(pf == NULL)
		{
			message_write("Failed to initialize the language file");
		}
		else fclose(pf);
		int nLanguage = theApp.m_sc.serverlanguage;
		pMultiLang->FreeItem();	//기존것을 지우고 처리함.
		pMultiLang->Load(strPath, nLanguage);
		theApp.GetString((void*)pMultiLang);
		SAFE_DELETE(pMultiLang);
#endif	//_UNIS4
		
		if(strlen(theApp.m_sc.fingerOrder) != 10 || !memcmp(theApp.m_sc.fingerOrder, " ", 1)) strcpy(theApp.m_sc.fingerOrder, DEF_FINGER_ORDER);

		return TRUE;
	}
	else
	{
		message_output(theApp.udbMain.ErrorString("[R:tConfig] Fail to get Config.!!!"));
	}
	return FALSE;
}

void CMainFrame::CreateThreads()
{
	m_pCmdDownThread = new CCmdDownThread(*this);
	m_pCmdMakeThread = new CCmdMakeThread(*this);
}

void CMainFrame::TerminateThreads()
{
	SAFE_DELETE(m_pCmdDownThread);
	SAFE_DELETE(m_pCmdMakeThread);
}

BOOL CMainFrame::OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct) 
{
	// TODO: Add your message handler code here and/or call default
	
	switch(pCopyDataStruct->dwData)
	{
	case WM_CLOSE:
		DestoryObjects();
		OnClose();
		break;
	}

	return CFrameWnd::OnCopyData(pWnd, pCopyDataStruct);
}

void CMainFrame::DestoryObjects()
{
	bStopProcess = true;

	message_output("Stop processing UNIS CmdProcess !!!");

	WatchDog_Enable(false);

	//Timer 종료
	KillTimer(TIMER_ID_WATCH_DOG);

	// 실행 중인 쓰레드 종료
	TerminateThreads();
	g_pCheckThread->m_br = FALSE;

#ifndef _DEBUG
	CloseHandle(m_hNTServiceEvent);
#endif

	DeleteGCS(GCS_AUTH);
	DeleteGCS(GCS_LOGREQ);
	DeleteGCS(GCS_PICTURE);
	
	DeleteGCS(GCS_TCMDDOWN); // pack #1.

	SAFE_DELETE(m_pUser);
	SAFE_DELETE(m_pTerminal);
	SAFE_DELETE(m_pTerminalPool);
	
	
	//DB 연결 해지
	DBDisconnect_Main();


	g_pMsgOutThread->m_br = FALSE;
	g_pMsgOutThread->WaitForTermination(5000);
	
	while(g_lstMsgOut.GetCount())
	{
		free(g_lstMsgOut.GetTail());
		g_lstMsgOut.RemoveTail();
	}

	DeleteGCS(GCS_MSGOUT);
	SAFE_DELETE(g_pMsgOutThread);
	CloseHandle(g_hEventMsgOut);
}

DWORD CMainFrame::AllocTerminal()
{
	DWORD	dwLen, dwError;
	char	szError[10] = {0,};
	long    d_NvrChannel[4] = {0,};
	long    d_AuthType = 0;
	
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
		dwError = theApp.udbMain.dbFetchRead("tTerminal", 15, "",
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
		"L_AuthType", COL_LONG, &d_AuthType, sizeof LONG, &dwLen
		);
	
#ifdef _NVR
	for(int i = 0; i < MAX_NVR_CHANNEL; i ++)
		TerminalInfo.NvrChannel[i] = d_NvrChannel[i];
#endif //_NVR
	
	if(RSP_OK == dwError)
	{
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return RSP_ERROR;
			}
			unsigned short at = (unsigned short) d_AuthType;
			memcpy(&TerminalInfo.AuthProperty, &at, sizeof(at));
			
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

DWORD CMainFrame::AllocUserData()
{
	DWORD	dwLen, dwError;
	char	szError[10] = {0,};
	
	long l_id;
	long l_name;
	long l_unique;
	long l_type;
	long l_authvalue;
	long l_accessgroup;
	long l_optdatelimit;
	long l_datelimit;
	long l_password;
	long l_identify;
	long l_verifylevel;
	long l_passbackstatus;
	long l_passbacktime;
	long l_isnotice;
	long l_notice;
	long l_blacklist;
	long l_exceptpassback;
	long l_faceidentify;
	long l_irisidentify;
	long l_duressfinger;
	long l_imkeyperiod;
	long l_issuecount;
	long l_uuid;
	long l_partition;
	
	
	
	m_pUser->Clear();
	
	USER_DATA UserData;
	memset(&UserData, 0, sizeof(USER_DATA));
	
	//	if(theApp.udbMain.fConnSvr == false) DBReconnect();
	long IsIdentify =0;
	
	try
	{
		dwError = theApp.udbMain.dbFetchRead("tUser a left outer join iUserMobileKey b", 24, "On (a.L_ID = b.L_UID) order by a.L_ID",	//19->23
			"a.L_Id", COL_LONG, &UserData.UserInfo.UserID, sizeof LONG, &l_id,
			"a.C_Name", COL_VCHAR, UserData.UserInfo.Name, sizeof UserData.UserInfo.Name, &l_name,
			"a.C_Unique", COL_VCHAR, UserData.UserInfo.UniqueID, sizeof UserData.UserInfo.UniqueID, &l_unique,
			"a.L_Type", COL_LONG, &UserData.UserInfo.UserType, sizeof LONG, &l_type,
			"a.L_AuthValue", COL_LONG, &UserData.UserInfo.AuthValue, sizeof LONG, &l_authvalue,
			"a.C_AccessGroup", COL_CHAR, UserData.UserInfo.Authority.AccessGroup, sizeof UserData.UserInfo.Authority.AccessGroup, &l_accessgroup,
			"a.L_OptDateLimit", COL_LONG, &UserData.UserInfo.Authority.OptDateLimint, sizeof LONG, &l_optdatelimit,
			"a.C_DateLimit", COL_CHAR, UserData.UserInfo.Authority.DateLimit, sizeof UserData.UserInfo.Authority.DateLimit, &l_datelimit,
			"a.C_Password", COL_VCHAR, UserData.AuthData.Password, sizeof UserData.AuthData.Password, &l_password,
			"a.L_Identify", COL_LONG, &IsIdentify, sizeof LONG, &l_identify,
			"a.L_VerifyLevel", COL_LONG, &UserData.AuthData.VerifyLevel, sizeof LONG, &l_verifylevel,
			"a.C_PassbackStatus", COL_CHAR, UserData.UserInfo.PassbackStatus, sizeof UserData.UserInfo.PassbackStatus, &l_passbackstatus,
			"a.C_PassbackTime", COL_CHAR, UserData.UserInfo.PassbackTime, sizeof UserData.UserInfo.PassbackTime, &l_passbacktime,
			"a.L_IsNotice", COL_LONG, &UserData.UserInfo.IsMessage, sizeof LONG, &l_isnotice,
			"a.C_Notice", COL_VCHAR, UserData.UserInfo.Message, sizeof UserData.UserInfo.Message, &l_notice,
			"a.L_BlackList", COL_LONG, &UserData.UserInfo.IsBlackList, sizeof LONG, &l_blacklist,
			"a.L_ExceptPassback", COL_LONG, &UserData.UserInfo.exceptPassback, sizeof LONG, &l_exceptpassback,
			"a.L_FaceIdentify", COL_LONG, &UserData.UserInfo.Face1toN, sizeof LONG, &l_faceidentify,
			"a.L_IrisIdentify", COL_LONG, &UserData.UserInfo.Iris1toN, sizeof LONG, &l_irisidentify,
			"a.B_DuressFinger", COL_LVBINARY, UserData.UserInfo.DuressFinger, sizeof(UserData.UserInfo.DuressFinger), &l_duressfinger,
			"a.L_Partition", COL_LONG, &UserData.UserInfo.Partition, sizeof LONG, &l_partition,
			//MobileKey
			"b.C_ImkeyPeriod", COL_VCHAR, UserData.UserInfo.ImkeyInfo.Period, sizeof(UserData.UserInfo.ImkeyInfo.Period), &l_imkeyperiod,
			"b.L_IssueCount", COL_LONG, &UserData.UserInfo.ImkeyInfo.IssueCount, sizeof LONG, &l_issuecount,		
			"b.B_UUID", COL_LVBINARY, UserData.UserInfo.ImkeyInfo.UUID, sizeof(UserData.UserInfo.ImkeyInfo.UUID), &l_uuid);
		
		
		if(RSP_OK == dwError)
		{
			while(theApp.udbMain.dbFetchGet() == RSP_OK)
			{
				if(m_bTerminate)
				{
					//message_output("AllocUserData -  m_bTerminal is true");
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
				m_pUser->Add(&UserData);	
				
				memset(&UserData, 0, sizeof(USER_DATA));
			}
			theApp.udbMain.dbFetchEnd();
			
			
			// 지문 데이터
			
			// 		dwError = AllocFingerprintData();
			// 		
			// 		if(RSP_OK != dwError) return dwError;
			// 		dwError = AllocCardData();
			// 		if(RSP_OK != dwError) return dwError;
		}
		else
		{
			theApp.udbMain.dbFetchEnd();
			dwError = theApp.udbMain.GetErrorCode(szError);
			message_output("Fail to Alloc User Data.!!!!");
		}
		
		// 	// 사원 및 방문객 정보 셋팅
		// 	m_pUser->GetUserExtraInfo();	
		
		//message_output("AllocUserData finished!!!");
		
		return RSP_OK;
	}
	catch(...)
	{
		message_output("AllocUserData Exception Error");
		return RSP_ERROR;
	}
}

DWORD CMainFrame::AllocFingerprintData()
{
// 	DWORD	dwLen, dwError;
// 	char	szError[10] = {0,};
// 	char	d_textfir[SIZE_FINGER+1]={0,}; long l_textfir = 0;
// 	
// 	// 지문 데이터
// 	long nRegFingerCount = 0;
// 	long UserID = 0, IsWideChar = 0;
// 	
// 	if(theApp.udbMain.fStateDB == false) DBReconnect_Main();
// 	
// 	dwError = theApp.udbMain.dbFetchRead("iUserFinger", 3, "",
// 		"L_UID", COL_LONG, &UserID, sizeof LONG, &dwLen,
// 		"L_IsWideChar", COL_LONG, &IsWideChar, sizeof LONG, &dwLen,
// 		"B_TextFIR", COL_LVBINARY, d_textfir, sizeof(d_textfir), &l_textfir);
// 	
// 	if(RSP_OK == dwError)
// 	{
// #ifndef _DYNAMIC_MATCHING
// 		UCBioAPI_ClearFastSearchDB(m_hUCBioAPI);
// #endif
// 		while(theApp.udbMain.dbFetchGet() == RSP_OK)
// 		{
// 			// UserData에 지문 데이터 추가
// 			if(m_bTerminate)
// 			{
// 				theApp.udbMain.dbFetchEnd();
// 				return RSP_ERROR;
// 			}
// 			USER_DATA* pUserData = m_pUser->GetUserWithID(UserID);
// 			if(pUserData)
// 			{
// 				if(l_textfir > 0)
// 				{
// 					if(pUserData->UserInfo.Property.identify && pUserData->UserInfo.Property.finger)
// 					{
// #ifdef _DYNAMIC_MATCHING
// 						BYTE* pTextFIR = (BYTE*)new BYTE[l_textfir];
// 						memset(pTextFIR, 0, l_textfir);
// 						memcpy(pTextFIR, d_textfir, l_textfir);
// 						pUser->AccessData.pUserFinger = pTextFIR;
// #else
// 						UCBioAPI_INPUT_FIR InputFIR;
// 						UCBioAPI_FIR_TEXTENCODE TextFIR;
// 						TextFIR.IsWideChar = IsWideChar;
// 						TextFIR.TextFIR = (UCBioAPI_CHAR_PTR)d_textfir;
// 						InputFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
// 						InputFIR.InputFIR.TextFIR = &TextFIR;
// 						
// 						UCBioAPI_RETURN ret = AddFIRToFastSearchEngine(m_hUCBioAPI, &InputFIR, UserID, NULL);
// 						nRegFingerCount++;
// 						memset(d_textfir, 0, sizeof(d_textfir));
// #endif
// 					}
// 				}
// 			}
// 			else
// 			{
// 				message_output("Fail to Find UserData.!!!", UserID);
// 			}
// 		}		
// 	}
// 	else
// 	{
// 		dwError = theApp.udbMain.GetErrorCode(szError);
// 	}
// 	theApp.udbMain.dbFetchEnd();
// 	UCBioAPI_UINT32 nTemplateCount = 0;
// 	UCBioAPI_GetFpCountFromFastSearchDB(m_hUCBioAPI, &nTemplateCount);
// 	message_output("Finish AllocFingerprintData.(UserCount, TemplateCount)", nRegFingerCount, nTemplateCount);
	return 0;
}

void CMainFrame::RequestLogon()
{
	message_output("Logon Request!!!");

	// 클라이언트 로그온
	PACKET_HEADER	ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	char name[MAX_COMPUTERNAME_LENGTH+1];
	gethostname(name, sizeof name);
	
	hostent *hent = gethostbyname(name);
	
	strcpy(theApp.m_szAppVersion, "CmdProcess v1.3.1.0");
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_CLIENTLOGON;
	ph.Param1 = 0;
	ph.Param3[0] = 0x01;		//CmdProcess 로그인
	ph.Param3[2] = MAJOR_PROTOCOL_VER;
	ph.Param3[3] = MINOR_PROTOCOL_VER;
	memcpy(&ph.Param2, *hent->h_addr_list, 4);
	ph.ExtraDataLen = strlen(theApp.m_szAppVersion);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)theApp.m_szAppVersion, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, theApp.m_szAppVersion);
}

void CMainFrame::RequestTerminalInfo()
{
	message_output("TerminalInfo Request!!!");

	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_TERMINALLIST_2;
	ph.ClientID = theApp.m_cid;
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(ph);
}


LRESULT CMainFrame::OnThreadMessage(WPARAM wParam, LPARAM lParam)
{
	switch(lParam)
	{
	case TM_TERMINATE_PROCESS:
		DestoryObjects();	//NT Service 종료
		break;
	default:
		break;
	}

	return 0;
}


USER_DATA * CMainFrame::GetUserInfoFromDB(long uid)
{
	DWORD	dwLen, dwError;
	char	szError[10] = {0,};

	m_pUser->Clear();

	USER_DATA UserData;
	memset(&UserData, 0, sizeof(USER_DATA));	
		
	long IsIdentify =0;
	
	CString strQ;
	strQ.Format("On (a.L_ID = b.L_UID) where a.L_ID = %d order by a.L_ID", uid);

	dwError = theApp.udbMain.dbFetchRead("tUser a left outer join iUserMobileKey b", 24,  strQ,	//19->22
		"a.L_Id", COL_LONG, &UserData.UserInfo.UserID, sizeof LONG, &dwLen,
		"a.C_Name", COL_VCHAR, UserData.UserInfo.Name, sizeof UserData.UserInfo.Name, &dwLen,
		"a.C_Unique", COL_VCHAR, UserData.UserInfo.UniqueID, sizeof UserData.UserInfo.UniqueID, &dwLen,
		"a.L_Type", COL_LONG, &UserData.UserInfo.UserType, sizeof LONG, &dwLen,
		"a.L_AuthValue", COL_LONG, &UserData.UserInfo.AuthValue, sizeof LONG, &dwLen,
		"a.C_AccessGroup", COL_CHAR, UserData.UserInfo.Authority.AccessGroup, sizeof UserData.UserInfo.Authority.AccessGroup, &dwLen,
		"a.L_OptDateLimit", COL_LONG, &UserData.UserInfo.Authority.OptDateLimint, sizeof LONG, &dwLen,
		"a.C_DateLimit", COL_CHAR, UserData.UserInfo.Authority.DateLimit, sizeof UserData.UserInfo.Authority.DateLimit, &dwLen,
		"a.C_Password", COL_VCHAR, UserData.AuthData.Password, sizeof UserData.AuthData.Password, &dwLen,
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
			if(m_bTerminate)
			{
				theApp.udbMain.dbFetchEnd();
				return NULL;
			}
			
			BYTE byData[2];				memset(&byData, 0x00, sizeof(byData));
			USER_PROPERTY up;			memset(&up, 0x00, sizeof(up));
			USER_PROPERTY_EX up_ex;		memset(&up_ex, 0x00, sizeof(up_ex));
			memcpy(&byData, &UserData.UserInfo.AuthValue, sizeof(byData));
			memcpy(&up, &byData[0], sizeof(USER_PROPERTY));
			memcpy(&up_ex, &byData[1], sizeof(USER_PROPERTY_EX));
			memcpy(&UserData.UserInfo.Property, &up, sizeof(USER_PROPERTY));
			memcpy(&UserData.UserInfo.PropertyEx, &up_ex, sizeof(USER_PROPERTY_EX));

			m_pUser->Add(&UserData);
		}
		theApp.udbMain.dbFetchEnd();
	}
	else
	{
		theApp.udbMain.dbFetchEnd();
		dwError = theApp.udbMain.GetErrorCode(szError);
		message_output("Fail to Alloc User Data.!!!!");
	}

	return &UserData;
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
				m_pTerminal->Modify(&TerminalInfo);			
				break;			
		}
	}
	else
	{
		bResult = false;
	}
	
	return bResult;
}

void CMainFrame::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	if (nIDEvent == TIMER_ID_CHECKTHREAD)
	{
		if (g_pCheckThread == NULL)
		{
			g_pCheckThread = new CCheckThread(*this);
			message_output("CCheckThread start.");
		}
	}
	else if (nIDEvent == TIMER_ID_TERMINALLIST)
	{
		KillTimer(TIMER_ID_TERMINALLIST);
		RequestTerminalInfo();
		SetTimer(TIMER_ID_TERMINALLIST, TIME_TERMINALLIST_SEC * 1000, NULL);
	}
	else if (nIDEvent == TIMER_ID_SEND)
	{
		KillTimer(TIMER_ID_SEND);
		theApp.m_bSend = TRUE;
	}
	else if(nIDEvent == TIMER_ID_WATCH_DOG)
	{
		KillTimer(nIDEvent);
		if(bCheckThread)
		{
			WatchDog_Check();
			bCheckThread = false;
		}

#ifdef _LISTEN_SOCKET
		if(theApp.m_pListenSocket->fListenSocket == false)	
		{
			if(theApp.m_pListenSocket->Listen())
			{
				theApp.m_pListenSocket->fListenSocket = true;
				message_output("Listen Socket is restarted.!!!");
			}
			else
			{
				theApp.m_pListenSocket->fListenSocket = false;
				message_output("Fail to restart Listen().!!!");
			}
		}
#endif
		SetTimer(TIMER_ID_WATCH_DOG, TIME_WATCH_DOG_SEC*1000, NULL);
	}

	CFrameWnd::OnTimer(nIDEvent);
}

bool CMainFrame::ChangeUserInfo(DWORD dwJob, long UserID, CHANGED_USERDATA_PROPERTY_1 *up1, CHANGED_USERDATA_PROPERTY_2 *up2, DWORD *dwImkeyStatus)
{
	bool bResult = true;
	UCBioAPI_RETURN ret = 0;
	
	USER_DATA UserData; memset(&UserData, 0, sizeof(USER_DATA));
	DWORD	dwLen = 0;	
	
	if(dwJob == JOB_PROC_DELETE)
	{		
		m_pUser->Delete(UserID);			
		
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
	char d_imkeyperiod[12*2 + 1] = {0,};						long l_imkeyperiod;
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
		"L_Partition", COL_LONG, &UserData.UserInfo.Partition, sizeof LONG, &dwLen,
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
#ifdef _DEBUG
//			message_output("[ChangeUserInfo] Read User OK", UserID);
#endif

			if(theApp.m_sc.encryptedUserinfo)
			{
				//DecrytoString(UserData.UserInfo.Name, szUserName);
				//DecrytoString(UserData.UserInfo.UniqueID, szUserUnique);
				sprintf(UserData.UserInfo.Name, szUserName);
				sprintf(UserData.UserInfo.UniqueID, szUserUnique);
				DecrytoString(UserData.AuthData.Password, szTerminalPwd);				
			}
			else
			{
				sprintf(UserData.UserInfo.Name, szUserName);
				sprintf(UserData.UserInfo.UniqueID, szUserUnique);
				sprintf(UserData.AuthData.Password, szTerminalPwd);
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
				
			}

			
			char	d_textfir[SIZE_FINGER+1]={0,}; long l_textfir = 0;
			long	IsWideChar = 0;
			UCBioAPI_INPUT_FIR InputFIR; memset(&InputFIR, 0, sizeof(UCBioAPI_INPUT_FIR));
			UCBioAPI_FIR_TEXTENCODE TextFIR; memset(&TextFIR, 0, sizeof(UCBioAPI_FIR_TEXTENCODE));
			
			switch(dwJob)
			{
				case JOB_PROC_INSERT:
				{
					//CString strMsg;
					//strMsg.Format("[ChangeUserInfo] UserData ID:%d, Name:%s", UserData.UserInfo.UserID, UserData.UserInfo.Name);
					//message_output(strMsg);
					USER_DATA* pUser = m_pUser->Add(&UserData);
					//strMsg.Format("[ChangeUserInfo] pUser ID:%d, Name:%s", pUser->UserInfo.UserID, pUser->UserInfo.Name);
					//message_output(strMsg);

					if(l_textfir > 0 && UserData.UserInfo.Property.finger && UserData.UserInfo.Property.identify)
					{
#ifndef _DYNAMIC_MATCHING
						//ret = AddFIRToFastSearchEngine(m_hUCBioAPI, &InputFIR, UserID, NULL); 
#endif
					}

					break;
				}
				case JOB_PROC_MODIFY:
				case JOB_PROC_BLACKLIST:
				case JOB_PROC_RELEASE:
				{
					if(theApp.m_bDebugMessage)
						message_output("[sync test] Read User", UserID);
					/*
					if(memcmp(UserData.UserInfo.Authority.AccessGroup, "W001", 4) != 0)
					{
						int a = 0;
					}
					*/
					m_pUser->Modify(&UserData);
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

void CMainFrame::OnClose() 
{
	// TODO: Add your message handler code here and/or call default	
	
	message_write("CMainFrame::OnClose()");
	CFrameWnd::OnClose();
}

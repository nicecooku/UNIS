// MainFrm.cpp : implementation of the CMainFrame class
//

#include "stdafx.h"
#include "ServiceManager.h"

#include "NTServiceThread.h"
#include "MainFrame.h"
#include "Util.h"
#include "CheckThread.h"

#include "../Common/UCSocketClient/UCSocketClientType.h"
#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

char myComputerName[MAX_COMPUTERNAME_LENGTH + 1];
CCheckThread		*g_pCheckThread;

extern CPtrList	listSocket;


UINT UDBCheckProc(LPVOID lpParam)
{
	CMainFrame *pMain = (CMainFrame *)lpParam;
	if(pMain)
	{
		while(1)
		{
			if(pMain->bCheckThread && theApp.m_bDBChange == false)
			{
				pMain->UDBCheckStatus();
			}
			Sleep(TIME_WATCH_DOG_SEC*1000);
		}
	}

	return 0;
}

UINT UNISCheckProc(LPVOID lpParam)
{
	CMainFrame *pMain = (CMainFrame *)lpParam;
	if(pMain)
	{
		while(1)
		{
			if(pMain->bCheckThread && theApp.m_bDBChange == false)
			{
				pMain->UNISCheckStatus();
			}
			Sleep(TIME_WATCH_DOG_SEC*1000);
		}
	}
	
	return 0;
}

UINT CMDCheckProc(LPVOID lpParam)
{
	CMainFrame *pMain = (CMainFrame *)lpParam;
	if(pMain)
	{
		while(1)
		{
			if(pMain->bCheckThread && theApp.m_bDBChange == false)
			{
				pMain->CMDCheckStatus();
			}
			Sleep(TIME_WATCH_DOG_SEC*1000);
		}
	}
	
	return 0;
}

UINT WORKCheckProc(LPVOID lpParam)
{
	CMainFrame *pMain = (CMainFrame *)lpParam;
	if(pMain)
	{
		while(1)
		{
			if(pMain->bCheckThread && theApp.m_bDBChange == false)
			{
				pMain->WORKCheckStatus();
			}
			Sleep(TIME_WATCH_DOG_SEC*1000);
		}
	}
	
	return 0;
}










/////////////////////////////////////////////////////////////////////////////
// CMainFrame

IMPLEMENT_DYNCREATE(CMainFrame, CFrameWnd)

BEGIN_MESSAGE_MAP(CMainFrame, CFrameWnd)
	//{{AFX_MSG_MAP(CMainFrame)
	ON_WM_CREATE()
	ON_WM_TIMER()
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

	m_bTerminate = FALSE;
	g_pCheckThread = NULL;
	strLastRegistUNIS = "";
	strLastRegistUDB = "";
	strLastRegistWORK = "";
	strLastRegistCMD = "";

	InitializeGCS(GCS_SERVICE_STATUS, "");
}

CMainFrame::~CMainFrame()
{
	SAFE_DELETE(m_pNTServiceThread);

	if(g_pCheckThread)
	{
		g_pCheckThread->m_br = FALSE;
		SAFE_DELETE(g_pCheckThread);
	}
}

int CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct)
{
	if (CFrameWnd::OnCreate(lpCreateStruct) == -1)
		return -1;


#if 1

	m_Arg.argc = 2;
	m_Arg.argv[1] = ((CServiceManagerApp *)AfxGetApp())->m_lpCmdLine;
	m_Arg.hWnd = m_hWnd;


#ifndef _DEBUG
	m_pNTServiceThread = new CNTServiceThread(*this);
#endif

	InitW32();


	UDB_ServiceName.Format("UDBServerService");
	UDB_ProcessClass.Format("UDBServerClasss");
	UDB_ExeFilePath.Format("%sUDBServer.exe", theApp.m_szInstallDir);	
	
	UNIS_ServiceName.Format("UNIS_Server");
	UNIS_ProcessClass.Format("UNIS_ServerClass");
	UNIS_ExeFilePath.Format("%sUNIS_Server.exe", theApp.m_szInstallDir);
	
	CMD_ServiceName.Format("UNIS_CmdProcess");
	CMD_ProcessClass.Format("UNIS_CmdProcessClass");
	CMD_ExeFilePath.Format("%sUNIS_CmdProcess.exe", theApp.m_szInstallDir);

	WORK_ServiceName.Format("UWorkServer");
	WORK_ProcessClass.Format("UWorkServerClass");
	WORK_ExeFilePath.Format("%sUWorkServer.exe", theApp.m_szInstallDir);
	
	DWORD dwSize = sizeof myComputerName;
	GetComputerName(myComputerName, &dwSize);
		


	bSetServiceLogonUNIS = FALSE;
	bSetServiceLogonUDB = FALSE;
	bSetServiceLogonCMD = FALSE;
	bSetServiceLogonWORK = FALSE;


	jobTypeUNIS = JOB_READY;
	jobTypeUDB = JOB_READY;
	jobTypeCMD = JOB_READY;
	jobTypeWORK = JOB_READY;
	
	bCheckThread = false; // DB Check Tread 감지함

// 	// UNIS 상태 얻기
// 	cntTimerUNIS = 0;
// 	SetTimer(TIMER_UNIS_STATUS, TIME_WATCH_DOG_SEC*900, NULL); // 초단위로 UNIS 상태 얻기
// 	
// 	// UDB 상태 얻기
// 	cntTimerUDB = 0;
// 	SetTimer(TIMER_UDB_STATUS, TIME_WATCH_DOG_SEC*900, NULL); // 초단위로 UDB 상태 얻기
// 
// 	// CMD 상태 얻기
// 	cntTimerCMD = 0;
// 	SetTimer(TIMER_CMD_STATUS, TIME_WATCH_DOG_SEC*1000, NULL);	// 초 단위로 CMD 상태 얻기
// 
// 	// WORK 상태 얻기
// 	cntTimerWORK = 0;
// 	SetTimer(TIMER_WORK_STATUS, TIME_WATCH_DOG_SEC*1000, NULL);	// 초 단위로 WORK 상태 얻기	

	// Check 상태 얻기
	
	WatchDog_Enable(true); // 처음부터 시작

	cntTimerCHECK= 0;
	SetTimer(TIMER_CHECK_PROC, TIME_WATCH_DOG_SEC*1000*2, NULL);	// 초 단위로 WORK 상태 얻기	

	g_pCheckThread = new CCheckThread(*this);


	//각 서비스 스레드로 감시함.
	AfxBeginThread((AFX_THREADPROC)UDBCheckProc, this, THREAD_PRIORITY_LOWEST);
	AfxBeginThread((AFX_THREADPROC)UNISCheckProc, this, THREAD_PRIORITY_LOWEST);
	AfxBeginThread((AFX_THREADPROC)CMDCheckProc, this, THREAD_PRIORITY_LOWEST);
	AfxBeginThread((AFX_THREADPROC)WORKCheckProc, this, THREAD_PRIORITY_LOWEST);

		
#else
	if (!m_wndToolBar.CreateEx(this, TBSTYLE_FLAT, WS_CHILD | WS_VISIBLE | CBRS_TOP
		| CBRS_GRIPPER | CBRS_TOOLTIPS | CBRS_FLYBY | CBRS_SIZE_DYNAMIC) ||
		!m_wndToolBar.LoadToolBar(IDR_MAINFRAME))
	{
		TRACE0("Failed to create toolbar\n");
		return -1;      // fail to create
	}

	if (!m_wndStatusBar.Create(this) ||
		!m_wndStatusBar.SetIndicators(indicators,
		  sizeof(indicators)/sizeof(UINT)))
	{
		TRACE0("Failed to create status bar\n");
		return -1;      // fail to create
	}

	// TODO: Delete these three lines if you don't want the toolbar to
	//  be dockable
	m_wndToolBar.EnableDocking(CBRS_ALIGN_ANY);
	EnableDocking(CBRS_ALIGN_ANY);
	DockControlBar(&m_wndToolBar);
#endif

	return 0;
}

BOOL CMainFrame::DestroyWindow() 
{
	// TODO: Add your specialized code here and/or call the base class
	WatchDog_Enable(false);
	
	DeleteGCS(GCS_SERVICE_STATUS);

	return CFrameWnd::DestroyWindow();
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


void CMainFrame::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	
	if(bCheckThread)
	{	
		if(theApp.m_bDBChange == false)
		{
		
			if(nIDEvent == TIMER_WORK_STATUS)	//UDB Service 상태
			{
				KillTimer(nIDEvent);
				
				// Check WatchDog
				WatchDog_Check();
				
				// Check Listen Socket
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
				
				SetTimer(TIMER_CHECK_PROC, TIME_WATCH_DOG_SEC*1000*2, NULL);
			}
		}
	}
	
	CFrameWnd::OnTimer(nIDEvent);
}

void CMainFrame::StopUNIS()
{
	message_output("Try UNIS Service Stop.!!!");

	cntTimerUNIS = 0;
	jobTypeUNIS = JOB_STOP;

	char szTemp[100] = {0,};
	strcpy(szTemp, "N");
	WritePrivateProfileString(WATCHDOG_INI, "UNIS_Server_SetStop", szTemp, theApp.m_szINIPath);
	theApp.m_bSetStopUNIS = false;
}

void CMainFrame::StopUDB()
{
	message_output("Try UDB Service Stop.!!!");
	
	cntTimerUDB = 0;
	jobTypeUDB = JOB_STOP;

	char szTemp[100] = {0,};
	strcpy(szTemp, "N");
	WritePrivateProfileString(WATCHDOG_INI, "UDBServerService_SetStop", szTemp, theApp.m_szINIPath);
	theApp.m_bSetStopUDB = false;
}

void CMainFrame::StartUNIS()
{
	message_output("Try UNIS Service Start.!!!");

	jobTypeUNIS = JOB_START;
	cntTimerUNIS = 0;
}

void CMainFrame::StartUDB()
{
	message_output("Try UDB Service Start.!!!");
	jobTypeUDB = JOB_START;
	cntTimerUDB = 0;
}

void CMainFrame::StopCMD()
{
	message_output("Try CMD Service Stop.!!!");
	
	cntTimerCMD = 0;
	jobTypeCMD = JOB_STOP;

	char szTemp[100] = {0,};
	strcpy(szTemp, "N");
	WritePrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_SetStop", szTemp, theApp.m_szINIPath);
	theApp.m_bSetStopCMD = false;
}

void CMainFrame::StartCMD()
{
	message_output("Try CMD Service Start.!!!");
	
	jobTypeCMD = JOB_START;
	cntTimerCMD = 0;
}

void CMainFrame::StartUWORK()
{
	message_output("Try UWork Service Start.!!!");
	
	jobTypeWORK = JOB_START;
	cntTimerWORK = 0;
}

void CMainFrame::StopUWORK()
{
	message_output("Try UWork Service Stop.!!!");
	
	cntTimerWORK = 0;
	jobTypeWORK = JOB_STOP;

	char szTemp[100] = {0,};
	strcpy(szTemp, "N");
	WritePrivateProfileString(WATCHDOG_INI, "UWorkServer_SetStop", szTemp, theApp.m_szINIPath);
	theApp.m_bSetStopWORK = false;
}

void CMainFrame::GetCheckWatchDog()
{
	char szTemp[10] = {0,};
	
	//DebugMessage
	GetPrivateProfileString(WATCHDOG_INI, "DEBUG_MESSAGE", "N", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bDebugMessage = true;
	else theApp.m_bDebugMessage = false;
	GetPrivateProfileString(WATCHDOG_INI, "DEBUG_SOCKET", "N", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.bDebugSocket = true;
	else theApp.bDebugSocket = false;


	//UDB
	GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_AutoStart", "Y", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bAutoStartUDB = true;
	else theApp.m_bAutoStartUDB = false;
	GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_SetStop", "N", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bSetStopUDB = true;
	else theApp.m_bSetStopUDB = false;
	
	//UNIS
	GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_AutoStart", "Y", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bAutoStartUNIS = true;
	else theApp.m_bAutoStartUNIS = false;
	GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_SetStop", "N", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bSetStopUNIS = true;
	else theApp.m_bSetStopUNIS = false;

	//CMD
	GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_AutoStart", "Y", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bAutoStartCMD = true;
	else theApp.m_bAutoStartCMD = false;
	GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_SetStop", "N", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bSetStopCMD = true;
	else theApp.m_bSetStopCMD = false;	

	//WORK
	GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_AutoStart", "Y", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bAutoStartWORK = true;
	else theApp.m_bAutoStartWORK = false;	
	GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_SetStop", "N", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bSetStopWORK = true;
	else theApp.m_bSetStopWORK = false;

	
	//DBChangeInfo
	GetPrivateProfileString(WATCHDOG_INI, DBCHANGE_RESTART, "N", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bDBChange = true;
	else theApp.m_bDBChange = false;	

}

void CMainFrame::SetStatusINI(int nType, int nStatus)
{	
	char strStatus[10] = {0,};
	char ServerType[100] = {0,};
	
	char szTemp[2];

	BYTE SendData[SOCKET_BUFFSIZE] = {0,};
	


	SERVICE_CONTROL_INFO scinfo;
	memset(&scinfo, 0x00, sizeof(SERVICE_CONTROL_INFO));
	//UNIS
	sprintf(szTemp, "%d", theApp.statusServiceUNIS);
	scinfo.UServer_Status = szTemp[0];
	GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	scinfo.UServer_AutoStart = szTemp[0]; //szTemp[0] > 0 ? szTemp[0] : 'Y';
	GetPrivateProfileString(WATCHDOG_INI, "UNIS_Server_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	scinfo.UServer_SetStop = szTemp[0];
	
	sprintf(szTemp, "%d", theApp.statusServiceUDB);
	scinfo.UDBServer_Status = szTemp[0];
	GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	scinfo.UDBServer_AutoStart = szTemp[0];
	GetPrivateProfileString(WATCHDOG_INI, "UDBServerService_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	scinfo.UDBServer_SetStop = szTemp[0];
	
	sprintf(szTemp, "%d", theApp.statusServiceCMD);
	scinfo.CMDServer_Status = szTemp[0];
	GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	scinfo.CMDServer_AutoStart = szTemp[0];
	GetPrivateProfileString(WATCHDOG_INI, "UNIS_CmdProcess_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	scinfo.CMDServer_SetStop = szTemp[0];
	
	sprintf(szTemp, "%d", theApp.statusServiceWORK);
	scinfo.UWORKServer_Status= szTemp[0];	
	GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_AutoStart", "Y", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	scinfo.UWORKServer_AutoStart= szTemp[0];
	GetPrivateProfileString(WATCHDOG_INI, "UWorkServer_SetStop", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	scinfo.UWORKServer_SetStop= szTemp[0];

	PACKET_HEADER ph;		memset(&ph, 0x00, sizeof(PACKET_HEADER));
	ph.Start = START_MARK;
	ph.Command = CMD_SERVICE_CONTROL;
	ph.Param3[1] = 0x00;		// 설정값 무시
	
	ph.ExtraDataLen = sizeof(SERVICE_CONTROL_INFO);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&scinfo, ph.ExtraDataLen);
	
	memcpy(&SendData, &ph, LEN_HEADER);
	memcpy(&SendData[LEN_HEADER], &scinfo, sizeof(SERVICE_CONTROL_INFO));
	


	POSITION pos = listSocket.GetHeadPosition();
	while(pos)
	{
		CClientSocket *pClientSocket = (CClientSocket *)listSocket.GetAt(pos);
		if(pClientSocket)
		{
			pClientSocket->Send(SendData, LEN_HEADER + sizeof(SERVICE_CONTROL_INFO));	
		}
		listSocket.GetNext(pos);	
	}
	
	
/*
	if(nStatus == 3)
	{
		strcpy(strStatus, "3");
	}
	else
	{
		strcpy(strStatus, "4");
	}

	switch(nType)
	{
	case IDX_UDB:
		strcpy(ServerType, "UDBServerService_Status");
		break;
	case IDX_UNIS:
		strcpy(ServerType, "UNIS_Server_Status");
		break;
	case IDX_CMD:
		strcpy(ServerType, "UNIS_CmdProcess_Status");
		break;
	case IDX_WORK:
		strcpy(ServerType, "UWorkServer_Status");
		break;
	}
	
	WritePrivateProfileString(WATCHDOG_INI, ServerType, strStatus, theApp.m_szINIPath);
*/
}

void CMainFrame::ProcessDBInfoChanged()
{
	//각 서비스의 상태를 체크
	//UDB
	theApp.statusServiceUDB = GetServiceStatus(UDB_ServiceName);
	if(theApp.statusServiceUDB == 3 && theApp.m_bAllServiceRestart == FALSE)	//실행중이라면
	{
		ServiceStop(UDB_ServiceName);
		jobTypeUDB = JOB_STOP;
	}
	
	//UNIS
	theApp.statusServiceUNIS = GetServiceStatus(UNIS_ServiceName);
	if(theApp.statusServiceUNIS == 3 && theApp.m_bAllServiceRestart == FALSE)
	{
		ServiceStop(UNIS_ServiceName);
		jobTypeUNIS = JOB_STOP;
	}	

	//CMD
	theApp.statusServiceCMD = GetServiceStatus(CMD_ServiceName);
	if(theApp.statusServiceCMD == 3 && theApp.m_bAllServiceRestart == FALSE)
	{
		ServiceStop(CMD_ServiceName);
		jobTypeCMD = JOB_STOP;
	}

	//WORK
	theApp.statusServiceWORK = GetServiceStatus(WORK_ServiceName);
	if(theApp.statusServiceWORK == 3 && theApp.m_bAllServiceRestart == FALSE)
	{
		ServiceStop(WORK_ServiceName);
		jobTypeWORK = JOB_STOP;
	}

	//전체가 다 중지상태인지 체크
	if(theApp.statusServiceUDB == 4 && theApp.statusServiceUNIS == 4 && theApp.statusServiceCMD == 4 && theApp.statusServiceWORK == 4)
	{
		//차례대로 실행시킬 준비를 한다...(기존 상태는 중지됨으로 초기화)
		theApp.m_bAllServiceRestart = TRUE;
		jobTypeUDB = JOB_STOP;
		jobTypeUNIS = JOB_STOP;
		jobTypeCMD = JOB_STOP;
		jobTypeWORK = JOB_STOP;
		theApp.statusServiceUDB = 4;
		theApp.statusServiceUNIS = 4;
		theApp.statusServiceCMD = 4;
		theApp.statusServiceWORK = 4;
	}

	if(theApp.m_bAllServiceRestart == TRUE)
	{
		//UDB 부터 실행시킨다.
		if(theApp.statusServiceUDB == 4)
		{
			if(ServiceStart(UDB_ServiceName))
			{
				jobTypeUDB = JOB_READY;	
			}
			else
			{
				message_output("Fail to start UDB Service!");
			}
		}
		else if(theApp.statusServiceUDB == 3)	//UDB가 정상 실행되었다면 ..  나머지 서비스들도 실행시킴.
		{
			if(jobTypeUNIS == JOB_STOP)
			{
				if(ServiceStart(UNIS_ServiceName))
				{
					jobTypeUNIS = JOB_READY;
				}
				else
				{
					message_output("Fail to start UNIS Service!");
				}
			}

			if(jobTypeCMD == JOB_STOP)
			{
				if(ServiceStart(CMD_ServiceName))
				{
					jobTypeCMD = JOB_READY;	
				}
				else
				{
					message_output("Fail to start CMD Service!");
				}
			}

			if(jobTypeWORK == JOB_STOP)
			{
				if(ServiceStart(WORK_ServiceName))
				{
					jobTypeWORK = JOB_READY;
				}	
				else
				{
					message_output("Fail to start WORK Service!");
				}
			}
		}
		
		if(theApp.m_bAllServiceRestart == TRUE && theApp.statusServiceUDB == 3 && theApp.statusServiceUNIS == 3 && theApp.statusServiceCMD == 3 && theApp.statusServiceWORK == 3)
		{
			char szTemp[10] = {0,};
			strcpy(szTemp, "N");
			WritePrivateProfileString(WATCHDOG_INI, DBCHANGE_RESTART, szTemp, theApp.m_szINIPath);

			theApp.m_bAllServiceRestart = FALSE;
			theApp.m_bDBChange = FALSE;
			cntTimerUDB = 0;
			cntTimerUNIS = 0;
			cntTimerCMD = 0;
			cntTimerWORK = 0;
		}
	}	

}

void CMainFrame::UDBCheckStatus()
{
	try
	{
		CString strMsg;
		cntTimerUDB++;			
		BYTE tempStatus = GetServiceStatus(UDB_ServiceName);
//		m_statusUDB = GetStatusString(tempStatus, cntTimerUDB);
		
		if(tempStatus != theApp.statusServiceUDB)
		{
			theApp.statusServiceUDB = tempStatus;	
			SetStatusINI(IDX_UDB, theApp.statusServiceUDB);
		}
		
		
		
		// 				if(theApp.statusServiceUDB == 0)	//Error
		// 				{
		// 					message_output("Fail to get service status.!!!");
		// 					return ;
		// 				}
		// 				else if(theApp.statusServiceUDB == 1) // Uninstall
		// 				{
		// 					message_output("UDB is not installed.!!!");
		// 					return;
		// 				}
		
		//Job Process 진행
		if(jobTypeUDB == JOB_READY)
		{
			//UDB Holding Check
			
			bool bWatchDog = GetWatchDogValueUDB(m_strTempTime);
			
			if(theApp.m_bDebugMessage)
			{
				strMsg.Format("UDB: bWatchDog:[%d], Time:[%s]", bWatchDog, m_strTempTime);
				message_output(strMsg);
			}
			
			if(bWatchDog)
			{				
				//str = GetWatchDogValueUDB(bSetServiceLogonUDB);
				if(strcmp(strLastRegistUDB , m_strTempTime) != 0)
				{
					if(cntTimerUDB > TIMEOUT_UDB_MESSAGE)	//UDB는 30초 이상이면 일단 로그기록해 둠
					{
						m_statusUDB.Format("UDB : Waiting Process.(%d)", cntTimerUDB);
						message_output(m_statusUDB);
					}
					strLastRegistUDB = m_strTempTime;
					cntTimerUDB = 0;
				}
				else
				{
					strMsg.Format("LastRegistUDB:[%s], Now:[%s]", strLastRegistUDB, m_strTempTime);
					message_output(strMsg);
				}
				
				if(cntTimerUDB > TIMEOUT_UDB_HOLDING)
				{
					m_statusUDB.Format("UDB : Holding Process.(%d)", cntTimerUDB);
					message_output(m_statusUDB);
					StopUDB();
				}
			}
			else
			{
				cntTimerUDB = 0;
			}
			
			if(theApp.m_bAutoStartUDB && jobTypeUDB == JOB_READY && theApp.statusServiceUDB == SERVICE_STOPPED)	//자동실행함.
			{
				StartUDB();
			}
		}
		else if(jobTypeUDB == JOB_START)
		{
			if(cntTimerUDB > TIMEOUT_START_ERROR)	//5분간 타임아웃 대기
			{
				m_statusUDB = "UDB : Start Process Time Out";
				message_output(m_statusUDB);
				jobTypeUDB = JOB_READY;
			}
			if(theApp.statusServiceUDB == SERVICE_STOPPED)	//Service Stopped ==> Start
			{
				if(!FindBackgroundProcess(UDB_ServiceName))	//백그라운드 Process 멈추고 나서 실행
				{
					if(!ServiceStart(UDB_ServiceName))
					{
						//서비스 중단상태
						m_statusUDB.Format("Fail to start service.!!!");
						message_output(m_statusUDB);
						jobTypeUDB = JOB_READY;
					}
				}
			}
			else if(theApp.statusServiceUDB == SERVICE_RUNNING)	//Running ==> 작업완료
			{
				cntTimerUDB = 0;
				jobTypeUDB = JOB_READY;
			}
		}
		else if(jobTypeUDB == JOB_STOP)
		{
			if(cntTimerUDB > TIMEOUT_STOP_ERROR)	//5분간 타임아웃 대기
			{
				m_statusUDB.Format("UDB : Stop Process Time Out");
				message_output(m_statusUDB);
				jobTypeUDB = JOB_READY;
			}
			// 					if(theApp.statusServiceUDB == 2)	//Background Process
			// 					{
			// 						RemoveProcess(m_hWnd, UDB_ProcessClass);
			// 					}
			if(theApp.statusServiceUDB == SERVICE_RUNNING)	//Running
			{
				ServiceStop(UDB_ServiceName);
			}
			if(theApp.statusServiceUDB == SERVICE_STOPPED)	//Service Stopped
			{
				cntTimerUDB = 0;
				jobTypeUDB = JOB_READY;
			}
		}
		
		if(theApp.m_bSetStopUDB)
		{
			StopUDB();
		}
	}
	catch (CException* e)
	{
	}
		
}

void CMainFrame::UNISCheckStatus()
{
	try
	{
		CString strMsg;
		memset(&m_strTempTime, 0x00, sizeof(m_strTempTime));
		
		KillTimer(TIMER_UNIS_STATUS);
		cntTimerUNIS++;
		BYTE tempStatus = GetServiceStatus(UNIS_ServiceName);			
//		m_statusUNIS = GetStatusString(tempStatus, cntTimerUNIS);
		
		if(tempStatus != theApp.statusServiceUNIS)
		{
			theApp.statusServiceUNIS = tempStatus;
			SetStatusINI(IDX_UNIS, theApp.statusServiceUNIS);
		}				
		
		
		
		//JobProcess 진행
		if(jobTypeUNIS == JOB_READY)
		{
			bool bWatchDog = GetWatchDogValueUNIS(m_strTempTime);
			
			if(theApp.m_bDebugMessage)
			{					
				strMsg.Format("UNIS: bWatchDog:[%d], Time:[%s]", bWatchDog, m_strTempTime);
				message_output(strMsg);
			}
			
			if(bWatchDog)
			{				
				//				str = GetWatchDogValueUNIS(str);
				if(strcmp(strLastRegistUNIS , m_strTempTime) != 0)
				{
					if(cntTimerUNIS > TIMEOUT_UNIS_MESSAGE)	//UNIS 는 1분 이상이면 일단 로그 기록해둠.
					{
						m_statusUNIS.Format("UNIS : Waiting Process.(%d)", cntTimerUNIS);
						message_output(m_statusUNIS);
					}
					strLastRegistUNIS = m_strTempTime;
					cntTimerUNIS = 0;
				}
				else
				{
					strMsg.Format("LastRegistUNIS:[%s], Now:[%s]", strLastRegistUNIS, m_strTempTime);
					message_output(strMsg);
				}
				
				if(cntTimerUNIS > TIMEOUT_UNIS_HOLDING)	//지정시간 Holding ==> Service Stop
				{
					m_statusUNIS.Format("UNIS : Holding Process.(%d)", cntTimerUNIS);
					message_output(m_statusUNIS);
					StopUNIS();
				}
			}
			else
			{
				cntTimerUNIS = 0;
			}
			
			if(theApp.m_bAutoStartUNIS && jobTypeUNIS == JOB_READY && theApp.statusServiceUNIS == SERVICE_STOPPED)	//자동실행함.
			{
				StartUNIS();
			}
		}
		else if(jobTypeUNIS == JOB_START)
		{
			if(cntTimerUNIS > TIMEOUT_START_ERROR)	//5분간 타임아웃 대기
			{
				m_statusUNIS.Format("UNIS :Start Process Time Out");
				message_output(m_statusUNIS);
				jobTypeUNIS = JOB_READY;
			}
			if(theApp.statusServiceUNIS == SERVICE_STOPPED)	// Service Stopped
			{
				if(!FindBackgroundProcess(UNIS_ServiceName))
				{
					if(!ServiceStart(UNIS_ServiceName))
					{
						//서비스 중단상태
						m_statusUNIS.Format("Fail to start service.!!!");
						jobTypeUNIS = JOB_READY;
					}
				}
			}
			else if(theApp.statusServiceUNIS == SERVICE_RUNNING)	//Running ==> 작업완료
			{
				cntTimerUNIS = 0;
				jobTypeUNIS = JOB_READY;
			}
		}
		else if(jobTypeUNIS == JOB_STOP)
		{
			if(cntTimerUNIS > TIMEOUT_STOP_ERROR)	//5분간 타임아웃 대기
			{
				m_statusUNIS.Format("UNIS : Stop Process Time Out");
				message_output(m_statusUNIS);
				jobTypeUNIS = JOB_READY;
			}
			// 					if(theApp.statusServiceUNIS == 2)
			// 					{
			// 						RemoveProcess(m_hWnd, UNIS_ProcessClass);
			// 					}
			if(theApp.statusServiceUNIS == SERVICE_RUNNING)	//Running ==> 작업완료
			{
				ServiceStop(UNIS_ServiceName);
			}
			if(theApp.statusServiceUNIS == SERVICE_STOPPED)
			{
				cntTimerUNIS = 0;
				jobTypeUNIS = JOB_READY;
			}
		}
		
		if(theApp.m_bSetStopUNIS)
		{
			StopUNIS();
		}
	}
	catch (CException* e)
	{
	}

				
				
}

void CMainFrame::CMDCheckStatus()
{
	try
	{
		CString strMsg;
		
		cntTimerCMD++;
		BYTE tempStatus = GetServiceStatus(CMD_ServiceName);
//		m_statusCMD = GetStatusString(tempStatus, cntTimerCMD);
		
		if(tempStatus != theApp.statusServiceCMD)
		{
			theApp.statusServiceCMD = tempStatus;	
			SetStatusINI(IDX_CMD, theApp.statusServiceCMD);
		}
		
		
		
		// 				if(theApp.statusServiceCMD == 0)	//Error
		// 				{
		// 					message_output("Fail to get service status.!!!");
		// 					return ;
		// 				}
		// 				else if(theApp.statusServiceCMD == 1) // Uninstall
		// 				{
		// 					message_output("CMD is not installed.!!!");
		// 					return;
		// 				}
		
		//Job Process 진행
		if(jobTypeCMD == JOB_READY)
		{
			//CMD Holding Check
			
			bool bWatchDog = GetWatchDogValueCMD(m_strTempTime);
			
			if(theApp.m_bDebugMessage)
			{
				strMsg.Format("CMD: bWatchDog:[%d], Time:[%s]", bWatchDog, m_strTempTime);
				message_output(strMsg);
			}
			
			if(bWatchDog)
			{				
				//str = GetWatchDogValueCMD(bSetServiceLogonCMD);
				if(strcmp(strLastRegistCMD , m_strTempTime) != 0)
				{
					if(cntTimerCMD > TIMEOUT_CMD_MESSAGE)	//CMD는 30초 이상이면 일단 로그기록해 둠
					{
						m_statusCMD.Format("CMD : Waiting Process.(%d)", cntTimerCMD);
						message_output(m_statusCMD);
					}
					strLastRegistCMD = m_strTempTime;
					cntTimerCMD = 0;
				}
				else
				{
					strMsg.Format("LastRegistCMD:[%s], Now:[%s]", strLastRegistCMD, m_strTempTime);
					message_output(strMsg);
				}
				
				if(cntTimerCMD > TIMEOUT_CMD_HOLDING)
				{
					m_statusCMD.Format("CMD : Holding Process.(%d)", cntTimerCMD);
					message_output(m_statusCMD);
					StopCMD();
				}
			}
			else
			{
				cntTimerCMD = 0;
			}
			
			if(theApp.m_bAutoStartCMD && jobTypeCMD == JOB_READY && theApp.statusServiceCMD == SERVICE_STOPPED)	//자동실행함.
			{
				StartCMD();
			}
		}
		else if(jobTypeCMD == JOB_START)
		{
			if(cntTimerCMD > TIMEOUT_START_ERROR)	//5분간 타임아웃 대기
			{
				m_statusCMD = "CMD : Start Process Time Out";
				message_output(m_statusCMD);
				jobTypeCMD = JOB_READY;
			}
			if(theApp.statusServiceCMD == SERVICE_STOPPED)	//Service Stopped ==> Start
			{
				if(!FindBackgroundProcess(CMD_ServiceName))	//백그라운드 Process 멈추고 나서 실행
				{
					if(!ServiceStart(CMD_ServiceName))
					{
						//서비스 중단상태
						m_statusCMD.Format("Fail to start service.!!!");
						message_output(m_statusCMD);
						jobTypeCMD = JOB_READY;
					}
				}
			}
			else if(theApp.statusServiceCMD == SERVICE_RUNNING)	//Running ==> 작업완료
			{
				cntTimerCMD = 0;
				jobTypeCMD = JOB_READY;
			}
		}
		else if(jobTypeCMD == JOB_STOP)
		{
			if(cntTimerCMD > TIMEOUT_STOP_ERROR)	//5분간 타임아웃 대기
			{
				m_statusCMD.Format("CMD : Stop Process Time Out");
				message_output(m_statusCMD);
				jobTypeCMD = JOB_READY;
			}
			// 					if(theApp.statusServiceCMD == 2)	//Background Process
			// 					{
			// 						RemoveProcess(m_hWnd, CMD_ProcessClass);
			// 					}
			if(theApp.statusServiceCMD == SERVICE_RUNNING)	//Running
			{
				ServiceStop(CMD_ServiceName);
			}
			if(theApp.statusServiceCMD == SERVICE_STOPPED)	//Service Stopped
			{
				cntTimerCMD = 0;
				jobTypeCMD = JOB_READY;
			}
		}
		
		if(theApp.m_bSetStopCMD)
		{
			StopCMD();
		}
	}
	catch (CException* e)
	{
	}

			
}

void CMainFrame::WORKCheckStatus()
{
	try
	{
		CString strMsg;
		cntTimerWORK++;
		BYTE tempStatus = GetServiceStatus(WORK_ServiceName);
//		m_statusWORK = GetStatusString(tempStatus, cntTimerWORK);
		
		if(tempStatus != theApp.statusServiceWORK)
		{
			theApp.statusServiceWORK = tempStatus;	
			SetStatusINI(IDX_WORK, theApp.statusServiceWORK);
		}
		
		
		
		//Job Process 진행
		if(jobTypeWORK == JOB_READY)
		{
			//WORK Holding Check
			
			bool bWatchDog = GetWatchDogValueWORK(m_strTempTime);
			
			if(theApp.m_bDebugMessage)
			{
				strMsg.Format("WORK: bWatchDog:[%d], Time:[%s]", bWatchDog, m_strTempTime);
				message_output(strMsg);
			}
			
			if(bWatchDog)
			{				
				//str = GetWatchDogValueWORK(bSetServiceLogonWORK);
				if(strcmp(strLastRegistWORK , m_strTempTime) != 0)
				{
					if(cntTimerWORK > TIMEOUT_WORK_MESSAGE)	//WORK는 30초 이상이면 일단 로그기록해 둠
					{
						m_statusWORK.Format("WORK : Waiting Process.(%d)", cntTimerWORK);
						message_output(m_statusWORK);
					}
					strLastRegistWORK = m_strTempTime;
					cntTimerWORK = 0;
				}
				else
				{
					strMsg.Format("LastRegistWork:[%s], Now:[%s]", strLastRegistWORK, m_strTempTime);
					message_output(strMsg);
				}
				
				if(cntTimerWORK > TIMEOUT_WORK_HOLDING)
				{
					m_statusWORK.Format("WORK : Holding Process.(%d)", cntTimerWORK);
					message_output(m_statusWORK);
					StopUWORK();
				}
			}
			else
			{
				cntTimerWORK = 0;
			}
			
			if(theApp.m_bAutoStartWORK && jobTypeWORK == JOB_READY && theApp.statusServiceWORK == SERVICE_STOPPED)	//자동실행함.
			{
				StartUWORK();
			}
		}
		else if(jobTypeWORK == JOB_START)
		{
			if(cntTimerWORK > TIMEOUT_START_ERROR)	//5분간 타임아웃 대기
			{
				m_statusWORK = "WORK : Start Process Time Out";
				message_output(m_statusWORK);
				jobTypeWORK = JOB_READY;
			}
			if(theApp.statusServiceWORK == SERVICE_STOPPED)	//Service Stopped ==> Start
			{
				if(!FindBackgroundProcess(WORK_ServiceName))	//백그라운드 Process 멈추고 나서 실행
				{
					if(!ServiceStart(WORK_ServiceName))
					{
						//서비스 중단상태
						m_statusWORK.Format("Fail to start service.!!!");
						message_output(m_statusWORK);
						jobTypeWORK = JOB_READY;
					}
				}
			}
			else if(theApp.statusServiceWORK == SERVICE_RUNNING)	//Running ==> 작업완료
			{
				cntTimerWORK = 0;
				jobTypeWORK = JOB_READY;
			}
		}
		else if(jobTypeWORK == JOB_STOP)
		{
			if(cntTimerWORK > TIMEOUT_STOP_ERROR)	//5분간 타임아웃 대기
			{
				m_statusWORK.Format("WORK : Stop Process Time Out");
				message_output(m_statusWORK);
				jobTypeWORK = JOB_READY;
			}
			// 					if(theApp.statusServiceWORK == 2)	//Background Process
			// 					{
			// 						RemoveProcess(m_hWnd, WORK_ProcessClass);
			// 					}
			if(theApp.statusServiceWORK == SERVICE_RUNNING)	//Running
			{
				ServiceStop(WORK_ServiceName);
			}
			if(theApp.statusServiceWORK == SERVICE_STOPPED)	//Service Stopped
			{
				cntTimerWORK = 0;
				jobTypeWORK = JOB_READY;
			}
		}
		
		if(theApp.m_bSetStopWORK)
		{
			StopUWORK();
		}
	}
	catch (CException* e)
	{
	}			
}

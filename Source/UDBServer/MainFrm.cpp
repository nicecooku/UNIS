// MainFrm.cpp : implementation of the CMainFrame class
//

#include "stdafx.h"
#include "AppVersion.h"
#include "UDBServer.h"

#include "MainFrm.h"
#include "ClientSocket.h"
#include "Util.h"

#include "NTService.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

typedef struct arg
{
	int argc;
	LPTSTR argv[2];
	HWND hWnd;
} ARG;

UINT	MainServiceThdFunc(LPVOID pParam);
/////////////////////////////////////////////////////////////////////////////
// CMainFrame

IMPLEMENT_DYNCREATE(CMainFrame, CFrameWnd)

BEGIN_MESSAGE_MAP(CMainFrame, CFrameWnd)
	//{{AFX_MSG_MAP(CMainFrame)
	ON_WM_CREATE()
	ON_WM_DESTROY()
//	ON_WM_TIMER()
	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_SOCKET_THREAD, OnSocketThread)
	ON_WM_TIMER()
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMainFrame construction/destruction
CMainFrame::CMainFrame()
{
	// TODO: add member initialization code here
	
}

CMainFrame::~CMainFrame()
{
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
int CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct) 
{
	if (CFrameWnd::OnCreate(lpCreateStruct) == -1)
		return -1;
	
	static ARG arg;
	arg.argc = 2;
	arg.argv[1] = ((CUDBServerApp*)AfxGetApp())->m_lpCmdLine;
	arg.hWnd = m_hWnd;

//	NTSERVICE로 동작하기 위한 쓰레드 (NT계열만 됨)
//	Debugging 시 주석처리하면 됨
#ifndef _DEBUG
	m_pSrvThd = AfxBeginThread((AFX_THREADPROC)MainServiceThdFunc, &arg, THREAD_PRIORITY_NORMAL);
#endif

	WatchDog_Enable(true); // 처음부터 시작
	
	// 5초당 한번씩 프로세서 체크
	SetTimer(TIMER_CHECK_PROC, CHECK_PROC_TIME, NULL); 
	return 0;
}

void CMainFrame::OnDestroy() 
{
	WatchDog_Enable(false);

	message_output("MainFrame Destroy.!!!!");
	KillTimer(TIMER_CHECK_PROC);
	CFrameWnd::OnDestroy();
}

BOOL CMainFrame::SetRegKey()
{
	HKEY	hKey;

	char version[128]; ZeroMemory(version, sizeof version);
	sprintf(version, "%s", DEF_APP_VERSION);
	if (::RegCreateKey(HKEY_LOCAL_MACHINE, "software\\UDBServerService", &hKey) == ERROR_SUCCESS) 
	{
		if(::RegSetValueEx(hKey, "ver", 0, REG_EXPAND_SZ, (CONST BYTE*)version, sizeof(version)) == ERROR_SUCCESS)
			return TRUE;
	}
	ErrorProcess(PMT_ERRORETC, ERR_REGKEY);
	return FALSE;

}

DWORD CMainFrame::GetOsVersion(void)
{
	OSVERSIONINFO osversion;

	osversion.dwOSVersionInfoSize = sizeof(OSVERSIONINFO);
	GetVersionEx(&osversion);	

	return osversion.dwPlatformId;
}

UINT MainServiceThdFunc(LPVOID pParam)
{
	ARG * arg = (ARG *) pParam;

	CNTService * pMyService = CNTService::Create("UDBServerService", (LPTHREAD_START_ROUTINE)NULL, NULL);
	pMyService->m_hMainWnd = arg->hWnd;

    if (!pMyService->ParseStandardArgs(arg->argc, arg->argv)) 
	{

		message_output("Start Service.!!!");

		//start service
		pMyService->StartService();

		message_output("End Service.!!!");
    }

	//end service
	delete pMyService;
	pMyService = NULL;
	
	::SendMessage(arg->hWnd, WM_CLOSE, NULL, NULL);
	return 0;
}

LRESULT CMainFrame::OnSocketThread(WPARAM wEvent, LPARAM pSock)
{
	DWORD Event = (DWORD)wEvent;
	CMySocket* pMySocket = (CMySocket*)pSock;

	pMySocket->Close();
	delete pMySocket;
	return 0;
}


/*
void CMainFrame::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	KillTimer(nIDEvent);

	// Check WatchDog
	WatchDog_Check();

	// Check Listen Socket
	if(theApp.pListenSocket->fListenSocket == false)	
	{
		if(theApp.pListenSocket->Listen())
		{
			theApp.pListenSocket->fListenSocket = true;
			message_output("Listen Socket is restarted.!!!");
		}
		else
		{
			theApp.pListenSocket->fListenSocket = false;
			message_output("Fail to restart Listen().!!!");
		}
	}

	SetTimer(TIMER_CHECK_PROC, CHECK_PROC_TIME, NULL);

	CFrameWnd::OnTimer(nIDEvent);
}
*/

void CMainFrame::OnTimer(UINT_PTR nIDEvent)
{
	// TODO: 여기에 메시지 처리기 코드를 추가 및/또는 기본값을 호출합니다.
	KillTimer(nIDEvent);

	// Check WatchDog
	WatchDog_Check();

	// Check Listen Socket
	if(theApp.pListenSocket->fListenSocket == false)	
	{
		if(theApp.pListenSocket->Listen())
		{
			theApp.pListenSocket->fListenSocket = true;
			message_output("Listen Socket is restarted.!!!");
		}
		else
		{
			theApp.pListenSocket->fListenSocket = false;
			message_output("Fail to restart Listen().!!!");
		}
	}

	SetTimer(TIMER_CHECK_PROC, CHECK_PROC_TIME, NULL);
	CFrameWnd::OnTimer(nIDEvent);
}

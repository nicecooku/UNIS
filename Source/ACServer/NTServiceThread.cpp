// NTServiceThread.cpp: implementation of the CNTServiceThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "MainFrame.h"
#include "NTService.h"
#include "NTServiceThread.h"
#include "Util.h"
//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CNTServiceThread::CNTServiceThread(CMainFrame& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	pMyService = NULL;
	Start();
}

CNTServiceThread::~CNTServiceThread()
{
	m_br = FALSE;
	SetEvent(m_rMain.m_hNTServiceEvent);
	WaitForTermination();
}

void CNTServiceThread::Run()
{
	BOOL  bRet = TRUE;

	//CNTService * pMyService = CNTService::Create("UNIS_Server", (LPTHREAD_START_ROUTINE)NULL, NULL);
	pMyService = CNTService::Create("UNIS_Server", (LPTHREAD_START_ROUTINE)NULL, NULL);
	pMyService->m_hMainWnd = m_rMain.m_Arg.hWnd;

    if(!pMyService->ParseStandardArgs(m_rMain.m_Arg.argc, m_rMain.m_Arg.argv)) 
	{
		// 서비스 시작
		bRet = pMyService->StartService();
		message_output("UNIS_Server service is stoped. !!!");
    }

	//서비스 Object 삭제
	delete pMyService;
	pMyService = NULL;

	m_rMain.m_bTerminate = TRUE;

	// MainFrame으로 WM_CLOSE 메시지를 전송하여 프로그램을 종료하게 한다.
	::PostMessage(m_rMain.m_Arg.hWnd, WM_CLOSE, NULL, NULL);
}


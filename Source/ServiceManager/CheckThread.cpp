#include "StdAfx.h"
#include "ServiceManager.h"
#include "CheckThread.h"

// 사용중인 모든 DB 상태를 체크함(에러시 재접속함)
CCheckThread::CCheckThread(CMainFrame& rMain): rMain(rMain)
{
	m_br = TRUE;
	Start();
}

CCheckThread::~CCheckThread()
{
	m_br = FALSE;
	WaitForTermination(5000);
}

void CCheckThread::Run()
{
	while(m_br)
	{
		rMain.bCheckThread = true; // WatchDog 변경허용(동작중임)
	
		rMain.GetCheckWatchDog();

		if(theApp.m_bDBChange)
		{
			rMain.ProcessDBInfoChanged();
		}
	
		Sleep(1000);
	}
}
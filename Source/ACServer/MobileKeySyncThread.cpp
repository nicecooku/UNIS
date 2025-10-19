#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "Util.h"
#include "MobileKeySyncThread.h"
//모바일키 자동동기화(유효기간) 추가
#include "MobileKeySynch.h"


CMobileKeySyncThread::CMobileKeySyncThread(CMainFrame& rMain): m_rMain(rMain)
{

	m_br = TRUE;
	
	Start();
}

CMobileKeySyncThread::~CMobileKeySyncThread()
{
	m_br = FALSE;
	WaitForTermination(5000);
}

void CMobileKeySyncThread::Run()
{
	while(m_br)
	{
		MobileKeyAuthSynch(m_rMain);
		
		Sleep(IMKEY_SYNCH_SEC);		
	}
}


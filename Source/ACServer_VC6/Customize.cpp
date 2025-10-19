#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "Util.h"
#include "Customize.h"

#ifdef _SHOPRITE_ACCESS
#include "Custom_ShopriteAccess.h"
#endif

//모바일키 자동동기화(유효기간) 추가
#include "MobileKeySynch.h"

long	nCustomIndex;

CCustomThread::CCustomThread(CMainFrame& rMain): m_rMain(rMain)
{
	nCustomIndex = 0;
	m_br = TRUE;

	Start();
}

CCustomThread::~CCustomThread()
{
	m_br = FALSE;
	WaitForTermination(5000);
}

void CCustomThread::Run()
{
	while(m_br)
	{
#ifdef _SHOPRITE_ACCESS
		// 10 mSec 당 1개씩 동기화 처리
		ProcessSynchUserFromCenter(m_rMain);
		Sleep(10);
		continue;
#endif

		// DB연결시만 처리함 
		for(int i = 0; i < TIME_CUSTOM_THREAD_SEC;  i ++)
		{
			if(m_br == FALSE) break;
			Sleep(1000);
		}
				

		//모바일키 유효기간 자동갱신 동기화		
		
		
	}
}


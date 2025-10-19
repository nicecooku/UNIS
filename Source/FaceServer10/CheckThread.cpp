#include "stdafx.h"
#include "FaceServer.h"
#include "MainFrame.h"
#include "Util.h"
#include "CheckThread.h"
#include "DBFunction.h"

//#include <NLicense.h>
	
// 사용중인 모든 DB 상태를 체크함(에러시 재접속함)
CCheckThread::CCheckThread(CMainFrame& rMain): rMain(rMain)
{
	oldCheckHour = 0; // 다음날 부터 적용(오늘은 설치했으니 마이 바빠 ==> 그리 급한것도 아니니 패스)
	bToDoProcess = false; 
	ctDatabase = 0;

	ctSynchTerminalPool = 0;
	ctSynchUserPool = 0;

	m_br = TRUE;
	m_bUserLoad = FALSE;

	sprintf(szLicPath, "%s%s", theApp.m_szInstallDir, "FaceMatcher.lic");					 
 	sprintf(szDeActivationPath, "%s%s", theApp.m_szInstallDir, "FaceDeActivation.lic");		

	Start();

//	NCoreOnStart();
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

		// DB 연결상태 체크 및 재접속 처리
		ctDatabase++;
		if(ctDatabase >= CHECK_TIME_DATABASE) // 5 초당 한번씩 체크
		{
			ctDatabase = 0;
			
			if(theApp.m_bConnect == FALSE)
			{
				theApp.SvrConnect();
				
				if(theApp.m_bConnect)				
				{
					message_output("UNIS_Server connection Succeed!");	
											
				}
				else
				{
					message_output("UNIS_Server connection failed!");
				}
			}
			
			if(theApp.m_bConnect)
			{
				if(theApp.m_bLogon == FALSE)
				{
					rMain.RequestLogon();
				}
			}

			if (rMain.m_bLicense == FALSE)
			{
				//Neurotechnology SDK 10 라이센스 체크
				const NChar * components = { N_T("Biometrics.FaceMatchingFast") };	//
				if (!NLicense::ObtainComponents(N_T("/local"), N_T("5000"), components))
				{
					components = { N_T("Biometrics.FaceMatching") };
					if (!NLicense::ObtainComponents(N_T("/local"), N_T("5000"), components))
					{
						if (theApp.m_bDebugMessage) message_output("Could not obtain licenses for components");
						rMain.m_bLicense = FALSE;
					}
					else
					{
						message_output("Find License - Biometrics.FaceMatching");
						rMain.m_bLicense = TRUE;
					}
				}
				else
				{
					message_output("Find License - Biometrics.FaceMatchingFast");
					rMain.m_bLicense = TRUE;
				}
			}

			if(theApp.m_bConnect && m_bUserLoad == FALSE)
			{
				//UDB 연결이 늦어지는 관계로 서버에 로그온 한 후 사용자 로드처리하도록 변경함.
				rMain.AllocUserData();	
				m_bUserLoad = TRUE;
			}				
			
			CheckDatabaseProcess(rMain);
			
			if(theApp.m_bConnect == TRUE && theApp.m_bLogon == TRUE)
			{
				if(theApp.m_nPollingCount <= CHECK_TIME_UNISSERVER)
				{
					SendUnisPolling();
				}
				else
				{
					message_output("Polling Count Over  => Socket, Connect, Logon - FALSE", theApp.m_nPollingCount);
					theApp.pSocket->Close();
					theApp.m_bConnect = FALSE;
					theApp.m_bLogon = FALSE;
					m_bUserLoad = FALSE;
					theApp.m_nPollingCount = 0;
				}
			}			

		}

		Sleep(1000);
	}
}


BOOL CCheckThread::CheckDatabaseProcess(CMainFrame &rMain)
{
	if(!CheckDatabaseConnection_Main())
		theApp.udbMain.fStateDB = false;
	if(theApp.udbMain.fStateDB == false)
	{
		if(DBReconnect_Main() == TRUE)
		{
			if(rMain.m_fInitializeServer == false)
			{
				rMain.SendMessage(WM_SERVER_INITIALIZE, 0, 0);
			}
		}
	}

	return TRUE;
}

void CCheckThread::SendUnisPolling()
{
	if(theApp.m_bDebugMessage)	message_output("SendUnisPolling()");

	PACKET_HEADER ph;			memset(&ph, 0x00, sizeof(PACKET_HEADER));

	ph.Start = START_MARK;
	ph.Command = CMD_TEST_COMMAND;
	ph.ClientID = theApp.m_cid;
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;

	theApp.pSocket->SendPacket(ph);
	theApp.m_nPollingCount++;

}

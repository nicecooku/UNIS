#include "stdafx.h"
#include "FaceServer.h"
#include "MainFrame.h"
#include "Util.h"
#include "CheckThread.h"
#include "DBFunction.h"

#include <NLicense.h>
	
// 사용중인 모든 DB 상태를 체크함(에러시 재접속함)
CCheckThread::CCheckThread(CMainFrame& rMain): rMain(rMain)
{
	oldCheckHour = 0; // 다음날 부터 적용(오늘은 설치했으니 마이 바빠 ==> 그리 급한것도 아니니 패스)
	bToDoProcess = false; 
	ctDatabase = 0;

	ctSynchTerminalPool = 0;
	ctSynchUserPool = 0;

	m_br = TRUE;

	m_bLicense = FALSE;
	res = N_OK;
	hId = NULL;
	hSerial = NULL;
	hLicense = NULL;

	m_bUserLoad = FALSE;

	sprintf(szLicPath, "%s%s", theApp.m_szInstallDir, "FaceMatcher.lic");					 
 	sprintf(szDeActivationPath, "%s%s", theApp.m_szInstallDir, "FaceDeActivation.lic");		

	Start();

	NCoreOnStart();
}

CCheckThread::~CCheckThread()
{
	
// 	try
// 	{
// 		hId = NULL;
// 		hLicense = NULL;
// 
// 		//라이센스 체크
// 		const NChar * components = { N_T("Biometrics.FaceMatching") };
// 		NBool available = NFalse;
// 		res = NLicenseObtainComponents(N_T("/local"), N_T("5000"), components, &available);					
// 		
// 		if(available > 0 && theApp.m_nFaceServerAuth > 0 && strlen(theApp.m_szFaceSerial) > 0)
// 		{			
// 			if(LoadLicFile(szLicPath, &hLicense))
// 			{	
// 				res = NLicenseDeactivateOnlineN(NULL, hLicense);
// 				if(NFailed(res))
// 				{
// 					res = NLicenseGenerateDeactivationIdForLicenseN(NULL, hLicense, &hId);
// 					if(NFailed(res))
// 					{
// 						message_output("NLicenseGenerateDeactivationIdForLicenseN Fail!");
// 						goto FINALLY;
// 					}
// 					
// 					if(!WriteIdFile(szDeActivationPath, hId))
// 					{
// 						goto FINALLY;
// 					}		
// 					else
// 					{
// 						message_output("NLicenseGenerateDeactivationIdForLicenseN WriteIdFile Create!!!!");
// 					}
// 				}
// 				else
// 				{
// 					message_output("online deactivation succeeded. you can now use serial number again\n");
// 				}
// 			}
// 			else
// 			{
// 				message_output("LoadLicFile Fail!");
// 			}
// 		}
// 		
// FINALLY:	
// 		NStringFree(hLicense);
// 		NStringFree(hId);
// 		
// 		NCoreOnExitEx(NFalse);
// 	}
// 	catch (...)
// 	{
// 		message_output("NLicenseDeactivateOnlineN  Exception !!!");
// 	}				

	
	m_br = FALSE;
	WaitForTermination(5000);
}




void CCheckThread::Run()
{
	while(m_br)
	{
		rMain.bCheckThread = true; // WatchDog 변경허용(동작중임)

//		if(theApp.m_bUserLoad)
//		{
			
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


// 				if(theApp.m_nFaceServerAuth > 0 )	//환경설정에서 Face인증 사용여부 체크
// 				{								
// 					//라이센스 체크
// 					const NChar * components = { N_T("Biometrics.FaceMatching") };
// 					NBool available = NFalse;
// 					res = NLicenseObtainComponents(N_T("/local"), N_T("5000"), components, &available);					
// 					
// 					if(available == 0)
// 					{
// 						if(strlen(theApp.m_szFaceSerial) <= 0)
// 						{
// 							goto FINALLY;
// 						}
// 						ShellExecute(NULL, "open", "pg.exe", "-install", theApp.m_szInstallDir, SW_HIDE);	
// 
// 						if(!LoadSerialFile(theApp.m_szFaceSerial, &hSerial))						
// 						{
// 							message_output("LoadSerialFile Fail!");
// 							goto FINALLY;
// 						}							
// 
// 
// 						res = NLicenseGenerateIdN(NULL, hSerial, &hId);					
// 						if(NFailed(res))
// 						{				
// 							message_output("NLicenseGenerateIdN Fail!", res);
// 							goto FINALLY;
// 						}
// 						
// 						res = NLicenseActivateOnlineN(hId, &hLicense);
// 						if(NFailed(res))
// 						{
// 							message_output("LicenseActivateOnline Fail!", res);
// 							goto FINALLY;
// 						}
// 						else
// 						{
// 							m_bLicense = TRUE;
// 							
// 							if(!WriteLicFile(szLicPath, hLicense))
// 							{
// 								message_output("WriteLicFile Fail!");								
// 								goto FINALLY;
// 								
// 							}
// 							else
// 							{							
// 								ShellExecute(NULL, "open", "pg.exe", "-install", theApp.m_szInstallDir, SW_HIDE);
// 							}							
// 						}
// FINALLY:
// 						NStringFree(hId);
// 						NStringFree(hLicense);
// 						//					NCoreOnExitEx(NFalse);
// 						
// 					}
// 				}

			}
//		}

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

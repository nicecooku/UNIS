// AuthThread.cpp: implementation of the CAuthThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "FaceServer.h"
#include "AuthThread.h"

#include "User.h"

//#include <Core/NTypes.h>
// #include <NCore.h>
// #include <NLRecord.h>
// #include <NLExtractor.h>
// #include <NMatcher.h>
// #include <NLicensing.h>

#include <NCore.hpp>
#include <NBiometricClient.hpp>
#include <NBiometrics.hpp>
#include <NLicensing.hpp>
#include <IO/NBuffer.hpp>


#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

int g_nSuccessScore[4] = {112, 120, 132, 144};

using namespace std;
using namespace Neurotec;
using namespace Neurotec::Licensing;
using namespace Neurotec::Biometrics;
using namespace Neurotec::Biometrics::Client;
using namespace Neurotec::IO;

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////


CAuthThread::CAuthThread(CMainFrame& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	Start();
}

CAuthThread::~CAuthThread()
{
	m_br = FALSE;
	SetEvent(m_rMain.m_hAuthEvent);
	WaitForTermination();
}

void CAuthThread::Run()
{
	DWORD dwRet = 0;
	DWORD dwStart, dwEnd;
	long nSecond;
	long nUid = -1;

	while(m_br)
	{
		dwRet = WaitForSingleObject(m_rMain.m_hAuthEvent, INFINITE);

		if (dwRet == WAIT_FAILED || dwRet == WAIT_TIMEOUT)
		{
			ResetEvent(m_rMain.m_hAuthEvent);
			continue;
		}
		else
		{
			MATCH_INFO* pMatchInfo = NULL;
			pMatchInfo = m_rMain.GetNextVerifyObject();
			do 
			{
				if(pMatchInfo)
				{
					pMatchInfo->bProgress = PROCESS_WORKING;   // 2019.05.10 이동

					if (pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_N)
					{
						list<long> lstMatchedUser;
						list<long>::iterator lstIter;

						USER_DATA* pUserData = NULL;

						long nUid = -1;
						long nBestUID = -1;
						long nBestScore = 0;
						pMatchInfo->MatchedResult.UserID = -1;
						pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;

						NBuffer *nbuffer = new NBuffer(&pMatchInfo->AuthData[0], pMatchInfo->AuthDataLength);
						NSubject subject;
						subject.SetTemplateBuffer(*nbuffer);
						subject.SetId("Identify");

						m_rMain.biometricClient.SetMatchingThreshold(g_nSuccessScore[pMatchInfo->SecuLevel.identify]);  //레벨별 스코어
						m_rMain.biometricClient.SetFacesMatchingSpeed(nmsHigh);
						m_rMain.biometricClient.SetMatchingMaximalResultCount(5);
						NBiometricStatus status = m_rMain.biometricClient.Identify(subject);

						/*NBiometricTask Task = biometricClient.CreateTask(nboIdentify, subject);
						biometricClient.PerformTask(Task);
						NBiometricStatus status = Task.GetStatus();*/

						if (status == nbsOk)
						{
							NSubject::MatchingResultCollection matchingResult = subject.GetMatchingResults();
							int matchingResultCount = matchingResult.GetCount();
							for (int i = 0; i < matchingResultCount; i++)
							{
								NMatchingResult r = matchingResult.Get(i);
								long findidx = atoi(r.GetId().GetBuffer());
								nUid = findidx / 10;
								
								if (r.GetScore() > nBestScore)
								{
									nBestScore = r.GetScore();	//최고점을 저장
									nBestUID = nUid;
								}
								if (r.GetScore() > 80)			
								{
									lstMatchedUser.push_back(nUid);
								}
							}
							
							if (nBestScore < g_nSuccessScore[pMatchInfo->SecuLevel.identify])	//최고점이 기준스코어보다 적다면
							{
								if (theApp.m_bDebugMessage) message_output("[Identify] less then standard score", nBestUID, nBestScore);
							}
							else
							{
								int nMatchedCount = 0;
								for (lstIter = lstMatchedUser.begin(); lstIter != lstMatchedUser.end(); lstIter++)
								{
									long nID = *lstIter;

									if (nID == nBestUID)
									{
										nMatchedCount++;
									}
								}
								if (nMatchedCount < 2)
								{
									if (theApp.m_bDebugMessage)  message_output("[Identify] Matched Count less then 2", nBestUID, nBestScore);
								}
								else
								{
									pMatchInfo->MatchedResult.UserID = nBestUID;
									pMatchInfo->MatchedResult.Result = RESULT_AUTHORIZED;
									if (theApp.m_bDebugMessage) message_output("[Identify] RESULT_AUTHORIZED", nBestUID, nBestScore);
								}
								
							}

						}
						else 
						{
							if (theApp.m_bDebugMessage)  message_output("[Identify] No User", status);
						}
						
					}
					else if (pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_1)
					{
						USER_TEMPLATE *pUserTemplate = m_rMain.m_pUser->m_mapUser[pMatchInfo->UserID];
						if (pUserTemplate != NULL)
						{
							NBuffer *nbuffer = new NBuffer(&pMatchInfo->AuthData[0], pMatchInfo->AuthDataLength);
							NSubject referenceSubject;
							referenceSubject.SetTemplateBuffer(*nbuffer);
							
							for (int i = 0; i < pUserTemplate->faceCount; i++)
							{
								NBuffer *nbuffer2 = new NBuffer(pUserTemplate->faceIdx[i].face, pUserTemplate->faceIdx[i].faceLen);
								NSubject candidateSubject;
								candidateSubject.SetTemplateBuffer(*nbuffer2);
								
								NBiometricStatus status = m_rMain.biometricClient.Verify(referenceSubject, candidateSubject);
								if (status == nbsOk)
								{
									if (referenceSubject.GetMatchingResults().Get(0).GetScore() >= g_nSuccessScore[pMatchInfo->SecuLevel.verify])
									{
										pMatchInfo->MatchedResult.UserID = pUserTemplate->uid;
										pMatchInfo->MatchedResult.Result = RESULT_AUTHORIZED;

										if (theApp.m_bDebugMessage) message_output("[Verify] RESULT_AUTHORIZED", pUserTemplate->uid);
										break;
									}
									else
									{
										pMatchInfo->MatchedResult.UserID = pUserTemplate->uid;	//-1이 아닌 
										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;

										if (theApp.m_bDebugMessage) message_output("[Verify] less than standard score", pUserTemplate->uid);
									}
								}
								else
								{
									pMatchInfo->MatchedResult.UserID = pMatchInfo->UserID = nUid = -1;
									pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
									if (theApp.m_bDebugMessage) message_output("[Verify] Failed", pUserTemplate->uid, status);
								}
								
							}
							
						}
					}

					//인증결과를 UNIS서버에 전달함.
					SendResult(pMatchInfo);
					pMatchInfo->bProgress = PROCESS_FINISHED;   // 2019.05.10 추가
				}
			} while(pMatchInfo = m_rMain.GetNextVerifyObject());

			ResetEvent(m_rMain.m_hAuthEvent);
		}
	}
}

void CAuthThread::SendResult(MATCH_INFO *pMatchInfo)
{
	if(pMatchInfo->TerminalID == -1000) // 유사 얼굴 체크 TID로 구분하지 않고 새로 만들어서 해도 됨
	{
		PACKET_HEADER ph;
		memset(&ph, 0x00, sizeof(PACKET_HEADER));
		
		ph.Start = START_MARK;
		ph.Command = CMD_REQUEST_DUPLICATE_FACE;
		ph.ClientID = pMatchInfo->CID;
		ph.Param1 = 1;
		ph.Param2 = pMatchInfo->MatchedResult.UserID;
		ph.ExtraDataLen = sizeof(MATCH_INFO);
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)pMatchInfo, ph.ExtraDataLen);
		theApp.pSocket->SendPacket(ph, pMatchInfo);

		if(theApp.m_bDebugMessage) message_output("-->Send Duplication Result");
	}
	else
	{		
		PACKET_HEADER ph;
		memset(&ph, 0x00, sizeof(PACKET_HEADER));

		ph.Start = START_MARK;
		ph.Command = CMD_REQUEST_AUTH_FACE;
		ph.Param1 = pMatchInfo->MatchedResult.UserID;
		ph.ExtraDataLen = sizeof(MATCH_INFO);
		ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
		ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)pMatchInfo, ph.ExtraDataLen);
		theApp.pSocket->SendPacket(ph, pMatchInfo);

		if(theApp.m_bDebugMessage) message_output("-->Send Result");
	}
}

// AuthThread.cpp: implementation of the CAuthThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "FaceServer.h"
#include "AuthThread.h"

#include "User.h"

#include <NTypes.h>
#include <NCore.h>
#include <NLRecord.h>
#include <NLExtractor.h>
#include <NMatcher.h>
#include <NLicensing.h>

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

int g_nSuccessScore[4] = {112, 120, 132, 144};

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
					NResult result = N_OK;
					HNMatcher matcher = NULL;
					HNMatchingDetails hMatchingDetails = NULL;
					NInt score;					

					const NChar * components = { N_T("Biometrics.FaceMatching") };
 					NBool available = NFalse;
					result = NLicenseObtainComponents(N_T("/local"), N_T("5000"), components, &available);			

					//result = NLicenseIsComponentActivated(components, &available);

//					result = NLicenseReleaseComponents(components);

					list<long> lstMatchedUser;
					list<long>::iterator lstIter;

					pMatchInfo->bProgress = PROCESS_WORKING;

					USER_DATA* pUserData = NULL;

					long nUid = -1;
					long nBestUID = -1;
					long nBestScore = 0;
					pMatchInfo->MatchedResult.UserID = -1;
					pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;


					CString strMsg;
					strMsg.Format("CAuthThread::Run  Face License available is:[%d]", available);
					if(theApp.m_bDebugMessage) message_output(strMsg);
					
						
					result = NMCreate(&matcher);
					if(result != N_OK)
					{						
						message_output("NMCreate matcher failed!");
					}
					else
					{
						if(pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_N)
						{							
							result = NMIdentifyStartEx(matcher, &pMatchInfo->AuthData[0], pMatchInfo->AuthDataLength , &hMatchingDetails);
							if(NFailed(result))
							{
								pMatchInfo->MatchedResult.Result = RESULT_NO_LICENSE;
								message_output("NMIdentifyStartEx failed!");
							}
							else
							{
								m_rMain.m_pUser->m_mapUserIter = m_rMain.m_pUser->m_mapUser.begin();
								for(; m_rMain.m_pUser->m_mapUserIter != m_rMain.m_pUser->m_mapUser.end(); )
								{
									nUid = m_rMain.m_pUser->m_mapUserIter->first;
									USER_TEMPLATE *pUserTemplate = m_rMain.m_pUser->m_mapUserIter->second;
									if(pUserTemplate != NULL && pUserTemplate->OnetoN)
									{
										for(int i = 0; i < pUserTemplate->faceCount; i++)
										{
											result = NMIdentifyNextEx(matcher, pUserTemplate->faceIdx[i].face, pUserTemplate->faceIdx[i].faceLen, hMatchingDetails, &score);
											if(NFailed(result))
											{
												if(theApp.m_bDebugMessage)	message_output("NMidentifyNextEx Failed!");
												//	break;
											}												
											
											if(score > 85)	//85점 이상의 것들을 따로 리스트에 추가함.
											{												
												if(theApp.m_bDebugMessage)
												{
													CString strMsg;
													strMsg.Format("UID:[%d] , Score:[%d] ", pUserTemplate->uid, score);
													message_output(strMsg);
												}

												lstMatchedUser.push_back(pUserTemplate->uid);
												
												if(score > nBestScore)
												{
													nBestScore = score;	//최고점을 저장
													nUid = nBestUID = pUserTemplate->uid;
												}
											}
											else if(score > 0) // 인증률이 낮은 Score 로그 남기기 위해 
											{												
												if(theApp.m_bDebugMessage) 
												{
													CString strMsg;
													strMsg.Format("Matching peak is less than reference score! UID:[%d] , Score:[%d] ", pUserTemplate->uid, score);
													message_output(strMsg);
												}
											}
										}
									}
									m_rMain.m_pUser->m_mapUserIter++;	
								}
								
								result = NMIdentifyEnd(matcher);
								if(NFailed(result))
								{
									message_output("NMIdentifyEnd Failed!");
								}								
								
								int nMatchedCount = 0;
								
								if(nBestScore < g_nSuccessScore[pMatchInfo->SecuLevel.identify])	//최고점이 기준스코어보다 적다면
								{
									nUid = -1;	// 해당 유저 없음
									if(theApp.m_bDebugMessage)
									{
										message_output("No User -1");

// 										CString strDebug;
// 										strDebug.Format("Matching peak is less than reference score. Max:%d, SuccScore:%d, BestID:%d", nBestScore, g_nSuccessScore[pMatchInfo->SecuLevel.identify], nBestUID);
// 										message_output(strDebug);										
									}
								}
								else
								{
									for(lstIter = lstMatchedUser.begin(); lstIter != lstMatchedUser.end(); lstIter++)
									{
										long nID = *lstIter;


										CString strMsg;
										strMsg.Format("MatchingCount - UID:[%d]", nID);
										if(theApp.m_bDebugMessage) message_output(strMsg);

										if(nID == nBestUID)
										{
											nMatchedCount++;
										}
									}
									
									if(nMatchedCount < 2)
									{
										pMatchInfo->MatchedResult.UserID = -1;										
										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;

										if(theApp.m_bDebugMessage) message_output("RESULT_MATCHING_FAIL");
									}
									else
									{
										pMatchInfo->MatchedResult.UserID = nBestUID;
										pMatchInfo->MatchedResult.Result = RESULT_AUTHORIZED;

										if(theApp.m_bDebugMessage) message_output("RESULT_AUTHORIZED",nBestUID);
									}
								}
								
						//		CString strMsg;
						//		strMsg.Format("Matching - BestScore:[%d], nMatchedCount:[%d]", nBestScore, nMatchedCount);
						//		if(theApp.m_bDebugMessage) message_output(strMsg);
							}							
						}
						else if(pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_1)
						{
							USER_TEMPLATE *pUserTemplate = m_rMain.m_pUser->m_mapUser[pMatchInfo->UserID];
							
							if(pUserTemplate != NULL)
							{
								for(int i = 0; i < pUserTemplate->faceCount; i++)
								{
									result = NMVerifyEx(matcher, pMatchInfo->AuthData, pMatchInfo->AuthDataLength, pUserTemplate->faceIdx[i].face, pUserTemplate->faceIdx[i].faceLen, &hMatchingDetails, &score);
									if(NFailed(result))
									{
										pMatchInfo->MatchedResult.UserID = pMatchInfo->UserID = nUid = -1;										
										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
										message_output("NMVerifyEx Failed!", pUserTemplate->uid);
										//break;
									}
									
									if(score >= g_nSuccessScore[pMatchInfo->SecuLevel.verify])
									{																			
										pMatchInfo->MatchedResult.UserID = pUserTemplate->uid;
										pMatchInfo->MatchedResult.Result = RESULT_AUTHORIZED;	

										if(theApp.m_bDebugMessage) message_output("RESULT_AUTHORIZED",pUserTemplate->uid);
										break;
									}
									else
									{
										pMatchInfo->MatchedResult.UserID = pUserTemplate->uid;	//-1이 아닌 
										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;					
										
										if(theApp.m_bDebugMessage) message_output("RESULT_MATCHING_FAIL");
									}
									
								}
							}
						}
					}
						
						
					if (hMatchingDetails)
						NObjectFree(hMatchingDetails);
					if (matcher)
						NObjectFree(matcher);
					
//					NCoreOnExitEx(NFalse);

					//인증결과를 UNIS서버에 전달함.
					SendResult(pMatchInfo);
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

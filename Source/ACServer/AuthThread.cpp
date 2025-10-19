 // AuthThread.cpp: implementation of the CAuthThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "AuthThread.h"
#include "TerminalSocket.h"
#include "TerminalSocketPool.h"
#include "ClientSocket.h"
#include "ClientSocketPool.h"
#include "Util.h"
#include "Terminal.h"
#include "../Common/UCSocketClient/UCSocketClientType.h"
//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////
/*
#define STATUS_NONE			0	
#define STATUS_PROCESSREADY	1	
#define STATUS_PROCESSING	2
#define STATUS_PROCESSED	3
*/


extern void message_logging_debug( char* msg);
extern void display_status( char *str, int len );

extern DBSERVER_INFO	g_DBServerInfo;
extern char				g_TextFIR[2048];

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
					AUTH_PROPERTY ZoneProperty;		memset(&ZoneProperty, 0x00, sizeof(AUTH_PROPERTY));	//황덕하: 타임존이 있을 경우 마지막 인증수단 체크를 위해 추가함.

					pMatchInfo->bProgress = PROCESS_WORKING;

					USER_DATA* pUserData = NULL;

					if(pMatchInfo->bMatchingType != MATCHING_TYPE_FP_1_TO_N && (pMatchInfo->bMatchingType != MATCHING_TYPE_FACE_1_TO_1 && pMatchInfo->bMatchingType != MATCHING_TYPE_FACE_1_TO_N) )
					{
						// 1:1 인증시에는 권한 체크를 먼저 한다.
						pMatchInfo->MatchedResult.Result = ChangeCodeErrorToResult(m_rMain.CheckAccessPermission(pMatchInfo, &ZoneProperty));
						/*
						pUserData = (USER_DATA*)m_rMain.FindUserWithUID(pMatchInfo->UserID);
						if(pUserData)
						{
							pMatchInfo->MatchedResult.UserID = pUserData->UserInfo.UserID;
							memcpy(pMatchInfo->MatchedResult.Name, pUserData->UserInfo.Name, SIZE_NAME);
							memcpy(&pMatchInfo->Property, &pUserData->UserInfo.Property, sizeof(USER_PROPERTY));
							if(IsValidAuthTypeWithTimezone(pMatchInfo, pUserData) == FALSE)
								pMatchInfo->MatchedResult.Result = RESULT_PERMISSION;
						}
						*/
					}
					
					switch(pMatchInfo->bMatchingType) 
					{
					case MATCHING_TYPE_FP_1_TO_N:
						IdentifyMatch(pMatchInfo);
						if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
						{
							pUserData = (USER_DATA*)m_rMain.FindUserWithUID(pMatchInfo->MatchedResult.UserID);
							if((pMatchInfo->Property.operation && pMatchInfo->Property.card) || !pMatchInfo->Property.finger || !pMatchInfo->Property.identify)
							{
								// Card and 조합인경우 1:N은 불가하다.
								pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
								break;
							}

							pMatchInfo->MatchedResult.Result = ChangeCodeErrorToResult(m_rMain.CheckAccessPermission(pMatchInfo, &ZoneProperty));
							/*
							if(IsValidAuthTypeWithTimezone(pMatchInfo, pUserData) == FALSE)
								pMatchInfo->MatchedResult.Result = RESULT_PERMISSION;
							else
								pMatchInfo->MatchedResult.Result = ChangeCodeErrorToResult(m_rMain.CheckAccessPermission(pMatchInfo));
							*/
						}
						break;
					case MATCHING_TYPE_FP_1_TO_1:
						if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
						{
							VerfiyMatch(pMatchInfo);
							if(pMatchInfo->MatchedResult.UserID > 0)
							{
								pUserData = (USER_DATA*)m_rMain.FindUserWithUID(pMatchInfo->MatchedResult.UserID);	//황덕하: 20160513
							}
						}
						break;
					case MATCHING_TYPE_PASSWORD:
						if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
						{
							pMatchInfo->MatchedResult.Result = ChangeCodeErrorToResult(m_rMain.ComparePassword(pMatchInfo->UserID, (char*)pMatchInfo->AuthData));
							if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
							{
								pMatchInfo->MatchedResult.UserID = pMatchInfo->UserID;
								pUserData = (USER_DATA*)m_rMain.FindUserWithUID(pMatchInfo->MatchedResult.UserID);	//황덕하: 20160513
							}
							else
							{
								// 2016-04-11 이재우 수정함.
								//pMatchInfo->MatchedResult.Result = m_rMain.CheckDuressPassword(pMatchInfo->UserID, (char*)pMatchInfo->AuthData);
								if(m_rMain.CheckDuressPassword(pMatchInfo->UserID, (char*)pMatchInfo->AuthData) == ERR_NONE)
									pMatchInfo->MatchedResult.Result = RESULT_DURESS;
							}
						}
						break;
					case MATCHING_TYPE_CARD:
						if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
						{
							//pMatchInfo->MatchedResult.Result = ChangeCodeErrorToResult(m_rMain.CompareRFID(pMatchInfo->RFID));
							pMatchInfo->MatchedResult.Result = ChangeCodeErrorToResult(m_rMain.CompareRFIDWithUserID(pMatchInfo->UserID, (char*)pMatchInfo->AuthData));
							
							// 카드 시리얼 저장 및 출력위해 복사함(by kks)
							memcpy(pMatchInfo->RFID, pMatchInfo->AuthData, SIZE_CARDNUM);

							if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
							{
								pMatchInfo->MatchedResult.UserID = pMatchInfo->UserID;
								//memcpy(pMatchInfo->MatchedResult.RFID, pMatchInfo->RFID, SIZE_CARDNUM);
								memcpy(pMatchInfo->MatchedResult.RFID, pMatchInfo->AuthData, SIZE_CARDNUM);
							}
						}
						break;
					case MATCHING_TYPE_MOBILEKEY:
						if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
						{
							//pMatchInfo->MatchedResult.Result = ChangeCodeErrorToResult(m_rMain.CompareMobileKey(pMatchInfo, pMatchInfo->no_mode_mkey_info));
							pMatchInfo->MatchedResult.Result = m_rMain.CompareMobileKey(pMatchInfo, pMatchInfo->no_mode_mkey_info); // 2017-01-23 kyc
							if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
							{
								pMatchInfo->MatchedResult.UserID = pMatchInfo->UserID;								
							}
						}
						break;
//황덕하(20160408): 서버얼굴인증
					case MATCHING_TYPE_FACE_1_TO_1:	//1:1은 0x1c 에서 이미 권한체크함.
						{
							if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
							{							
								pUserData = (USER_DATA*)m_rMain.FindUserWithUID(pMatchInfo->MatchedResult.UserID);							
								if(pUserData)
								{									
									memcpy(pMatchInfo->MatchedResult.Name, pUserData->UserInfo.Name, SIZE_NAME);
									memcpy(&pMatchInfo->Property, &pUserData->UserInfo.Property, sizeof(USER_PROPERTY));
									memcpy(&pMatchInfo->PropertyEx, &pUserData->UserInfo.PropertyEx, sizeof(USER_PROPERTY_EX));										

									if(pUserData->UserInfo.PropertyEx.face == 0)
									{
										pMatchInfo->MatchedResult.UserID = -1;
										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
										break;
									}
								}
								pMatchInfo->MatchedResult.Result = ChangeCodeErrorToResult(m_rMain.CheckAccessPermission(pMatchInfo, &ZoneProperty));
							}
						}
						break;
					case MATCHING_TYPE_FACE_1_TO_N:					
						{
// 							pMatchInfo->MatchedResult.Result = RESULT_AUTHORIZED; // Debug Test
// 							pMatchInfo->MatchedResult.UserID = 1;

							if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
							{	
// 얼굴 인증 1:N은 AND조건 따지지 않음
// 								//Card & FA
// 								if(pMatchInfo->Property.card && pMatchInfo->PropertyEx.face && !pMatchInfo->Property.password && !pMatchInfo->Property.finger && pMatchInfo->Property.operation)
// 								{
// 									if(pMatchInfo->UserID < 0)	//1:N Face로 매칭했을 경우
// 									{
// 										pMatchInfo->MatchedResult.UserID = -1;
// 										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
// 										break;
// 									}
// 								}
// 
// 								//FP & FA
// 								if(pMatchInfo->Property.finger && pMatchInfo->PropertyEx.face && !pMatchInfo->Property.password && !pMatchInfo->Property.card && pMatchInfo->Property.operation)
// 								{
// 									if(pMatchInfo->UserID < 0)	//1:N Face로 매칭했을 경우
// 									{
// 										pMatchInfo->MatchedResult.UserID = -1;
// 										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
// 										break;
// 									}
// 								}
// 
// 								// Card & FP & FA
// 								if(pMatchInfo->Property.card && pMatchInfo->Property.finger && pMatchInfo->PropertyEx.face && !pMatchInfo->Property.password && pMatchInfo->Property.operation)
// 								{
// 									if(pMatchInfo->UserID < 0)	//1:N Face로 매칭했을 경우
// 									{
// 										pMatchInfo->MatchedResult.UserID = -1;
// 										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
// 										break;
// 									}									
// 								}


								pUserData = (USER_DATA*)m_rMain.FindUserWithUID(pMatchInfo->MatchedResult.UserID);
								if(pUserData)
								{									
									memcpy(pMatchInfo->MatchedResult.Name, pUserData->UserInfo.Name, SIZE_NAME);
									memcpy(&pMatchInfo->Property, &pUserData->UserInfo.Property, sizeof(USER_PROPERTY));
									memcpy(&pMatchInfo->PropertyEx, &pUserData->UserInfo.PropertyEx, sizeof(USER_PROPERTY_EX));										

									if(pUserData->UserInfo.Face1toN == 0)
									{
										pMatchInfo->MatchedResult.UserID = -1;
										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
										break;
									}

									if(pUserData->UserInfo.PropertyEx.face == 0)
									{
										pMatchInfo->MatchedResult.UserID = -1;
										pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
										break;
									}
								}

								pMatchInfo->MatchedResult.Result = ChangeCodeErrorToResult(m_rMain.CheckAccessPermission(pMatchInfo, &ZoneProperty));

							}
						}
						break;
//황덕하(20160408): 서버얼굴인증 끝
					}
					

					// Blacklist 체크 항목을 협박지문 위로 이동함. 2015.10.19 이재우
					if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
					{
						if(m_rMain.CheckBlackList(pUserData) == TRUE)
						{
							pMatchInfo->MatchedResult.Result = RESULT_BLACK_LIST;
						}
					}

					// 협박지문 체크. 2015.1.7 이재우
					if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED)
					{
						USER_DATA* pUserData = (USER_DATA*)m_rMain.FindUserWithUID(pMatchInfo->MatchedResult.UserID);
						if(pUserData)
						//if(m_rMain.CheckBlackList(pUserData) == TRUE)
						{
							if(pUserData->UserInfo.DuressFinger[pMatchInfo->MatchedResult.FingerID-1] == TRUE)
								pMatchInfo->MatchedResult.Result = RESULT_DURESS;
						}
					}
					

					// 이중인증 방지 체크

					if(pMatchInfo->MatchedResult.Result == RESULT_AUTHORIZED && pMatchInfo->MatchedResult.UserID > 0 && theApp.m_sc.blockingTime > 0)
					{
						
						TIME_INFO ti; memset(&ti, 0, sizeof(TIME_INFO));
						m_rMain.GetNativeTime(pMatchInfo->TerminalID, &ti);
						if(!IsOverBlockingTime(pMatchInfo->MatchedResult.UserID, ti))
						{
							pMatchInfo->MatchedResult.Result = RESULT_DUPLICATED_AUTHENTICATION; //이중인증
						}
					}

					if(pMatchInfo->IsMealMode) 
					{
						long nResult = m_rMain.IsValidMeal(pMatchInfo->MatchedResult.UserID, NULL, NULL, &pMatchInfo->nMealType, pMatchInfo->MatchedResult.Result);
						pMatchInfo->MatchedResult.Result = nResult;
					}
					
					SendResult(pMatchInfo);
					
					pMatchInfo->bProgress = PROCESS_FINISHED;

#ifdef _DYNAMIC_MATCHING
					UCBioAPI_ClearFastSearchDB(m_rMain.m_hUCBioAPI);
#endif
				}
			} while(pMatchInfo = m_rMain.GetNextVerifyObject());


			ResetEvent(m_rMain.m_hAuthEvent);
		}
	}
}

void CAuthThread::VerfiyMatch(MATCH_INFO* pMatchInfo)
{
	UCBioAPI_FIR_HANDLE	hTemplateFIR = NULL;

	// Sample data to FIR
	long templateSize;
	if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE400;
	else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE500;
	else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE600;
	else templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE400; // 기본 UNION Type (400)
	
	UCBioAPI_RETURN err =UCBioAPI_TemplateToFIR(
		m_rMain.m_hUCBioAPI,
		pMatchInfo->AuthData,
		templateSize, // 400
		templateSize, // UCBioAPI_TEMPLATE_TYPE_SIZE400,
		UCBioAPI_FIR_PURPOSE_VERIFY,
		&hTemplateFIR);

	if(err == UCBioAPIERROR_NONE)
	{
	
		VERIFY_INFO vi; memset(&vi, 0, sizeof(VERIFY_INFO));
		vi.UserID = pMatchInfo->UserID;
		::SendMessage(m_rMain.m_hWnd, WM_THREAD_REQUEST, (WPARAM)&vi, (LPARAM)TM_VERIFYINFO);

		if(RSP_OK == vi.dwError)
		{
			UCBioAPI_INPUT_FIR	capFIR;
			capFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
			capFIR.InputFIR.FIRinBSP = &hTemplateFIR;

			UCBioAPI_FIR_TEXTENCODE tFIR;
			tFIR.IsWideChar = vi.IsWideChar;
			tFIR.TextFIR = (UCBioAPI_CHAR_PTR)vi.TextFIR;

			UCBioAPI_INPUT_FIR	inFIR;
			inFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
			inFIR.InputFIR.TextFIR = &tFIR;

			DWORD startTm = GetTickCount();
			UCBioAPI_UINT32 nTemplateCount = 0;
			BOOL bRET = UCBioAPI_FALSE;

#ifdef _MULTI_FASTSEARCH 
			// 중요. 2019-09-09 이재우 수정. _MULTI_FASTSEARCH define 제거
			// 협박지문 체크를 위해 UCBioAPI_IdentifyFIRFromFastSearchDB로부터 fpInfo의 FingerID를 획득하도록 하였으나
			// NSearch 적용되면서 UCBioAPI_ClearFastSearchDB 시 NSearch 메로리 DB 삭제되는 증상 발생하여 VerifyMatch를 사용해야 함.
			err = AddFIRToFastSearchEngine(m_rMain.m_hUCBioAPIForVerify, &inFIR, pMatchInfo->UserID, NULL);
			if(err == UCBioAPIERROR_NONE)
			{
				UCBioAPI_FASTSEARCH_FP_INFO	fpInfo;
				err = UCBioAPI_IdentifyFIRFromFastSearchDB(m_rMain.m_hUCBioAPIForVerify, &capFIR, pMatchInfo->SecuLevel.verify, &fpInfo, NULL);
				if(err == UCBioAPIERROR_NONE) // 인증 성공
				{
					//pMatchInfo->MatchedResult.Result = ERR_NONE;
					pMatchInfo->MatchedResult.FingerID = fpInfo.FingerID;
					//pMatchInfo->MatchedResult.FingerNumber = fpInfo.SampleNumber;
					bRET = UCBioAPI_TRUE;
				}
				else
				{
					//pMatchInfo->MatchedResult.Result = ERR_MATCHING;
					bRET = UCBioAPI_FALSE;
				}
			}
			UCBioAPI_ClearFastSearchDB(m_rMain.m_hUCBioAPIForVerify);
#else
			// 중요. 2019-09-09 이재우 수정.
			// 협박지문에서 사용할 FingerID를 얻기위해 등록 지문DB를 Export하여 하나씩 비교하도록 수정함
			UCBioAPI_EXPORT_DATA Export; memset(&Export, 0, sizeof(Export));

			int type = UCBioAPI_TEMPLATE_TYPE_SIZE400;
			if (theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) // UNION type (400)
				type = UCBioAPI_TEMPLATE_TYPE_SIZE400;
			else if (theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
				type = UCBioAPI_TEMPLATE_TYPE_SIZE500;
			else if (theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
				type = UCBioAPI_TEMPLATE_TYPE_SIZE600;
			else  // 기본 UNION Type
				type = UCBioAPI_TEMPLATE_TYPE_SIZE400;

			err = UCBioAPI_FIRToTemplate(m_rMain.m_hUCBioAPI, &inFIR, &Export, type);
			if (err == UCBioAPIERROR_NONE)
			{
				BYTE bTemplate[2400]; memset(bTemplate, 0, sizeof(bTemplate));
				for (int i = 0; i < Export.FingerNum; i++)
				{
					int pos = 0;
					for (int j = 0; j < Export.SamplesPerFinger; j++)
					{
						memcpy(&bTemplate[pos], Export.FingerInfo[i].TemplateInfo[j].Data, Export.FingerInfo[i].TemplateInfo[j].Length);
						pos += Export.FingerInfo[i].TemplateInfo[j].Length;
					}

					UCBioAPI_FIR_HANDLE hNewFIR;
					err = UCBioAPI_TemplateToFIREx(
						m_rMain.m_hUCBioAPI,
						bTemplate,
						pos, // 400
						type, // UCBioAPI_TEMPLATE_TYPE_SIZE400,
						type,
						UCBioAPI_FIR_PURPOSE_ENROLL,
						&hNewFIR);

					if (err == UCBioAPIERROR_NONE)
					{
						UCBioAPI_INPUT_FIR	inNewFIR;
						inNewFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
						inNewFIR.InputFIR.FIRinBSP = &hNewFIR;

						err = UCBioAPI_VerifyMatch(m_rMain.m_hUCBioAPI, &capFIR, &inNewFIR, &bRET, NULL);
						if (bRET)
						{
							pMatchInfo->MatchedResult.FingerID = Export.FingerInfo[i].FingerID;
							UCBioAPI_FreeFIRHandle(hNewFIR);
							break;
						}
						UCBioAPI_FreeFIRHandle(hNewFIR);
					}
				}
				UCBioAPI_FreeExportData(&Export);
			}

			
#endif
			DWORD endTm = GetTickCount();
			DWORD mSecond = endTm - startTm;
			pMatchInfo->MatchedResult.MatchedTime = mSecond; // 실제 인증 시간
			pMatchInfo->MatchedResult.TemplateCount = 1;

			if(bRET)
			{
				// 인증 성공
				pMatchInfo->MatchedResult.Result = RESULT_AUTHORIZED;
			}
			else
			{
				// 인증 실패
				pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
			}

			UCBioAPI_FreeFIRHandle(hTemplateFIR);

			CString strMsg;
			strMsg.Format("[VerfiyMatch] MatchedTime:%d, Result:%d, UserID:%d", mSecond, pMatchInfo->MatchedResult.Result, pMatchInfo->UserID);
			message_output(strMsg); //by cider
		}
		else
		{
			//pMatchInfo->MatchedResult.Result = RESULT_INVALID_USER;
			pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
		}
	}
}

void CAuthThread::IdentifyMatch(MATCH_INFO* pMatchInfo)
{
// 	CString strMsg;
// 	strMsg.Format("###Start => UserID:[%d], Tid:[%d]", pMatchInfo->UserID, pMatchInfo->TerminalID);
// 	message_output(strMsg);

	UCBioAPI_FASTSEARCH_FP_INFO	fpInfo;
	UCBioAPI_FIR_HANDLE	hTemplateFIR = NULL;

	// Sample data to FIR
	long templateSize;
	if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE400;
	else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE500;
	else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE600;
	else templateSize = UCBioAPI_TEMPLATE_TYPE_SIZE400; // 기본 UNION Type (400)

	UCBioAPI_RETURN err =UCBioAPI_TemplateToFIR(
		m_rMain.m_hUCBioAPI,
		pMatchInfo->AuthData,
		pMatchInfo->AuthDataLength,
		templateSize, // UCBioAPI_TEMPLATE_TYPE_SIZE400,
		UCBioAPI_FIR_PURPOSE_IDENTIFY,
		&hTemplateFIR);

	if(UCBioAPIERROR_NONE == err)
	{
		UCBioAPI_INPUT_FIR	capFIR;
		capFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
		capFIR.InputFIR.FIRinBSP = &hTemplateFIR;

#ifdef _DYNAMIC_MATCHING
		m_rMain.MakeFastSearchDB(pMatchInfo);
#endif
		DWORD startTm = GetTickCount();
		UCBioAPI_UINT32 nTemplateCount = 0;

		UCBioAPI_GetFpCountFromFastSearchDB(m_rMain.m_hUCBioAPI, &nTemplateCount);
		err = UCBioAPI_IdentifyFIRFromFastSearchDB(m_rMain.m_hUCBioAPI, &capFIR, pMatchInfo->SecuLevel.identify, &fpInfo, NULL);

		DWORD endTm = GetTickCount();
		DWORD mSecond = endTm - startTm;

		pMatchInfo->MatchedResult.MatchedTime = mSecond; // 실제 인증 시간
		pMatchInfo->MatchedResult.TemplateCount = nTemplateCount ? nTemplateCount/2 : nTemplateCount;

		CString strTime;
		strTime.Format("인증속도:%d\n", mSecond);
		TRACE0(strTime);
		if(err == UCBioAPIERROR_NONE) // 인증 성공
		{
			pMatchInfo->MatchedResult.Result = RESULT_AUTHORIZED;
			// 사용자 정보 찿기
			USER_DATA* pUserData = (USER_DATA*)m_rMain.FindUserWithUID(fpInfo.ID);
			if(pUserData)
			{
				pMatchInfo->MatchedResult.UserID = pUserData->UserInfo.UserID;
				memcpy(pMatchInfo->MatchedResult.Name, pUserData->UserInfo.Name, SIZE_NAME);
				memcpy(&pMatchInfo->Property, &pUserData->UserInfo.Property, sizeof(USER_PROPERTY));
				memcpy(&pMatchInfo->PropertyEx, &pUserData->UserInfo.PropertyEx, sizeof(USER_PROPERTY_EX));	//2015.11.10 확장된 인증수단 정보도 전송함.
				pMatchInfo->MatchedResult.FingerID = fpInfo.FingerID; // 협박지문 체크를 위해서 추가. 2015.1.7 이재우
			}
		}
		else
		{
			pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
			pMatchInfo->MatchedResult.UserID = -1;
		}

		UCBioAPI_FreeFIRHandle(hTemplateFIR);

		CString strMsg;
		strMsg.Format("[IdentifyMatch] TemplateCount:%d, MatchedTime:%d, Result:%d, UserID:%d", nTemplateCount, mSecond, pMatchInfo->MatchedResult.Result, pMatchInfo->MatchedResult.UserID);
		message_output(strMsg); //by cider
	}

// 	strMsg.Format("###End => UserID:[%d], Name:[%s], MathingTime:[%d]", pMatchInfo->MatchedResult.UserID,  pMatchInfo->MatchedResult.Name, pMatchInfo->MatchedResult.MatchedTime);
// 	message_output(strMsg);
}

void CAuthThread::SendResult(MATCH_INFO* pMatchInfo)
{
	PACKET_HEADER ph;

	memset(&ph, 0, sizeof(PACKET_HEADER));

	TIME_INFO ti; memset(&ti, 0, sizeof(TIME_INFO));
	m_rMain.GetNativeTime(pMatchInfo->TerminalID, &ti);
	
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_SERVER_AUTH;
	ph.ClientID = pMatchInfo->CID; // 단말기에서 보낸 고유 번호 다시 보내기
	ph.TerminalID = pMatchInfo->TerminalID;	
	ph.Param1 = pMatchInfo->MatchedResult.UserID;
	ph.Param3[0] = pMatchInfo->bMode;
	ph.Param3[1] = pMatchInfo->bMatchingType;
	ph.Param3[2] = pMatchInfo->MatchedResult.Result;

	//ph.Param3[3] |= pMatchInfo->SecuLevel.identify >> 4;
	//ph.Param3[3] |= pMatchInfo->SecuLevel.verify & 15;
	ph.Param3[3] = pMatchInfo->DoorBitMask; // 2016.02.16 이재우
	ph.Param3[4] = 0x00; // Visitor 여부
	ph.Param3[5] |= 0;//ppUserData->cnum << 4;
	ph.Param3[5] |= 0;//ppUserData->fnum & 15;
	ph.Param3[6] = ConvertUserPropertyToAuthValue(pMatchInfo->Property); // 1:N 서버 인증 시 인증 수단 조합을 위해
	ph.Param3[7] = ConvertUserPropertyExToAuthValue(pMatchInfo->PropertyEx);
	ChangeErrorCodeLongToChar(ChangeCodeResultToError(pMatchInfo->MatchedResult.Result), ph.ErrorCode);
	ph.ExtraDataLen = sizeof(TIME_INFO);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); 
	ph.ExtraCheckSum = 0;
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&ti, ph.ExtraDataLen);

	CTerminalSocket* pSocket = (CTerminalSocket*) pMatchInfo->pTerminalSocket;
	//if(pSocket != NULL && pMatchInfo->TerminalID == pSocket->m_TerminalInfo.TerminalID && pSocket->m_RemoveFlag == 0)
	if(pSocket != NULL && pMatchInfo->TerminalID == pSocket->m_TerminalInfo.TerminalID)
	{
		m_rMain.m_pTerminalPool->SendPacketToTerminal(pSocket, ph, (BYTE*)&ti);
	}

#if 1	//황덕하(20160408): 서버얼굴인증	
	if(theApp.m_bDebugMessage)
	{
// 		long tick;
// 		tick = GetTickCount();
// 		message_output("[[[[[[[[[[[[[[[[[   Face Server Auth end ]]]]]]]]]]]]]]]]]", tick);
		char sUidMsg[32]={0,};
		sprintf(sUidMsg, "Send to Terminal, UID:%d", ph.Param1);
		message_output(ph.TerminalID, sUidMsg);
	}
#endif
/*
	if(pMatchInfo->Property.operation == 1 && pMatchInfo->Property.card == 1 && pMatchInfo->Property.password == 1 && pMatchInfo->Property.finger == 1)
	{
		if(pMatchInfo->bMatchingType == MATCHING_TYPE_FP_1_TO_1)
			::SendMessage(m_rMain.m_hWnd, WM_THREAD_REQUEST, (WPARAM)pMatchInfo, (LPARAM)TM_SAVEACCESSLOG);
		else if(pMatchInfo->bMatchingType == MATCHING_TYPE_PASSWORD && pMatchInfo->MatchedResult.Result != RESULT_AUTHORIZED)
			::SendMessage(m_rMain.m_hWnd, WM_THREAD_REQUEST, (WPARAM)pMatchInfo, (LPARAM)TM_SAVEACCESSLOG);
	}
	else
*/
	{
		::SendMessage(m_rMain.m_hWnd, WM_THREAD_REQUEST, (WPARAM)pMatchInfo, (LPARAM)TM_SAVEACCESSLOG);
	}
	
}

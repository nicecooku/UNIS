// WorkerThread.cpp: implementation of the CWorkerThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "acserver.h"
#include "MainFrame.h"
#include "WorkerThread.h"
#include "../../Inc/WSEAPI.h"
#include "Util.h"
#include "TerminalSocket.h"
#include "ClientSocket.h"
#include "CmdDownThread.h"
#include "../../Inc/DDNS.h"
#include "DDNSSocket.h"
#include "../Common/UCSocketClient/UCSocketClientType.h"

CWorkerThread::CWorkerThread(CMainFrame& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	m_nLogCount = 0;
	m_nLastTick = 0;
	IsDDNS = 0;
	UpdateTerm = 0;
	Start();
}

CWorkerThread::~CWorkerThread()
{
	m_br = FALSE;
	SetEvent(m_rMain.m_hWorkerEvents[0]);
	WaitForTermination();
}

void CWorkerThread::Run()
{
	int ret;

	while(m_br)
	{
		ret = WaitForMultipleObjects(MAX_EVENT_OBJ, m_rMain.m_hWorkerEvents, FALSE, 3000);

		if(WAIT_TIMEOUT == ret || WAIT_FAILED == ret || WAIT_ABANDONED == ret)
		{
//			message_output("CWorkerThread timeout");
#ifdef _CMD_PROCESS
			SetEvent(m_rMain.m_hWorkerEvents[EVENT_OBJ_CHANGED_INFO]); // 한가할때만 처리함 ---> UNIS_CmdProcess에서 처리함.
#endif

#ifdef _DDNS
			int curTick = GetTickCount();
			int nTick = curTick - m_nLastTick;
			int min = (nTick / 1000) / 60;
			if(min >= UpdateTerm || m_nLastTick == 0)
			{
				SetEvent(m_rMain.m_hWorkerEvents[EVENT_OBJ_DDNS_UPDATE]);
				m_nLastTick = curTick;
			}
#endif

			continue;
		}
		else
		{
			switch(ret)
			{
			case EVENT_OBJ_LOGUPLOAD:		// Log upload
				CheckLogUploads();
				break;
			case EVENT_OBJ_CHANGED_INFO:	// Check Changed Info
			{
				CheckChangedInfo(m_rMain);

// #ifdef _DDNS
// 				int curTick = GetTickCount();
// 				int nTick = curTick - m_nLastTick;
// 				int min = (nTick / 1000) / 60;
// 				if(min >= UpdateTerm || m_nLastTick == 0)
// 				{
// 					SetEvent(m_rMain.m_hWorkerEvents[EVENT_OBJ_DDNS_UPDATE]);
// 					m_nLastTick = curTick;
// 				}
// #endif
				break;
			}
			case EVENT_OBJ_DDNS_UPDATE:
#ifdef _DDNS
				if(m_rMain.m_bDDNS == TRUE) DynamicUpdate();
#endif
				break;
			/*	
			case EVENT_OBJ_NVR_START:
			{
				char szPath[MAX_PATH+1];
				sprintf(szPath, "%snvc.ini", theApp.m_szInstallDir);
				m_rMain.m_NvrApi.Stop();
				m_rMain.m_NvrApi.Run(szPath, RUN_RECORD|RUN_TRANSMIT);
				break;
			}
			*/
			default:
				break;
			}
			ResetEvent(m_rMain.m_hWorkerEvents[ret]);
		}
	}
}

void CWorkerThread::CheckLogUploads(void)
{
	LOGDATA_REQUEST*	pLogReq;
	int					ret;

	do 
	{
		pLogReq = m_rMain.GetNextLogReqObject();

		if(pLogReq)
		{
			// 수동 업로드중인지 검사하여 그런 경우 작업이 완료 될때까지 기다린다.
			if(m_rMain.m_dwManualUpload > 0)
			{
				// 수동 업로드중...
				if(m_rMain.m_dwLogCount > m_nLogCount)
				{
					// 수동 로그를 받고 있다.
					m_nLogCount = m_rMain.m_dwLogCount;
				}
				else
				{
					// 수동 로그 받기 완료 및 실패
					m_rMain.m_dwLogCount = 0;
					m_nLogCount = 0;
					m_rMain.m_dwManualUpload = 0;
				}
			}

			if(pLogReq->bProgress == 1)
			{
				pLogReq->bProgress = 2;
				m_rMain.SendPacketGetLogCount(pLogReq->hSocket, pLogReq->TerminalID);
			}
			
			do 
			{
				// 로그 업드 완료까지 대기한다.
				ret = WaitForSingleObject(m_rMain.m_hLogWaitEvent, 3000);

				if(ret == WAIT_TIMEOUT)
				{
					if(m_rMain.m_dwManualUpload > 0)
					{
						// 수동 업로드로 작업 취소됨.
						pLogReq->dwLogCount = 0;
						pLogReq->bProgress = 0;
						break;
					}

					if(m_rMain.m_dwLogCount > pLogReq->dwLogCount)
					{
						// 로그를 받고 있다.
						pLogReq->dwLogCount = m_rMain.m_dwLogCount;
					}
					else
					{
						// 로그 받기 실패
						pLogReq->bProgress = 4; // 취소 처리
						m_rMain.m_dwLogCount = 0;
						pLogReq->dwLogCount = 0;
						break;
					}
				}
				else if(ret == WAIT_OBJECT_0)
				{
					pLogReq->bProgress = 3;
					pLogReq->dwLogCount = 0;
					m_rMain.m_dwLogCount = 0;
				}

				ResetEvent(m_rMain.m_hLogWaitEvent);
			} 
			while(ret);
		}			
	} while(pLogReq);

}

void CWorkerThread::CheckChangedInfo(CMainFrame& m_rMain)
{
	if(theApp.udbWorker.fStateDB != true) return;

	long	len;
	CPtrList InfoList;

	CHANGED_INFO ChangedInfo; memset(&ChangedInfo, 0, sizeof(ChangedInfo));

	CString strQ;
	strQ.Format("ORDER BY C_CreateTime");

	
	BYTE retVal = theApp.udbWorker.dbFetchRead("tChangedInfo", 6, strQ,
		"C_CreateTime", COL_CHAR, ChangedInfo.CreateTime, sizeof(ChangedInfo.CreateTime), &len,
		"L_Target", COL_LONG, &ChangedInfo.Target, sizeof(LONG), &len,
		"L_Procedure", COL_LONG, &ChangedInfo.Procedure, sizeof(LONG), &len,
		"L_TargetID", COL_LONG, &ChangedInfo.TargetID, sizeof(LONG), &len,
		"C_TargetCode", COL_CHAR, ChangedInfo.AccessGroup, sizeof(ChangedInfo.AccessGroup), &len, //20150820: hwang
		"L_ClientID", COL_LONG, &ChangedInfo.ClientID, sizeof(LONG), &len);	// 20160405: 이재우

	while(retVal == RSP_OK)
	{
		retVal = theApp.udbWorker.dbFetchGet();
		if(retVal == RSP_OK) 
		{
			CHANGED_INFO* pChangedInfo = new CHANGED_INFO;
			memset(pChangedInfo, 0, sizeof(CHANGED_INFO));
			memcpy(pChangedInfo, &ChangedInfo, sizeof(CHANGED_INFO));
			InfoList.AddTail(pChangedInfo);
			//Sleep(200);
		}
		else if(retVal == RSP_ERROR)
		{			
			message_output("[R:tChangedInfo] Fail to get tChangedInfo. change index point!!!");
		}
	}
	if(retVal == RSP_ERROR)
	{		
		message_output("[R:tChangedInfo] Fail to get tChangedInfo.!!!");
	}

	theApp.udbWorker.dbFetchEnd();

	POSITION	pos1 = NULL, pos2 = NULL; 
	for(pos1 = InfoList.GetHeadPosition(); pos1 != NULL && !InfoList.IsEmpty();)
	{
		CHANGED_INFO* pChangedInfo = (CHANGED_INFO *)InfoList.GetAt(pos1);
		if(pChangedInfo)
		{

			switch(pChangedInfo->Target)
			{
				case 0: // Configration Info Changed
					m_rMain.GetServerConfig();
					BroadcastClientModify(m_rMain, JOB_CLASS_CONFIG, pChangedInfo->Procedure, (long)0, 0, 0, ChangedInfo.ClientID);
					
					if(theApp.m_bDebugMessage)
						message_output("Configration Info Changed");

					break;
				case 1: // Terminal Info Changed.
					m_rMain.ChangeTerminalInfo(pChangedInfo->Procedure, pChangedInfo->TargetID);
					InsertAutoDownList(JOB_CLASS_TERMINAL, pChangedInfo->Procedure, pChangedInfo->TargetID, NONE_DEFINED, NONE_DEFINED);
					BroadcastClientModify(m_rMain, JOB_CLASS_TERMINAL, pChangedInfo->Procedure, pChangedInfo->TargetID, 0, 0, ChangedInfo.ClientID);
					
					if(theApp.m_bDebugMessage)
						message_output("Terminal Info Changed");

					break;
				case 2: // Empolye Info Changed
					m_rMain.ChangeUserInfo(pChangedInfo->Procedure, pChangedInfo->TargetID, NULL, NULL);
					
					if(theApp.m_bDebugMessage)
						message_output("Empolye Info Changed");

					//hwang: 20150820: 출입그룹 체크
					if(strlen(pChangedInfo->AccessGroup) < 4)
					{
						strcpy(pChangedInfo->AccessGroup, NONE_DEFINED);
					}
					//~hwang
					
					InsertAutoDownList(JOB_CLASS_EMPLOYE, pChangedInfo->Procedure, pChangedInfo->TargetID, pChangedInfo->AccessGroup, NONE_DEFINED);	//hwang: 20150820 기존 출입그룹 미지정을 지정으로 변경
					BroadcastClientModify(m_rMain, JOB_CLASS_EMPLOYE, pChangedInfo->Procedure, pChangedInfo->TargetID, 0, 0, ChangedInfo.ClientID);
					break;
				case 3: // Visitor Info Changed
					m_rMain.ChangeUserInfo(pChangedInfo->Procedure, pChangedInfo->TargetID, NULL, NULL);
					// 방문객은 자동 다운로드 없음
					BroadcastClientModify(m_rMain, JOB_CLASS_VISITOR, pChangedInfo->Procedure, pChangedInfo->TargetID, 0, 0, ChangedInfo.ClientID);
					
					if(theApp.m_bDebugMessage)
						message_output("ChangeUserInfo");

					break;
				case 4: // Branch Info Changed
					break;

				case 20: // AccessGroup Changed
					m_rMain.AllocAccessCtrl(); // 출입권한 정보 변경시 전체 다시 로드 한다.
					// 변경사항 단말기에 반영하기위해 tAutoDown에 반영시킴
					InsertAutoDownList(JOB_CLASS_ACCESS, pChangedInfo->Procedure, pChangedInfo->TargetID, pChangedInfo->AccessGroup, NONE_DEFINED);
					// 변경사항 Client에 Broadcasting함
					BroadcastClientModify(m_rMain, JOB_CLASS_ACCESS, pChangedInfo->Procedure, pChangedInfo->TargetID, 0, 0, ChangedInfo.ClientID);
					break;
			}

			strQ.Format("where C_CreateTime='%s' and L_Target=%d and L_Procedure=%d and L_TargetID=%d", 
				pChangedInfo->CreateTime, pChangedInfo->Target, pChangedInfo->Procedure, pChangedInfo->TargetID);
			retVal = theApp.udbWorker.dbRecordDelete("tChangedInfo", strQ);
			pos2 = pos1;
			InfoList.GetNext(pos2);
			InfoList.RemoveAt(pos1);
			SAFE_DELETE(pChangedInfo);
			pos1 = pos2;
			continue;
		}
		InfoList.GetNext(pos1);
	}
	InfoList.RemoveAll();
}

void CWorkerThread::DynamicUpdate()
{
	
	DWORD dwLen;

	char buf[1024]={0,};
	BYTE retVal = theApp.udbMain.dbRecordRead("tConfig", 4, "",
		"L_DDNS", COL_LONG, &IsDDNS, sizeof LONG, &dwLen,
		"C_HostName", COL_VCHAR, HostName, sizeof HostName, &dwLen,
		"C_ContractNo", COL_VCHAR, ContractNo, sizeof ContractNo, &dwLen,
		"L_UpdateTerm", COL_LONG, &UpdateTerm, sizeof LONG, &dwLen);

	if(retVal != RSP_OK) return;
	
	if(IsDDNS == FALSE) return;
	if(UpdateTerm == 0) return;

	DDNS_PACKET_HEADER ph; memset(&ph, 0, sizeof(DDNS_PACKET_HEADER));	
	DDNS_DYNAMIC_UPDATE_REQ ureq; memset(&ureq, 0, sizeof(DDNS_DYNAMIC_UPDATE_REQ));

	sprintf((char*)ureq.HostName, "%s", HostName);
	ureq.AdFamily = AF_INET;
	struct sockaddr_in addr;
	_inet_pton(AF_INET, theApp.systemAddr, (void*)&addr);
	memcpy((char*)ureq.LocalIP, &addr.sin_addr, sizeof(addr.sin_addr));
	//memcpy((char*)ureq.LocalIP, theApp.systemAddr, 4);
	//StrToHex((BYTE*)theApp.systemMac, ureq.MacAddr, 12);
	memcpy(ureq.MacAddr, theApp.systemMac, 6);

	if(strlen(ContractNo) == 0) sprintf(ContractNo, "000000000000");
	memcpy(ureq.ContractNo, ContractNo, SIZE_CONTRACTNO);
	ureq.Port[0] = theApp.m_sc.TerminalPort;

	ph.Start = START_MARK;
	ph.Command = 0xD1;
	ph.Param[0] = 0x01; //Request
	ph.ExtraLen = sizeof(DDNS_DYNAMIC_UPDATE_REQ);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&ureq, ph.ExtraLen);

	memcpy(buf, &ph, sizeof(DDNS_PACKET_HEADER));
	memcpy(&buf[sizeof(DDNS_PACKET_HEADER)], &ureq, sizeof(DDNS_DYNAMIC_UPDATE_REQ));

	char DDNSIP[16]={0,};
	//struct sockaddr_in addr;
	memset(DDNSIP, 0, sizeof(DDNSIP));

	hostent *hent = gethostbyname("ddns.unioncomm.co.kr");
	if(hent != NULL)
	{
		memcpy(DDNSIP, *hent->h_addr_list, hent->h_length);
		//inet_pton(AF_INET, m_strDDNSIP, (void*)&addr);
		addr.sin_family = AF_INET;
		memcpy(&addr.sin_addr, DDNSIP, sizeof(addr.sin_addr));
		addr.sin_port = htons(9980);
		m_rMain.m_pDDNSSock->SendTo(buf, sizeof(DDNS_PACKET_HEADER)+ph.ExtraLen, (sockaddr*)&addr, sizeof(addr));
	}
}
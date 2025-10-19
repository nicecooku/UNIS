// CmdDownThread.cpp: implementation of the CCmdDownThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "CmdProcess.h"
#include "MainFrame.h"
#include "CmdDownThread.h"
#include "../../Inc/WSEAPI.h"
#include "Util.h"
#include "User.h"
#include "Terminal.h"
#include "TerminalSocketPool.h"
#include "TerminalSocket.h"
//#include "ClientSocket.h"



#include "../Common/UCSocketClient/UCSocketClientType.h"


HANDLE	g_hWaitEvent;
//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CCmdDownThread::CCmdDownThread(CMainFrame& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	nProcessCount = 0;
	g_hWaitEvent = CreateEvent(NULL, TRUE, FALSE, NULL);

	Start();
}

CCmdDownThread::~CCmdDownThread()
{
	m_br = FALSE;
	CloseHandle(g_hWaitEvent);
}

void CCmdDownThread::Run()
{
	Sleep(5000); // tAutoDown 테이블 생성 시간 확보
	int nDelay = 500;
	bool bProcess = false;
	// tAutoDown에 장애 발생시 1분마다 처리함(단 tCommandDown은 0.5초마다 처리함)
	while(m_br)
	{
		if (theApp.m_bLogon == TRUE  && theApp.m_bSend == TRUE)
		{			
			// 이벤트 없이 0.5초마다 계속 체크함(tCommandDown 테이블 감시) * 단말기 갯수가 많아지면 시간 조절필요
			bProcess = m_rMain.m_pTerminalPool->ProcessCommandDown();
			if (bProcess == false) nDelay = 60000;
			else nDelay = 500;
		}
		
		// 2016.03.16 이재우 : 속도 개선 처리위해 Sleep 대신 Event로 구현함.
		int ret = WaitForSingleObject(g_hWaitEvent, nDelay);

#ifdef _USE_MEMDB
		if(ret == WAIT_OBJECT_0) Sleep(100); // Sleep 안하면 가끔 DB Sync 에러 발생.
#endif
		ResetEvent(g_hWaitEvent);
		//Sleep(500); // 0.5초마다 체크함
	}
	
	message_output("Command Down Thread finished.!!!");

}

///////////////////

CCmdMakeThread::CCmdMakeThread(CMainFrame& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	nProcessCount = 0;
//	g_hWaitEvent = CreateEvent(NULL, TRUE, FALSE, NULL);
	
	Start();
}

CCmdMakeThread::~CCmdMakeThread()
{
	m_br = FALSE;
//	CloseHandle(g_hWaitEvent);
}

void CCmdMakeThread::Run()
{
	Sleep(5000); // tAutoDown 테이블 생성 시간 확보
	
	// tAutoDown에 장애 발생시 1분마다 처리함(단 tCommandDown은 0.5초마다 처리함)
	while(m_br)
	{
		if(theApp.m_bLogon == TRUE && theApp.m_bSend == TRUE)
		{			
			nProcessCount--;
			
			if(nProcessCount <= 0) // 처리진행
			{
				// 자동 다운로드 내용 체크하여 다운로드 전문 생성해둠(tAutoDown테이블 감시)
				if (ProcessAutoDown(m_rMain))
					nProcessCount = 1; 
				else
					nProcessCount = 60; // false 면 60초후 처리  대전 
			}

		}

		Sleep(1000); // 1초마다 체크함
	}
	
	message_output("Command Down Thread finished.!!!");
	
}

bool OverCountMaxCommandDown()
{
	if(theApp.nMaxCmdDown == 0) return false; // Check 안함
	if(!theApp.udbMain.fStateDB) return true; // 초과로 추정

	long	nCmdCount = 0; long dwLen;
	CString strq;
	strq.Format("where L_RetryCount < 1");	// RetryCount 때문에 MAXCommanddown 에 걸리는 문제 by cider

	BYTE retVal = theApp.udbMain.dbRecordRead("tCommandDown", 1, strq,
					"COUNT(1)", COL_LONG, &nCmdCount, sizeof(nCmdCount), &dwLen);
	if(retVal == RSP_OK)
	{
		if(nCmdCount > theApp.nMaxCmdDown)
		{
			if(theApp.nAlterMax == 0) message_output("Over count then MaxCommandDown.!!!", nCmdCount);
			theApp.nAlterMax = 1;
			return true;
		}
		else
		{
			theApp.nAlterMax = 0;
			return false;
		}
	}
	else
	{
		message_output(theApp.udbMain.ErrorString("[R:tCommandDown] Fail to get count for CommandDown.!!!"));			
		return true; // DB장애 ==> 초과로 추정
	}
	return true; //hwang:임시
}

bool CheckChangedInfo(CMainFrame& m_rMain)
{
	if(!theApp.udbMain.fStateDB) return false;
	
	long	len;
	CPtrList InfoList;
	
	CHANGED_INFO ChangedInfo; memset(&ChangedInfo, 0, sizeof(ChangedInfo));
	
	CString strQ;
	strQ.Format("ORDER BY C_CreateTime");
	
	BYTE retVal = theApp.udbMain.dbFetchRead("tChangedInfo", 6, strQ,
		"C_CreateTime", COL_CHAR, ChangedInfo.CreateTime, sizeof(ChangedInfo.CreateTime), &len,
		"L_Target", COL_LONG, &ChangedInfo.Target, sizeof(LONG), &len,
		"L_Procedure", COL_LONG, &ChangedInfo.Procedure, sizeof(LONG), &len,
		"L_TargetID", COL_LONG, &ChangedInfo.TargetID, sizeof(LONG), &len,
		"C_TargetCode", COL_CHAR, ChangedInfo.AccessGroup, sizeof(ChangedInfo.AccessGroup), &len, //20150820: hwang
		"L_ClientID", COL_LONG, &ChangedInfo.ClientID, sizeof(LONG), &len);	// 20160405: 이재우
	
	while(retVal == RSP_OK)
	{
		retVal = theApp.udbMain.dbFetchGet();
		if(retVal == RSP_OK) 
		{
			if(theApp.m_bDebugMessage)	message_output("[CheckChangedInfo()] Read OK tChangedInfo");

			CHANGED_INFO* pChangedInfo = new CHANGED_INFO;
			memset(pChangedInfo, 0, sizeof(CHANGED_INFO));
			memcpy(pChangedInfo, &ChangedInfo, sizeof(CHANGED_INFO));
			InfoList.AddTail(pChangedInfo);
			//Sleep(200);
		}
		else if(retVal == RSP_ERROR)
		{			
			message_output("[R:tChangedInfo] Fail to get tChangedInfo.!!!");
		}
	}
	if(retVal == RSP_ERROR)
	{		
		message_output("[R:tChangedInfo] Fail to get tChangedInfo.!!!");
	}

	theApp.udbMain.dbFetchEnd();
	
	// 처리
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
				break;
			case 1: // Terminal Info Changed.
				m_rMain.ChangeTerminalInfo(pChangedInfo->Procedure, pChangedInfo->TargetID);
				InsertAutoDownList(JOB_CLASS_TERMINAL, pChangedInfo->Procedure, pChangedInfo->TargetID, NONE_DEFINED, NONE_DEFINED);
				BroadcastClientModify(m_rMain, JOB_CLASS_TERMINAL, pChangedInfo->Procedure, pChangedInfo->TargetID, 0, 0, ChangedInfo.ClientID);
				break;
			case 2: // Empolye Info Changed
				m_rMain.ChangeUserInfo(pChangedInfo->Procedure, pChangedInfo->TargetID, NULL, NULL);
				//message_output("ChangeUserInfo");
				
				//hwang: 20150820: 출입그룹 체크
				if(strlen(pChangedInfo->AccessGroup) < 4)
				{
					strcpy(pChangedInfo->AccessGroup, NONE_DEFINED);
				}
				//~hwang
				
				InsertAutoDownList(JOB_CLASS_EMPLOYE, pChangedInfo->Procedure, pChangedInfo->TargetID, pChangedInfo->AccessGroup, NONE_DEFINED);	//hwang: 20150820 기존 출입그룹 미지정을 지정으로 변경
				//message_output("InsertAutoDownList");
				
				BroadcastClientModify(m_rMain, JOB_CLASS_EMPLOYE, pChangedInfo->Procedure, pChangedInfo->TargetID, 0, 0, ChangedInfo.ClientID);
				break;
			case 3: // Visitor Info Changed
				m_rMain.ChangeUserInfo(pChangedInfo->Procedure, pChangedInfo->TargetID, NULL, NULL);
				// 방문객은 자동 다운로드 없음
				BroadcastClientModify(m_rMain, JOB_CLASS_VISITOR, pChangedInfo->Procedure, pChangedInfo->TargetID, 0, 0, ChangedInfo.ClientID);
				break;
			case 4: // Branch Info Changed
				break;
			}
			
			strQ.Format("where C_CreateTime='%s' and L_Target=%d and L_Procedure=%d and L_TargetID=%d", 
				pChangedInfo->CreateTime, pChangedInfo->Target, pChangedInfo->Procedure, pChangedInfo->TargetID);
			retVal = theApp.udbMain.dbRecordDelete("tChangedInfo", strQ);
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

	return true;
}

bool ProcessAutoDown(CMainFrame& rMain)
{
	// return FALSE 인 경우 1분후 다시 진행함
	// RegTime은 생성시 현재시각으로 설정함 ==> 작업중 중단되었을 경우 재시작시 같은 날짜, Index 생길수 있음
	// CID는 모두 서버에서 COMMAND 재생산함으로 0으로 셋팅함(TerminalSocket에서 삭제가능함)
	if(!theApp.udbMain.fStateDB) return false;
//	if(!theApp.udbCmd.fStateDB) return false;
	if(OverCountMaxCommandDown())
	{
		return false;
	}

	//CString strQ;
	//strQ.Format("delete from tCommandDown where l_retrycount >= 1");
	//theApp.udbMain.dbExecuteQuery(strQ);

	//2015-12-11	황덕하
	if(!theApp.m_bConnect)	return false;	
	if(!theApp.m_bLogon)	return false;

	bool bResult = false;

	char	regTime[SIZE_DATETIME+1], accessGroup[SIZE_CODE4+1], officeCode[SIZE_VAR_CODE30+1];
	//long	index=-1, cid=-1, target=-1, process=-1, tid=-1, uid=-1, retryCount=0;
	long	dataCheck = 0;
	
	CPtrList InfoList;

	// 10분동안 10번 재시도함(자료 모두 생성될 시간확보)
	CString strQ, strColumn;
	long	len;

	if (theApp.udbMain.dbType == DB_ORACLE)
	{
		strQ.Format("where L_RetryCount < 1 and ROWNUM < 10 order by C_RegTime, L_index");
		strColumn.Format("C_RegTime");
	}
	else if (theApp.udbMain.dbType == DB_MYSQL)
	{
		strQ.Format("where L_RetryCount < 1 order by C_RegTime, L_index LIMIT 0, 10");
		strColumn.Format("C_RegTime");
	}
	else
	{
		strQ.Format("where L_RetryCount < 1 order by C_RegTime, L_index");
		strColumn.Format("top 10 C_RegTime");
	}

	AUTODOWN_INFO  AutoInfo; memset(&AutoInfo, 0, sizeof(AutoInfo));
	//================================================
	// 건수가 많으므로 건당 300건씩 처리 하도록 수정 
	// 180105 otk
	//================================================
	BYTE retVal = theApp.udbMain.dbFetchRead("tAutoDown", 11, strQ,
		strColumn, COL_CHAR, AutoInfo.RegTime, sizeof(AutoInfo.RegTime), &len,
		"L_CID", COL_LONG, &AutoInfo.CID, sizeof(AutoInfo.CID), &len,
		"L_Index", COL_LONG, &AutoInfo.Index, sizeof(AutoInfo.Index), &len,
		"L_Target", COL_LONG, &AutoInfo.Target, sizeof(AutoInfo.Target), &len,
		"L_Process", COL_LONG, &AutoInfo.Process, sizeof(AutoInfo.Process), &len,
		"L_TID", COL_LONG, &AutoInfo.TID, sizeof(AutoInfo.TID), &len,
		"L_UID", COL_LONG, &AutoInfo.UID, sizeof(AutoInfo.UID), &len,
		"C_AccessGroup", COL_CHAR, AutoInfo.AccessGroup, sizeof(AutoInfo.AccessGroup), &len,
		"C_OfficeCode", COL_VCHAR, AutoInfo.OfficeCode, sizeof(AutoInfo.OfficeCode), &len,
		"L_RetryCount", COL_LONG, &AutoInfo.RetryCount, sizeof(AutoInfo.RetryCount), &len,
		"L_DataCheck", COL_LONG, &dataCheck, sizeof(dataCheck), &len);

	while(retVal == RSP_OK)
	{
		retVal=	theApp.udbMain.dbFetchGet();
		if(retVal == RSP_OK)
		{					
			CString strCmd;
			strCmd.Format("(RegTime:%s, Index:%d, TID:%d, UID:%d)", AutoInfo.RegTime, AutoInfo.Index, AutoInfo.TID, AutoInfo.UID);
			/*if(theApp.m_bDebugMessage)*/ message_output("DB FetchRead tAutoDown.", strCmd, AutoInfo.Target, AutoInfo.Process);

			AUTODOWN_INFO* pAutoInfo = new AUTODOWN_INFO;
			memset(pAutoInfo, 0, sizeof(AUTODOWN_INFO));
			memcpy(pAutoInfo, &AutoInfo, sizeof(AUTODOWN_INFO));
			InfoList.AddTail(pAutoInfo);

			bResult = true;  //데이터 있음 2019.01.11
		}

	}
	theApp.udbMain.dbFetchEnd();

	if(retVal == RSP_ERROR)
	{		
		bResult = false;
		message_output(theApp.udbMain.ErrorString("[R:tAutoDown] Fail to get Auto_Down.!!!"));
		if(theApp.udbMain.IsNeedReconnect()) theApp.udbMain.fStateDB = false;

		return false;  // 대전 20181109
	}
	
	// 처리
	POSITION	pos1 = NULL, pos2 = NULL; 
	for(pos1 = InfoList.GetHeadPosition(); pos1 != NULL && !InfoList.IsEmpty();)
	{
		bResult = true;  // 대전
		AUTODOWN_INFO* pAutoInfo = (AUTODOWN_INFO *)InfoList.GetAt(pos1);
		if(pAutoInfo)
		{				
			CString strCmd;
			strCmd.Format("[RegTime:%s], [Index:%d], [TID:%d], [UID:%d]", pAutoInfo->RegTime, pAutoInfo->Index, pAutoInfo->TID, pAutoInfo->UID);			
			if(theApp.m_bDebugMessage) message_output("Try process tAutoDown.!!!", strCmd, pAutoInfo->Target, pAutoInfo->Process);

/*			if(pAutoInfo->Target == JOB_CLASS_TERMINAL) // 단말기
			{
				if(pAutoInfo->Process == JOB_PROC_INSERT) // 추가
				{
					CTerminalSocket* pTerminal = rMain.m_pTerminalPool->FindWithID(pAutoInfo->TID);
					if(pTerminal == NULL || pTerminal->m_ConnectionStatus != STATUS_LOGON)	
					{
						//Add by. hwang : 20151113	=> 단말기가 추가되었으나 연결이 안되었을 경우 지원하는 인증수단을 알수 없으므로 커맨드 다운 생성 안함.
					}
					else if(!rMain.m_pUser->CreateCommandForTerminal(rMain, pAutoInfo->TID, pAutoInfo->Process, pAutoInfo->AccessGroup, pAutoInfo->OfficeCode))
					{
						message_output("[JOB_CLASS_TERMINAL, JOB_PROC_INSERT] Fail to create tCommandDown.!!!", strCmd);
						bResult = false;
					}
				}
				else if(pAutoInfo->Process == JOB_PROC_MODIFY) // 변경 ==> 추가와 동일함
				{
					CTerminalSocket* pTerminal = rMain.m_pTerminalPool->FindWithID(pAutoInfo->TID);
					if(pTerminal == NULL || pTerminal->m_ConnectionStatus != STATUS_LOGON)	
					{
						//Add by. hwang : 20151113	=> 단말기가 추가되었으나 연결이 안되었을 경우 지원하는 인증수단을 알수 없으므로 커맨드 다운 생성 안함.
					}
					else if(!rMain.m_pUser->CreateCommandForTerminal(rMain, pAutoInfo->TID, pAutoInfo->Process, pAutoInfo->AccessGroup, pAutoInfo->OfficeCode))
					{
						message_output("[JOB_CLASS_TERMINAL, JOB_PROC_MODIFY] Fail to create tCommandDown.!!!", strCmd);
						bResult = false;
					}
				}
				else if(pAutoInfo->Process == JOB_PROC_DELETE) // 단말기 삭제 ==> 모든 커맨드 삭제함(더 이상 단말기 동기화 작업 안함)
				{
					DeleteAutoDownCommand(JOB_CLASS_TERMINAL, pAutoInfo->TID);
				}
				else if(pAutoInfo->Process == JOB_PROC_CLEAR) // 전체 사용자 삭제
				{
					ProcessCommandDeleteAllTerminalUser(rMain, pAutoInfo->TID);
				}
				else if(pAutoInfo->Process == JOB_PROC_DOWNLOAD) // 단말기 사용자 다운로드 요청(단말기 변경 + 최종전문 추가)
				{
				}
				else if(pAutoInfo->Process > 99) // 커스트 마이징
				{
				}
				else
				{
					bResult = false; // 일단 보관해서 뭐가 처리 안되는지 체크함
				}
			}
*/			if(pAutoInfo->Target == JOB_CLASS_EMPLOYE) // 사용자
			{
				if(pAutoInfo->Process == JOB_PROC_INSERT) // 추가
				{
					if(!rMain.m_pTerminal->CreateCommandForInsertUser(rMain, pAutoInfo->UID, pAutoInfo->Process, pAutoInfo->AccessGroup, pAutoInfo->OfficeCode))
					{
						//message_output("[JOB_CLASS_EMPLOYE, JOB_PROC_INSERT] Fail to create tCommandDown.!!!", strCmd);
						//bResult = false;
					}
				}
				else if(pAutoInfo->Process == JOB_PROC_MODIFY) // 변경==> 추가와 동일함
				{

					if(!rMain.m_pTerminal->CreateCommandForInsertUser(rMain, pAutoInfo->UID, pAutoInfo->Process, pAutoInfo->AccessGroup, pAutoInfo->OfficeCode))
					{
						//message_output("[JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY] Fail to create tCommandDown.!!!", strCmd);
						//bResult = false;
					}
				}
				else if(pAutoInfo->Process == JOB_PROC_DELETE) // 삭제
				{
					if (!rMain.m_pTerminal->CreateCommandForDeleteUser(rMain, pAutoInfo->UID, pAutoInfo->OfficeCode))
					{
						//message_output("[JOB_CLASS_EMPLOYE, JOB_PROC_DELETE] Fail to create tCommandDown.!!!", strCmd);
						//bResult = false;
					}
				}
				else if(pAutoInfo->Process > 99) // 커스트 마이징
				{
				}
				else
				{
					//bResult = false; // 일단 보관해서 뭐가 처리 안되는지 체크함
				}
			}
			else if(pAutoInfo->Target == JOB_CLASS_BLACKLIST) // 블랙리스트 다운로드
			{
				if(pAutoInfo->Process == JOB_PROC_INSERT) // 추가
				{
					if(!rMain.m_pTerminal->CreateCommandForInsertBlacklist(rMain, pAutoInfo->UID, pAutoInfo->Process)) // 모든 고정식 단말기에 추가
					{
						//message_output("[JOB_CLASS_BLACKLIST, JOB_PROC_INSERT] Fail to create tCommandDown.!!!", strCmd);
						//bResult = false;
					}
				}
				else if(pAutoInfo->Process == JOB_PROC_MODIFY) // 변경==> 추가와 동일함
				{
					if(!rMain.m_pTerminal->CreateCommandForInsertBlacklist(rMain, pAutoInfo->UID, pAutoInfo->Process)) // 모든 고정식 단말기에 추가
					{
						//message_output("[JOB_CLASS_BLACKLIST, JOB_PROC_MODIFY] Fail to create tCommandDown.!!!", strCmd);
						//bResult = false;
					}
				}
				else if(pAutoInfo->Process == JOB_PROC_DELETE) // 삭제
				{
					if(!rMain.m_pTerminal->CreateCommandForDeleteBlacklist(rMain, pAutoInfo->UID)) // 모든 고정식 단말기에서 삭제
					{
						//message_output("[JOB_CLASS_BLACKLIST, JOB_PROC_DELETE] Fail to create tCommandDown.!!!", strCmd);
						//bResult = false;
					}
				}
				else
				{
					//bResult = false; // 일단 보관해서 뭐가 처리 안되는지 체크함
				}
			}
			else
			{
				//bResult = false; // 일단 보관해서 뭐가 처리 안되는지 체크함
			}


			//pAutoInfo->RetryCount++;   // 2019.01.10  삭제처리함
			//if(bResult == true || pAutoInfo->RetryCount >= 5) // 데이타 삭제
			//{
				strQ.Format("DELETE FROM tAutoDown where C_RegTime = '%s' and L_CID = %d and L_Index = %d", 
					pAutoInfo->RegTime, pAutoInfo->CID, pAutoInfo->Index);
				byte retVal1 = theApp.udbMain.dbExecuteQuery(strQ);
				if(retVal1 != RSP_OK)
				{
					message_output(theApp.udbMain.ErrorString("[D:tAutoDown] Fail to delete.!!!"), strQ);			
				}
			//}
			//else // retryCount Update
			//{
			//	strQ.Format("UPDATE tAutoDown SET L_RetryCount = %d where C_RegTime = '%s' and L_CID = %d and L_Index = %d",
			//		pAutoInfo->RetryCount, pAutoInfo->RegTime, pAutoInfo->CID, pAutoInfo->Index);
			//	byte retVal1 = theApp.udbMain.dbExecuteQuery(strQ);
			//	if(retVal1 != RSP_OK)
			//	{
			//		message_output(theApp.udbMain.ErrorString("[U:tAutoDown] Fail to increase retry count.!!!"), strQ);			
			//	}
			//}			
		
			
	/*		pos2 = pos1;
			InfoList.GetNext(pos2);
			InfoList.RemoveAt(pos1);*/
			SAFE_DELETE(pAutoInfo);
	/*		pos1 = pos2;
			continue;*/
		}
		InfoList.GetNext(pos1);
	}
	InfoList.RemoveAll();

	//if(theApp.m_bDebugMessage)	message_output("ProcessAutoDown End");
	return bResult;
}

bool DeleteAutoDownCommand(UINT Target, long id)
{
	bool bResult = true;
	BYTE	retVal;
	CString strQ;

	if(Target == JOB_CLASS_TERMINAL)
	{
		strQ.Format(" where L_TID = %d", id);
		// tAutoDown Table 삭제
		retVal = theApp.udbMain.dbRecordDelete("tAutoDown", strQ);
		if(retVal != RSP_OK)
		{
			message_output(theApp.udbMain.ErrorString("[D:tAutoDown] Fail to remove auto down.!!!"));
			bResult = false;
		}
		// tCommandDown Table 삭제
		retVal = theApp.udbMain.dbRecordDelete("tCommandDown", strQ);
		if(retVal != RSP_OK)
		{
			message_output(theApp.udbMain.ErrorString("[D:tCommandDown] Fail to remove command down.!!!"));
			bResult = false;
		}
	}
	return bResult;
}

bool ProcessCommandDeleteAllTerminalUser(CMainFrame& rMain, long tid)
{
	bool bResult = true;

	// Packet Data 생성
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK; // START_MARK;
	ph.Command = CMD_SEND_USER3; //CMD_SEND_USER3;
	ph.ClientID = 0; // 서버에서 다운
	ph.TerminalID = tid; // 
	ph.Param1 = -1; // 전체 사용자 삭제
	ph.Param3[0] = 0x02; // User Delete
	memcpy(ph.ErrorCode, "0000", 4);
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph); // CheckSum 완성
	ph.ExtraCheckSum = 0;
		
	// Command Data 생성
	COMMAND_DOWN	cmdDown;
	BYTE	cmdData[SOCKET_BUFFSIZE]={0,};
	SYSTEMTIME st;
	GetLocalTime(&st);
	sprintf(cmdDown.regTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	cmdDown.cid = 0; // 서버에서 다운
	cmdDown.index = rMain.m_nCmdIndex++; if(rMain.m_nCmdIndex > 99999999) rMain.m_nCmdIndex = 0;
	cmdDown.tid = tid;
	cmdDown.uid = -1; // 전체 사용자 삭제
	cmdDown.cmd = 0x27;  // 사용자 다운로드
	cmdDown.dataType = 0; // Binarary Data
	cmdDown.retryCount = 0; // 처음
	cmdDown.dataLen = sizeof(PACKET_HEADER); // 데이타는 추후 완성해서 삽입
	memcpy(&cmdData[0], &ph, sizeof(PACKET_HEADER)); // Binarary Data 완성


	// tCommandDown 테이블에 레코드삽입
	BYTE retVal = theApp.udbMain.dbRecordWrite("tCommandDown", 10,
				"C_RegTime", COL_CHAR, cmdDown.regTime, strlen(cmdDown.regTime),
				"L_CID", COL_LONG, &cmdDown.cid, sizeof(LONG),
				"L_TID", COL_LONG, &cmdDown.tid, sizeof(LONG),
				"L_Index", COL_LONG, &cmdDown.index, sizeof(LONG),
				"L_UID", COL_LONG, &cmdDown.uid, sizeof(LONG),
				"L_CMD", COL_LONG, &cmdDown.cmd, sizeof(LONG),
				"L_DataType", COL_LONG, &cmdDown.dataType, sizeof(LONG),
				"L_DataLen", COL_LONG, &cmdDown.dataLen, sizeof(LONG),
				"B_Data", COL_LVBINARY, cmdData, cmdDown.dataLen,
				"L_RetryCount", COL_LONG, &cmdDown.retryCount, sizeof(LONG));
	if(retVal != RSP_OK)
	{
		bResult = false;
		message_output(theApp.udbMain.ErrorString("[W:tCommandDown] Fail to add command(All Delete).!!!"), tid);
	}

	return bResult;	
}

bool InsertAutoDownList(UINT Target, UINT Process, long id, LPCSTR AccessGroup, LPCSTR OffceCode, bool bForce)
{
	if(bForce == false && theApp.m_sc.AutoDown == 0) return true; // 자동 다운로드 안함.
	
	bool bResult = true;
	
	theApp.idxProc++; if(theApp.idxProc > 99999999) theApp.idxProc = 1;
	
	SYSTEMTIME st;
	GetLocalTime(&st);
	char	sRegTime[15];
	sprintf(sRegTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	long nRetryCount = 0;
	
	long	cid = 0; // SYSTEM
	long	tid = 0;
	long	uid = 0;
	if(Target == JOB_CLASS_TERMINAL) tid = id; // Terminal
	else uid = id; // Employe, Visitor, Blacklist
	
	
	BYTE retVal = theApp.udbMain.dbRecordWrite("tAutoDown", 10,
		"C_RegTime", COL_CHAR, sRegTime, strlen(sRegTime),
		"L_CID", COL_LONG, &cid, sizeof(LONG),
		"L_Index", COL_LONG, &theApp.idxProc, sizeof(LONG),
		"L_Target", COL_LONG, &Target, sizeof(LONG),
		"L_Process", COL_LONG, &Process, sizeof(LONG),
		"L_TID", COL_LONG, &tid, sizeof(LONG),
		"L_UID", COL_LONG, &uid, sizeof(LONG),
		"C_AccessGroup", COL_CHAR, AccessGroup, strlen(AccessGroup),
		"C_OfficeCode", COL_VCHAR, OffceCode, strlen(OffceCode),
		"L_RetryCount", COL_LONG, &nRetryCount, sizeof(LONG));
	if(retVal != RSP_OK)
	{
		CString str;
		str.Format("[Target:%d], [Process:%d], [TID:%d], [UID:%d]", Target, Process, tid, uid);
		message_output(theApp.udbMain.ErrorString("[W:tAutoDown] Fail to insert list(1).!!!"), str);
		bResult = false;
	}
	return bResult;
}

bool InsertAutoDownList(UINT Target, UINT Process, long tid, long uid, LPCSTR AccessGroup, LPCSTR OffceCode, bool bForce)
{
	if(bForce == false && theApp.m_sc.AutoDown == 0) return true; // 자동 다운로드 안함.
	
	bool bResult = true;
	
	theApp.idxProc++; if(theApp.idxProc > 99999999) theApp.idxProc = 1;
	
	SYSTEMTIME st;
	GetLocalTime(&st);
	char	sRegTime[15];
	sprintf(sRegTime, "%04d%02d%02d%02d%02d%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	long nRetryCount = 0;
	
	long	cid = 0; // SYSTEM
	
	BYTE retVal = theApp.udbMain.dbRecordWrite("tAutoDown", 10,
		"C_RegTime", COL_CHAR, sRegTime, strlen(sRegTime),
		"L_CID", COL_LONG, &cid, sizeof(LONG),
		"L_Index", COL_LONG, &theApp.idxProc, sizeof(LONG),
		"L_Target", COL_LONG, &Target, sizeof(LONG),
		"L_Process", COL_LONG, &Process, sizeof(LONG),
		"L_TID", COL_LONG, &tid, sizeof(LONG),
		"L_UID", COL_LONG, &uid, sizeof(LONG),
		"C_AccessGroup", COL_CHAR, AccessGroup, strlen(AccessGroup),
		"C_OfficeCode", COL_VCHAR, OffceCode, strlen(OffceCode),
		"L_RetryCount", COL_LONG, &nRetryCount, sizeof(LONG));
	if(retVal != RSP_OK)
	{
		CString str;
		str.Format("[Target:%d], [Process:%d], [TID:%d], [UID:%d]", Target, Process, tid, uid);
		message_output(theApp.udbMain.ErrorString("[W:tAutoDown] Fail to insert list(2).!!!"), str);
		bResult = false;
	}
	return bResult;
}





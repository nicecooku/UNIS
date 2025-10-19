// CmdDownThread.cpp: implementation of the CCmdDownThread class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "CmdDownThread.h"
#include "../../Inc/WSEAPI.h"
#include "Util.h"
#include "User.h"
#include "Terminal.h"
#include "TerminalSocketPool.h"
#include "TerminalSocket.h"
#include "ClientSocket.h"



#include "../Common/UCSocketClient/UCSocketClientType.h"

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

CCmdDownThread::CCmdDownThread(CMainFrame& rMain): m_rMain(rMain)
{
	m_br = TRUE;
	nProcessCount = 0;
	Start();
}

CCmdDownThread::~CCmdDownThread()
{
	m_br = FALSE;
	WaitForTermination(5000);
}

void CCmdDownThread::Run()
{
	Sleep(5000); // tAutoDown 테이블 생성 시간 확보

	// tAutoDown에 장애 발생시 1분마다 처리함(단 tCommandDown은 0.5초마다 처리함)
	while(m_br)
	{
		nProcessCount--;
		if(nProcessCount <= 0) // 처리진행
		{
			nProcessCount = 0;

#ifdef _CMD_PROCESS	//2015-12-10	황덕하
#else
			// 자동 다운로드 내용 체크하여 다운로드 전문 생성해둠(tAutoDown테이블 감시)
			if(!ProcessAutoDown(m_rMain)) nProcessCount = 120; // 1분후 처리
#endif
		}

#ifdef _CMD_PROCESS //2015-12-10	황덕하
#else
		// 이벤트 없이 0.5초마다 계속 체크함(tCommandDown 테이블 감시) * 단말기 갯수가 많아지면 시간 조절필요
		m_rMain.m_pTerminalPool->ProcessCommandDown();
#endif
		
		Sleep(500); // 0.5초마다 체크함
	}

	message_output("Command Down Thread finished.!!!");

}

bool OverCountMaxCommandDown()
{
	if(theApp.nMaxCmdDown == 0) return false; // Check 안함
	if(!theApp.udbCmd.fStateDB) return true; // 초과로 추정

	long	nCmdCount = 0; long dwLen;
	BYTE retVal = theApp.udbCmd.dbRecordRead("tCommandDown", 1, "",
					"COUNT(1)", COL_LONG, &nCmdCount, sizeof(nCmdCount), &dwLen);
	if(retVal == RSP_OK)
	{
		if(nCmdCount > theApp.nMaxCmdDown)
		{
			message_output("Over count then MaxCommandDown.!!!", nCmdCount);
			return true;
		}
		else return false;
	}
	else
	{
		message_output(theApp.udbCmd.ErrorString("[R:tCommandDown] Fail to get count for CommandDown.!!!"));			
		return true; // DB장애 ==> 초과로 추정
	}
}

bool ProcessAutoDown(CMainFrame& rMain)
{
	// return FALSE 인 경우 1분후 다시 진행함
	// RegTime은 생성시 현재시각으로 설정함 ==> 작업중 중단되었을 경우 재시작시 같은 날짜, Index 생길수 있음
	// CID는 모두 서버에서 COMMAND 재생산함으로 0으로 셋팅함(TerminalSocket에서 삭제가능함)
	if(!theApp.udbMain.fStateDB) return false;
	if(!theApp.udbCmd.fStateDB) return false;
	if(OverCountMaxCommandDown()) return false;

	bool bResult = true;

	char	regTime[SIZE_DATETIME+1], accessGroup[SIZE_CODE4+1], officeCode[SIZE_VAR_CODE30+1];
	long	index=-1, cid=-1, target=-1, process=-1, tid=-1, uid=-1, retryCount=0;
	long	dataCheck = 0;

	// 10분동안 10번 재시도함(자료 모두 생성될 시간확보)
	CString strQ;
	strQ.Format("where L_RetryCount < 10 order by C_RegTime, L_index");
	long	len;
	BYTE retVal = theApp.udbCmd.dbRecordRead("tAutoDown", 11, strQ,
				"C_RegTime", COL_CHAR, regTime, sizeof(regTime), &len,
				"L_CID", COL_LONG, &cid, sizeof(cid), &len,
				"L_Index", COL_LONG, &index, sizeof(index), &len,
				"L_Target", COL_LONG, &target, sizeof(target), &len,
				"L_Process", COL_LONG, &process, sizeof(process), &len,
				"L_TID", COL_LONG, &tid, sizeof(tid), &len,
				"L_UID", COL_LONG, &uid, sizeof(uid), &len,
				"C_AccessGroup", COL_CHAR, accessGroup, sizeof(accessGroup), &len,
				"C_OfficeCode", COL_VCHAR, officeCode, sizeof(officeCode), &len,
				"L_RetryCount", COL_LONG, &retryCount, sizeof(retryCount), &len,
				"L_DataCheck", COL_LONG, &dataCheck, sizeof(dataCheck), &len);
	if(retVal == RSP_OK)
	{
		CString strCmd;
		strCmd.Format("[RegTime:%s], [Index:%d], [TID:%d], [UID:%d]", regTime, index, tid, uid);

		if(theApp.m_bDebugMessage) message_output("Try process tAutoDown.!!!", strCmd, target, process);

		if(target == JOB_CLASS_TERMINAL) // 단말기
		{
			if(process == JOB_PROC_INSERT) // 추가
			{
				CTerminalSocket* pTerminal = rMain.m_pTerminalPool->FindWithID(tid);
				if(pTerminal == NULL || pTerminal->m_ConnectionStatus != STATUS_LOGON)	
				{
					//Add by. hwang : 20151113	=> 단말기가 추가되었으나 연결이 안되었을 경우 지원하는 인증수단을 알수 없으므로 커맨드 다운 생성 안함.
				}
				else if(!rMain.m_pUser->CreateCommandForTerminal(rMain, tid, process, accessGroup, officeCode))
				{
					message_output("[JOB_CLASS_TERMINAL, JOB_PROC_INSERT] Fail to create tCommandDown.!!!", strCmd);
					bResult = false;
				}
			}
			else if(process == JOB_PROC_MODIFY) // 변경 ==> 추가와 동일함
			{
				CTerminalSocket* pTerminal = rMain.m_pTerminalPool->FindWithID(tid);
				if(pTerminal == NULL || pTerminal->m_ConnectionStatus != STATUS_LOGON)	
				{
					//Add by. hwang : 20151113	=> 단말기가 추가되었으나 연결이 안되었을 경우 지원하는 인증수단을 알수 없으므로 커맨드 다운 생성 안함.
				}
				else if(!rMain.m_pUser->CreateCommandForTerminal(rMain, tid, process, accessGroup, officeCode))
				{
					message_output("[JOB_CLASS_TERMINAL, JOB_PROC_MODIFY] Fail to create tCommandDown.!!!", strCmd);
					bResult = false;
				}
			}
			else if(process == JOB_PROC_DELETE) // 단말기 삭제 ==> 모든 커맨드 삭제함(더 이상 단말기 동기화 작업 안함)
			{
				DeleteAutoDownCommand(JOB_CLASS_TERMINAL, tid);
			}
			else if(process == JOB_PROC_CLEAR) // 전체 사용자 삭제
			{
				ProcessCommandDeleteAllTerminalUser(rMain, tid);
			}
			else if(process == JOB_PROC_DOWNLOAD) // 단말기 사용자 다운로드 요청(단말기 변경 + 최종전문 추가)
			{
			}
			else if(process > 99) // 커스트 마이징
			{
			}
			else
			{
				bResult = false; // 일단 보관해서 뭐가 처리 안되는지 체크함
			}
		}
		else if(target == JOB_CLASS_EMPLOYE) // 사용자
		{
			if(process == JOB_PROC_INSERT) // 추가
			{
				if(!rMain.m_pTerminal->CreateCommandForInsertUser(rMain, uid, process, accessGroup, officeCode))
				{
					message_output("[JOB_CLASS_EMPLOYE, JOB_PROC_INSERT] Fail to create tCommandDown.!!!", strCmd);
					bResult = false;
				}
			}
			else if(process == JOB_PROC_MODIFY) // 변경==> 추가와 동일함
			{
				if(!rMain.m_pTerminal->CreateCommandForInsertUser(rMain, uid, process, accessGroup, officeCode))
				{
					message_output("[JOB_CLASS_EMPLOYE, JOB_PROC_MODIFY] Fail to create tCommandDown.!!!", strCmd);
					bResult = false;
				}
			}
			else if(process == JOB_PROC_DELETE) // 삭제
			{
				if(!rMain.m_pTerminal->CreateCommandForDeleteUser(rMain, uid))
				{
					message_output("[JOB_CLASS_EMPLOYE, JOB_PROC_DELETE] Fail to create tCommandDown.!!!", strCmd);
					bResult = false;
				}
			}
			else if(process > 99) // 커스트 마이징
			{
			}
			else
			{
				bResult = false; // 일단 보관해서 뭐가 처리 안되는지 체크함
			}
		}
		else if(target == JOB_CLASS_BLACKLIST) // 블랙리스트 다운로드
		{
			if(process == JOB_PROC_INSERT) // 추가
			{
				if(!rMain.m_pTerminal->CreateCommandForInsertBlacklist(rMain, uid)) // 모든 고정식 단말기에 추가
				{
					message_output("[JOB_CLASS_BLACKLIST, JOB_PROC_INSERT] Fail to create tCommandDown.!!!", strCmd);
					bResult = false;
				}
			}
			else if(process == JOB_PROC_MODIFY) // 변경==> 추가와 동일함
			{
				if(!rMain.m_pTerminal->CreateCommandForInsertBlacklist(rMain, uid)) // 모든 고정식 단말기에 추가
				{
					message_output("[JOB_CLASS_BLACKLIST, JOB_PROC_MODIFY] Fail to create tCommandDown.!!!", strCmd);
					bResult = false;
				}
			}
			else if(process == JOB_PROC_DELETE) // 삭제
			{
				if(!rMain.m_pTerminal->CreateCommandForDeleteBlacklist(rMain, uid)) // 모든 고정식 단말기에서 삭제
				{
					message_output("[JOB_CLASS_BLACKLIST, JOB_PROC_DELETE] Fail to create tCommandDown.!!!", strCmd);
					bResult = false;
				}
			}
			else
			{
				bResult = false; // 일단 보관해서 뭐가 처리 안되는지 체크함
			}
		}
		else if(target == JOB_CLASS_ACCESS) // 출입통제 정보 전체 단말기로 다운로드함
		{
			// 출입통제 정보는 변경으로만 처리됨

			// TimeZone 자료생성(모든 단말기 동일함)
			BYTE	arrTZ[8000]; // sizeof(TIMEZONE)(56) * n(MAX:128)
			int lenTZ = MakeTimezoneData(arrTZ);
			if(!rMain.m_pTerminal->CreateCommandForTimezoneData(rMain, tid, arrTZ, lenTZ))
			{
				message_output("[JOB_CLASS_ACCESS] Fail to create tCommandDown for Timezone Data.!!!");
				bResult = false;
			}

			BYTE	arrHD[5000]; // sizeof(HOLIDAYS)(68) * n(MAX:64)
			int lenHD = MakeHolidayData(arrHD);
			if(!rMain.m_pTerminal->CreateCommandForHolidayData(rMain, tid, arrHD, lenHD))
			{
				message_output("[JOB_CLASS_ACCESS] Fail to create tCommandDown for Holiday Data.!!!");
				bResult = false;
			}

			BYTE	arrAT[6000]; // sizeof(ACCESSTIME)(44) * n(MAX:128)
			int lenAT = MakeAccessTimeData(arrAT);
			if(!rMain.m_pTerminal->CreateCommandForAccessTimeData(rMain, tid, arrAT, lenAT))
			{
				message_output("[JOB_CLASS_ACCESS] Fail to create tCommandDown for AccessTime Data.!!!");
				bResult = false;
			}

			// AccessGroup내의 AccessTime 코드는 단말기에 따라 달라짐으로 미리생성 못함 ==> 해당 단말기에서 데이타 생성함
			BYTE	arrAG[4000]; // sizeof(ACCESSGROUP)(24) * n(MAX:128)
			int lenAG = MakeAccessGroupData(arrAG); // AccessGroup 코드만 사전데이타로 만들어 사용함
			if(!rMain.m_pTerminal->CreateCommandForAccessGroupData(rMain, tid, arrAG, lenAG))
			{
				message_output("[JOB_CLASS_ACCESS] Fail to create tCommandDown for AccessGroup Data.!!!");
				bResult = false;
			}
		}
		else
		{
			bResult = false; // 일단 보관해서 뭐가 처리 안되는지 체크함
		}

		if(theApp.m_bDebugMessage) message_output("Finish process tAutoDown.!!!", strCmd, bResult);

		retryCount++;
		if(bResult == true || retryCount >= 10) // 데이타 삭제
		{
			strQ.Format("DELETE FROM tAutoDown where C_RegTime = '%s' and L_CID = %d and L_Index = %d", 
				regTime, cid, index);
			retVal = theApp.udbCmd.dbExecuteQuery(strQ);
			if(retVal != RSP_OK)
			{
				message_output(theApp.udbCmd.ErrorString("[D:tAutoDown] Fail to delete.!!!"), strQ);			
			}
		}
		else // retryCount Update
		{
			strQ.Format("UPDATE tAutoDown SET L_RetryCount = %d where C_RegTime = '%s' and L_CID = %d and L_Index = %d",
					retryCount, regTime, cid, index);
			retVal = theApp.udbCmd.dbExecuteQuery(strQ);
			if(retVal != RSP_OK)
			{
				message_output(theApp.udbCmd.ErrorString("[U:tAutoDown] Fail to increase retry count.!!!"), strQ);			
			}
		}
	}
	else if(retVal == RSP_ERROR)
	{
		bResult = false;
		message_output(theApp.udbCmd.ErrorString("[R:tAutoDown] Fail to get Auto_Down.!!!"));
		if(theApp.udbCmd.IsNeedReconnect()) theApp.udbCmd.fStateDB = false;
	}
	return bResult;
}

int MakeTimezoneData(BYTE *pTZ)
{
	char d_Code[SIZE_CODE4+1];
	long d_AuthValue = 0;
	BYTE byData;
	AUTH_PROPERTY auth_property;
	char d_Remark[SIZE_REMARK+1]={0,};
	DWORD dwError = 0, dwLen = 0;

	int nCount = 0;
	dwError = theApp.udbCmd.dbFetchRead("cTimezone", 3, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"L_AuthValue", COL_LONG, &d_AuthValue, sizeof(LONG), &dwLen,
		"C_Remark", COL_VCHAR, d_Remark, sizeof(d_Remark), &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udbCmd.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) == 0) continue;
			BYTE AdaptFlag = 0;
			TIMEZONE tz; memset(&tz, 0, sizeof(TIMEZONE));
			memcpy(&tz.TimezoneCode, d_Code, SIZE_CODE4);
			memcpy(&byData, &d_AuthValue, sizeof(BYTE));
			memcpy(&auth_property, &byData, sizeof(AUTH_PROPERTY));
			memcpy(&tz.AuthValue, &auth_property, sizeof(BYTE));		//Timezone에 인증수단 정보 저장
			if(auth_property.face == 1 && auth_property.mobilekey == 0 && auth_property.fpcard == 0)	//기존의 얼굴인증이 포함된 인증수단이라면
			{
				//기존 인증수단의 설정번호를 셋팅함.
				tz.AuthTypeEx = GetAuthTypeExFromUserProperty(d_AuthValue);
			}

			for(int i = 0; i < 12; i ++)
			{
				CString strCheckArrary, strCheck;
				strCheckArrary = d_Remark;
				if(strCheckArrary.GetLength() > 0)
				{
					strCheck = strCheckArrary.Mid(i*3, 3);
					if(atoi(strCheck) > 0)
					{
						switch(i)
						{
							case 0: tz.AdaptFlag.zone1 = 1; break;
							case 1: tz.AdaptFlag.zone2 = 1; break;
							case 2: tz.AdaptFlag.zone3 = 1; break;
							case 3: tz.AdaptFlag.zone4 = 1; break;
							case 4: tz.AdaptFlag.zone5 = 1; break;
							case 5: tz.AdaptFlag.zone6 = 1; break;
							case 6: tz.AdaptFlag.zone7 = 1; break;
							case 7: tz.AdaptFlag.zone8 = 1; break;
							case 8: tz.AdaptFlag.zone9 = 1; break;
							case 9: tz.AdaptFlag.zone10 = 1; break;
							case 10: tz.AdaptFlag.zone11 = 1; break;
							case 11: tz.AdaptFlag.zone12 = 1; break;
						};
					}
				}
			}
			memcpy(&pTZ[sizeof(TIMEZONE)*nCount], (BYTE*)&tz, sizeof(TIMEZONE));
			nCount ++;
		}
	}
	theApp.udbCmd.dbFetchEnd();

	char	d_Timezone[9];

	for(int i = 0; i < nCount; i ++)
	{
		char szQuery[1024];
		char szCode[5]={0,};
		memcpy(szCode, &pTZ[sizeof(TIMEZONE)*i], SIZE_CODE4);
		sprintf(szQuery, "WHERE C_Code = '%s'", szCode);
		dwError = theApp.udbCmd.dbFetchRead("iTimezone", 1, szQuery,
			"C_Timezone", COL_CHAR, d_Timezone, sizeof d_Timezone, &dwLen);
		if(RSP_OK == dwError)
		{
			int j = 0;
			while(theApp.udbCmd.dbFetchGet() == RSP_OK)
			{
				ConvertTimeInfo(d_Timezone, &pTZ[(i*sizeof(TIMEZONE))+(j*4+4)]);
				j++;
			}
			TIMEZONE tz;
			memcpy(&tz, &pTZ[i*sizeof(TIMEZONE)], sizeof(TIMEZONE));
		}
		theApp.udbCmd.dbFetchEnd();
	}

	return (sizeof(TIMEZONE) * nCount);
}

int MakeHolidayData(BYTE *pHD)
{
	char d_Code[SIZE_CODE4+1];
	int nCount = 0;
	DWORD dwError = 0, dwLen = 0;

	dwError = theApp.udbCmd.dbFetchRead("cHoliday", 1, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udbCmd.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) == 0) continue;
			
			memset(&pHD[sizeof(HOLIDAYS)*nCount], 0, sizeof(HOLIDAYS));
			memcpy(&pHD[sizeof(HOLIDAYS)*nCount], d_Code, SIZE_CODE4);
			nCount ++;
		}
	}
	theApp.udbCmd.dbFetchEnd();

	char	d_Holiday[SIZE_CODE4+1];

	for(int i = 0; i < nCount; i ++)
	{
		char szQuery[1024];
		char szCode[5]={0,};
		memcpy(szCode, &pHD[sizeof(HOLIDAYS)*i], SIZE_CODE4);
		sprintf(szQuery, "WHERE C_Code = '%s'", szCode);

		dwError = theApp.udbCmd.dbFetchRead("iHoliday", 1, szQuery,
			"C_Holiday", COL_CHAR, d_Holiday, sizeof d_Holiday, &dwLen);

		if(RSP_OK == dwError)
		{
			int j = 0;
			while(theApp.udbCmd.dbFetchGet() == RSP_OK)
			{
				ConvertHoliday(d_Holiday, &pHD[(i*sizeof(HOLIDAYS))+(j*4+4)]);
				j++;
			}
		}
		theApp.udbCmd.dbFetchEnd();
	}
	
	return (sizeof(HOLIDAYS)*nCount);
}

int MakeAccessTimeData(BYTE *pAT)
{
	char d_Code[SIZE_CODE4+1];
	DWORD dwError = 0, dwLen = 0;
	char	d_Holiday[SIZE_CODE4+1];
	char	d_Day[8][SIZE_CODE4+1];

	int nCount = 0;

	dwError = theApp.udbCmd.dbFetchRead("cAccessTime", 10, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Holiday", COL_CHAR, d_Holiday, sizeof d_Holiday, &dwLen,
		"C_Sun", COL_CHAR, d_Day[0], sizeof d_Day[0], &dwLen,
		"C_Mon", COL_CHAR, d_Day[1], sizeof d_Day[1], &dwLen,
		"C_The", COL_CHAR, d_Day[2], sizeof d_Day[2], &dwLen,
		"C_Wed", COL_CHAR, d_Day[3], sizeof d_Day[3], &dwLen,
		"C_Thu", COL_CHAR, d_Day[4], sizeof d_Day[4], &dwLen,
		"C_Fri", COL_CHAR, d_Day[5], sizeof d_Day[5], &dwLen,
		"C_Sat", COL_CHAR, d_Day[6], sizeof d_Day[6], &dwLen,
		"C_Hol", COL_CHAR, d_Day[7], sizeof d_Day[7], &dwLen);

	if(RSP_OK == dwError)
	{
		while(theApp.udbCmd.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) == 0) continue;

			memset(&pAT[sizeof(ACCESSCTRL_TIME)*nCount], 0, sizeof(ACCESSCTRL_TIME));
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount], d_Code, SIZE_CODE4);
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount+4], d_Day[0], SIZE_CODE4);
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount+8], d_Day[1], SIZE_CODE4);
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount+12], d_Day[2], SIZE_CODE4);
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount+16], d_Day[3], SIZE_CODE4);
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount+20], d_Day[4], SIZE_CODE4);
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount+24], d_Day[5], SIZE_CODE4);
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount+28], d_Day[6], SIZE_CODE4);
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount+32], d_Day[7], SIZE_CODE4);
			memcpy(&pAT[sizeof(ACCESSCTRL_TIME)*nCount+36], d_Holiday, SIZE_CODE4);
			nCount ++;
		}
	}
	theApp.udbCmd.dbFetchEnd();
	
	return (sizeof(ACCESSCTRL_TIME)*nCount);
}

int MakeAccessGroupData(BYTE *pAG)
{
	char d_Code[SIZE_CODE4+1];
	DWORD dwError = 0, dwLen = 0;

	int nCount = 0;
	
	dwError = theApp.udbCmd.dbFetchRead("cAccessGroup", 1, "",
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen);

	if(RSP_OK == dwError)
	{
		// Group List
		while(theApp.udbCmd.dbFetchGet() == RSP_OK)
		{
			if(strncmp(d_Code, NONE_DEFINED, SIZE_CODE4) == 0) continue;
			memcpy(&pAG[sizeof(ACCESS_GROUP_C)*nCount], d_Code, SIZE_CODE4);
			nCount ++;
		}
	}
	theApp.udbCmd.dbFetchEnd();

	return (sizeof(ACCESS_GROUP_C)*nCount);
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
		retVal = theApp.udbCmd.dbRecordDelete("tAutoDown", strQ);
		if(retVal != RSP_OK)
		{
			message_output(theApp.udbCmd.ErrorString("[D:tAutoDown] Fail to remove auto down.!!!"));
			bResult = false;
		}
		// tCommandDown Table 삭제
		retVal = theApp.udbCmd.dbRecordDelete("tCommandDown", strQ);
		if(retVal != RSP_OK)
		{
			message_output(theApp.udbCmd.ErrorString("[D:tCommandDown] Fail to remove command down.!!!"));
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
	BYTE retVal = theApp.udbCmd.dbRecordWrite("tCommandDown", 10,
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
		message_output(theApp.udbCmd.ErrorString("[W:tCommandDown] Fail to add command(All Delete).!!!"), tid);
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
	if(Target == JOB_CLASS_TERMINAL || Target == JOB_CLASS_ACCESS) tid = id; // TID를 지정하는 명령(Terminal, Access)
	else uid = id; // UID를 지정하는 명령(Employe, Visitor, Blacklist)
	

	BYTE retVal = theApp.udbWorker.dbRecordWrite("tAutoDown", 10,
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
		message_output(theApp.udbWorker.ErrorString("[W:tAutoDown] Fail to insert list(1).!!!"), str);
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



#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "Util.h"
#include "CheckThread.h"

#include "Terminal.h"
#include "User.h"

	
// 사용중인 모든 DB 상태를 체크함(에러시 재접속함)
CCheckThread::CCheckThread(CMainFrame& rMain): rMain(rMain)
{
	oldCheckHour = 0; // 다음날 부터 적용(오늘은 설치했으니 마이 바빠 ==> 그리 급한것도 아니니 패스)
	bToDoProcess = false; 
	ctDatabase = 0;

	ctSynchTerminalPool = 0;
	ctSynchUserPool = 0;

	m_br = TRUE;
	Start();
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

		// Check Critical Section
		CheckGCS("CheckThread");

		// DB 연결상태 체크 및 재접속 처리
		ctDatabase++;
		if(ctDatabase >= CHECK_TIME_DATABASE) // 5 초당 한번씩 체크
		{
			CheckDatabaseProcess(rMain);
			ctDatabase = 0;
		}

		// DB 관련 1일 1회 처리함(운영 다음날부터 ini지정 시간 이후)
		SYSTEMTIME st;
		GetLocalTime(&st);
		if(oldCheckHour > st.wHour) // 날짜 변경됬음
		{
			if(bToDoProcess) // 날짜가 바꿨는데도 수행을 하지 않았으면 수행하고 넘어감
			{
				ProcessDatabaseManagement(rMain, st.wYear, st.wMonth, st.wDay);
				bToDoProcess = false; // 오늘은 수행할 필요 없음
			}
			else bToDoProcess = true; // 작업 해야 함
		}
		oldCheckHour = st.wHour;
		
		if(bToDoProcess) // 작업해야 할 조건됬음(날짜 변경)
		{
			if((st.wHour*60 + st.wMinute) > theApp.dbSynchTime) // 작업 조건 모두 갖춤(날짜 변경에 시간 초과함)
			{
				ProcessDatabaseManagement(rMain, st.wYear, st.wMonth, st.wDay);
				bToDoProcess = false; // 더 이상 작업수행 필요없음(날짜가 바뀌기 전까지는)
			}
		}
		Sleep(1000);
	}
}

bool CCheckThread::ProcessDatabaseManagement(CMainFrame& rMain, long yy, long mm, long dd)
{
	// 하루에 한번 수행하는 작업
	bool bResult = true;

	// Synch Terminal Memory Pool
	EnterCriticalSection(&theApp.cs_db);
	if(!ProcessSynchTerminalPool(rMain)) bResult = false;
	LeaveCriticalSection(&theApp.cs_db);

	// Synch User Memory Pool
	EnterCriticalSection(&theApp.cs_db);
	if(!ProcessSynchUserPool(rMain)) bResult = false;
	LeaveCriticalSection(&theApp.cs_db);

	// 보존 기간 벗어난 자료 삭제처리 함
	if(!DeleteOvertimeData(yy, mm, dd)) bResult = false;

	message_output("Process Database Management.!!!", bResult);
	return bResult;
}

bool CCheckThread::ProcessSynchTerminalPool(CMainFrame& rMain)
{
	if(theApp.udbMain.fStateDB == false) return false;
	if(rMain.m_fInitializeServer == false) return false;

	bool bResult = true;
	
	// Synch Terminal Info
	DWORD	dwLen;
	long	nCount = 0;
	BYTE retVal = theApp.udbMain.dbRecordRead("tTerminal", 1, "",
		"COUNT(1)", COL_LONG, &nCount, sizeof LONG, &dwLen);
	if(retVal == RSP_OK)
	{
		if(nCount != rMain.m_pTerminal->GetInfoCount())
		{
			message_output("Mismatch Memory TerminalCount and Database TerminalCount!!!");
			rMain.PostMessage(WM_RELOAD_MEMORYPOOL, 0, 0);
		}
	}
	else
	{
		bResult = false;
		message_output(theApp.udbMain.ErrorString("[R:tTerminal] Fail to get Terminal Count.!!!"));
	}
	return bResult;
}

bool CCheckThread::ProcessSynchUserPool(CMainFrame& rMain)
{
	if(theApp.udbMain.fStateDB == false) return false;
	if(rMain.m_fInitializeServer == false) return false;

	bool bResult = true;
	
	// Synch User Info
	DWORD	dwLen;
	long	nCount = 0;
	BYTE retVal = theApp.udbMain.dbRecordRead("tUser", 1, "",
		"COUNT(1)", COL_LONG, &nCount, sizeof LONG, &dwLen);
	if(retVal == RSP_OK)
	{
		if(nCount != rMain.m_pUser->GetInfoCount())
		{
			message_output("Mismatch Memory UserCount and Database UserCount!!!");
			rMain.PostMessage(WM_RELOAD_MEMORYPOOL, 1, 0);
		}
	}
	else
	{
		bResult = false;
		message_output(theApp.udbMain.ErrorString("[R:tUser] Fail to get User Count.!!!"));
	}
	return bResult;
}

bool CCheckThread::CheckDatabaseProcess(CMainFrame& rMain)
{
	// UNIS_Main 체크
	if(!CheckDatabaseConnection_Main()) theApp.udbMain.fStateDB = false;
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
	
	if(!CheckDatabaseConnection_Log()) theApp.udbLog.fStateDB = false;
	if(theApp.udbLog.fStateDB == false) DBReconnect_Log();

	if(!CheckDatabaseConnection_Cmd()) theApp.udbCmd.fStateDB = false;
	if(theApp.udbCmd.fStateDB == false) DBReconnect_Cmd();

	if(!CheckDatabaseConnection_Synch()) theApp.udbSynch.fStateDB = false;
	if(theApp.udbSynch.fStateDB == false) DBReconnect_Synch();

	//2015-12-10 황덕하
	if(!CheckDatabaseConnection_Worker()) theApp.udbWorker.fStateDB = false;
	if(theApp.udbWorker.fStateDB == false) DBReconnect_Worker();



	// UNIS_Temp 체크
	if(theApp.udbTemp.regState == 1)
	{
		if(!CheckDatabaseConnection_Temp()) theApp.udbTemp.fStateDB = false;
		if(theApp.udbTemp.fStateDB == false) DBReconnect_Temp();
	}
	// Enter DB 체크
	if(theApp.udbEnter.regState != 2) // 미등록 아니면(미확인, 등록) DB 체크함
	{
		if(!CheckDatabaseConnection_Enter()) theApp.udbEnter.fStateDB = false;
		if(theApp.udbEnter.fStateDB == false) DBReconnect_Enter();
	}
	// Trans DB 체크
	if(theApp.udbTrans.regState != 2) // 미등록 아니면(미확인, 등록) DB 체크함
	{
		if(!CheckDatabaseConnection_Trans()) theApp.udbTrans.fStateDB = false;
		if(theApp.udbTrans.fStateDB == false) DBReconnect_Trans();
	}


	// Alias 체크
	if(!CheckDatabaseConnection_Alias()) theApp.dbAliasInfo.stateAlias = ALIAS_ERROR;
	if(theApp.dbAliasInfo.stateAlias == ALIAS_ERROR) DBReconnect_Alias();

	// Export DB 체크
	if(theApp.dbExportInfo.ExportNum > 0)
	{
		for(int i = 0; i < theApp.dbExportInfo.ExportNum; i ++)
		{
			if(theApp.dbExportInfo.info[i].IsUsed)
			{
				if(!CheckDatabaseConnection_Export(i)) theApp.dbExportInfo.udb[i].fStateDB = false;
				if(theApp.dbExportInfo.udb[i].fStateDB == false) DBReconnect_Export(i);
			}
			else
			{
				DBDisconnect_Export(i);
			}
		}
	}
	// 단말기 & 클라이언트 접속 허용(메인 & 임시 DB 정상시만 허용함)
	if(theApp.udbMain.fStateDB == true && theApp.udbTemp.fStateDB == true)
	{
		rMain.SendMessage(WM_WINSOCK_TERMINAL, SERVER_START, 0); // TerminalServerStart();

		rMain.SendMessage(WM_WINSOCK_CLIENT, SERVER_START, 0);  // ClientServerStart();

#ifdef _NVR
	rMain.SendMessage(WM_NVR, SERVER_START, 0);
#endif
	}
	else // 메인 혹은 임시 DB 장애시 단말/클라이언트 연결 막음
	{
		rMain.SendMessage(WM_WINSOCK_TERMINAL, SERVER_STOP, 0); // TerminalServerStop();
		rMain.SendMessage(WM_WINSOCK_CLIENT, SERVER_STOP, 0);  // ClientServerStop();
	}

	return true;
}

bool CCheckThread::DeleteOvertimeData(long yy, long mm, long dd)
{
	if(theApp.udbMain.fStateDB == false) return false;

	bool bResult = true;

	BYTE	retVal;
	CString strCurDate;
	strCurDate.Format("%04d%02d%02d", yy, mm, dd);
	CString strDelDate;
	CString str;
	// 인증 로그 삭제
	if(theApp.m_sc.accesslogdays > 0)
	{
		strDelDate = GetDiffDate(strCurDate, theApp.m_sc.accesslogdays * -1);
		str.Format("delete from tEnter where c_date < '%s'", strDelDate);
		retVal = theApp.udbMain.dbExecuteQuery(str);
		if(retVal != RSP_OK)
		{
			message_output("[UDB_Main] Fail to delete overdays Access_Log.!!!");
			bResult = false;
		}
	}
	// 이벤트 로그 삭제
	if(theApp.m_sc.eventlogdays > 0)
	{
		strDelDate = GetDiffDate(strCurDate, theApp.m_sc.eventlogdays * -1);
		str.Format("delete from tAuditServer where C_EventTime < '%s999999'", strDelDate);
		retVal = theApp.udbMain.dbExecuteQuery(str);
		if(retVal != RSP_OK)
		{
			message_output("[UDB_Main] Fail to delete overdays AuditServer_Log.!!!");
			bResult = false;
		}
		str.Format("delete from tAuditTerminal where C_EventTime < '%s999999'", strDelDate);
		retVal = theApp.udbMain.dbExecuteQuery(str);
		if(retVal != RSP_OK)
		{
			message_output("[UDB_Main] Fail to delete overdays AuditTerminal_Log.!!!");
			bResult = false;
		}
		str.Format("delete from tClientLog where C_EventTime < '%s999999'", strDelDate);
		retVal = theApp.udbMain.dbExecuteQuery(str);
		if(retVal != RSP_OK)
		{
			message_output("[UDB_Main] Fail to delete overdays Client_Log.!!!");
			bResult = false;
		}
		str.Format("delete from tTerminalStateLog where C_EventTime < '%s999999'", strDelDate);
		retVal = theApp.udbMain.dbExecuteQuery(str);
		if(retVal != RSP_OK)
		{
			message_output("[UDB_Main] Fail to delete overdays TerminalState_Log.!!!");
			bResult = false;
		}
		str.Format("delete from tSynchUser where C_EventTime < '%s999999'", strDelDate);
		retVal = theApp.udbMain.dbExecuteQuery(str);
		if(retVal != RSP_OK)
		{
			message_output("[UDB_Main] Fail to delete overdays SynchUser_Log.!!!");
			bResult = false;
		}
	}
	
	// 단말기 명령 삭제
	if(theApp.m_sc.cmddowndays > 0)
	{
		strDelDate = GetDiffDate(strCurDate, theApp.m_sc.cmddowndays * -1);
		str.Format("delete from tCommandDown where C_RegTime < '%s999999'", strDelDate);
		retVal = theApp.udbMain.dbExecuteQuery(str);
		if(retVal != RSP_OK)
		{
			message_output("[UDB_Main] Fail to delete overdays CommandDown.!!!");
			bResult = false;
		}
	}

	return bResult;
}

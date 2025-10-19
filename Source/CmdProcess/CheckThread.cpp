#include "stdafx.h"
#include "CmdProcess.h"
#include "MainFrame.h"
#include "Util.h"
#include "CheckThread.h"
#include "DBFunction.h"

extern CCheckThread		*g_pCheckThread;
	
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
	g_pCheckThread = NULL;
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
					theApp.m_nPollingCount = 0;
				}
			}
		}


		// DB 관련 1일 1회 처리함(운영 다음날부터 ini지정 시간 이후)
// 		SYSTEMTIME st;
// 		GetLocalTime(&st);
// 		if(oldCheckHour > st.wHour) // 날짜 변경됬음
// 		{
// 			if(bToDoProcess) // 날짜가 바꿨는데도 수행을 하지 않았으면 수행하고 넘어감
// 			{
// 				ProcessDatabaseManagement(rMain, st.wYear, st.wMonth, st.wDay);
// 				bToDoProcess = false; // 오늘은 수행할 필요 없음
// 			}
// 			else bToDoProcess = true; // 작업 해야 함
// 		}
// 		oldCheckHour = st.wHour;
// 		
//  		if(bToDoProcess) // 작업해야 할 조건됬음(날짜 변경)
//  		{
//  			if((st.wHour*60 + st.wMinute) > theApp.dbSynchTime) // 작업 조건 모두 갖춤(날짜 변경에 시간 초과함)
//  			{
// 				ProcessDatabaseManagement(rMain, st.wYear, st.wMonth, st.wDay);
//  				bToDoProcess = false; // 더 이상 작업수행 필요없음(날짜가 바뀌기 전까지는)
//  			}
//  		}
		Sleep(5000);  //by cider
	}

	message_output("CCheckThread end.");
}

bool CCheckThread::ProcessDatabaseManagement(CMainFrame& rMain, long yy, long mm, long dd)
{
	// 하루에 한번 수행하는 작업
	bool bResult = true;
	
// 	// Synch Terminal Memory Pool
// 	EnterCriticalSection(&theApp.cs_db);
// 	if(!ProcessSynchTerminalPool(rMain)) bResult = false;
// 	LeaveCriticalSection(&theApp.cs_db);
// 	
// 	// Synch User Memory Pool
// 	EnterCriticalSection(&theApp.cs_db);
// 	if(!ProcessSynchUserPool(rMain)) bResult = false;
// 	LeaveCriticalSection(&theApp.cs_db);
	
	// 보존 기간 벗어난 자료 삭제처리 함
	if(!DeleteOvertimeData(yy, mm, dd)) bResult = false;
	
	message_output("Process Database Management.!!!", bResult);
	return bResult;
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
// 	// 인증 로그 삭제
// 	if(theApp.m_sc.accesslogdays > 0)
// 	{
// 		strDelDate = GetDiffDate(strCurDate, theApp.m_sc.accesslogdays * -1);
// 		str.Format("delete from tEnter where c_date < '%s'", strDelDate);
// 		retVal = theApp.udbMain.dbExecuteQuery(str);
// 		if(retVal != RSP_OK)
// 		{
// 			message_output("[UDB_Main] Fail to delete overdays Access_Log.!!!");
// 			bResult = false;
// 		}
// 	}
// 	// 이벤트 로그 삭제
// 	if(theApp.m_sc.eventlogdays > 0)
// 	{
// 		strDelDate = GetDiffDate(strCurDate, theApp.m_sc.eventlogdays * -1);
// 		str.Format("delete from tAuditServer where C_EventTime < '%s999999'", strDelDate);
// 		retVal = theApp.udbMain.dbExecuteQuery(str);
// 		if(retVal != RSP_OK)
// 		{
// 			message_output("[UDB_Main] Fail to delete overdays AuditServer_Log.!!!");
// 			bResult = false;
// 		}
// 		str.Format("delete from tAuditTerminal where C_EventTime < '%s999999'", strDelDate);
// 		retVal = theApp.udbMain.dbExecuteQuery(str);
// 		if(retVal != RSP_OK)
// 		{
// 			message_output("[UDB_Main] Fail to delete overdays AuditTerminal_Log.!!!");
// 			bResult = false;
// 		}
// 		str.Format("delete from tClientLog where C_EventTime < '%s999999'", strDelDate);
// 		retVal = theApp.udbMain.dbExecuteQuery(str);
// 		if(retVal != RSP_OK)
// 		{
// 			message_output("[UDB_Main] Fail to delete overdays Client_Log.!!!");
// 			bResult = false;
// 		}
// 		str.Format("delete from tTerminalStateLog where C_EventTime < '%s999999'", strDelDate);
// 		retVal = theApp.udbMain.dbExecuteQuery(str);
// 		if(retVal != RSP_OK)
// 		{
// 			message_output("[UDB_Main] Fail to delete overdays TerminalState_Log.!!!");
// 			bResult = false;
// 		}
// 		str.Format("delete from tSynchUser where C_EventTime < '%s999999'", strDelDate);
// 		retVal = theApp.udbMain.dbExecuteQuery(str);
// 		if(retVal != RSP_OK)
// 		{
// 			message_output("[UDB_Main] Fail to delete overdays SynchUser_Log.!!!");
// 			bResult = false;
// 		}
// 	}
// 	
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

	if (!CheckDatabaseConnection_Sub())
		theApp.udbSub.fStateDB = false;
	if (theApp.udbSub.fStateDB == false)
	{
		DBReconnect_Sub();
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

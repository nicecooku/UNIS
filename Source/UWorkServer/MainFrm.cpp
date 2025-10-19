// MainFrm.cpp : implementation of the CMainFrame class
//

#include "stdafx.h"
#include "UWorkServer.h"

#include "MainFrm.h"
#include "NTService.h"

#include "../common/UWorkProc/UWorkProc.h"
#include "MsgOutThread.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

CMsgOutThread *g_pMsgOutThread;

CPtrList		g_lstMsgOut;
HANDLE			g_hEventMsgOut;
char			g_szInstallPath[MAX_PATH+1];
CRITICAL_SECTION g_csMsgOut;

extern System_Config	sc;
extern long nSaeAllPortNum;

typedef struct arg
{
	int argc;
	LPTSTR argv[2];
	HWND hWnd;
} ARG;

UINT	MainServiceThdFunc(LPVOID pParam);
/////////////////////////////////////////////////////////////////////////////
// CMainFrame

IMPLEMENT_DYNCREATE(CMainFrame, CFrameWnd)

BEGIN_MESSAGE_MAP(CMainFrame, CFrameWnd)
	//{{AFX_MSG_MAP(CMainFrame)
	ON_WM_CREATE()
	ON_WM_DESTROY()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CMainFrame construction/destruction

CMainFrame::CMainFrame()
{
	// TODO: add member initialization code here
	tmr_schedule = 0;
	InitializeCriticalSection(&g_csMsgOut);

	g_hEventMsgOut = CreateEvent(NULL, TRUE, FALSE, NULL);
	g_lstMsgOut.RemoveAll();
}

CMainFrame::~CMainFrame()
{
}

BOOL CMainFrame::PreCreateWindow(CREATESTRUCT& cs)
{
	if( !CFrameWnd::PreCreateWindow(cs) )
		return FALSE;
	// TODO: Modify the Window class or styles here by modifying
	//  the CREATESTRUCT cs

	return TRUE;
}

/////////////////////////////////////////////////////////////////////////////
// CMainFrame diagnostics

#ifdef _DEBUG
void CMainFrame::AssertValid() const
{
	CFrameWnd::AssertValid();
}

void CMainFrame::Dump(CDumpContext& dc) const
{
	CFrameWnd::Dump(dc);
}

#endif //_DEBUG

/////////////////////////////////////////////////////////////////////////////
// CMainFrame message handlers


int CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct) 
{
	if (CFrameWnd::OnCreate(lpCreateStruct) == -1)
		return -1;
	
	static ARG arg;
	arg.argc = 2;
	arg.argv[1] = ((CUWorkServerApp*)AfxGetApp())->m_lpCmdLine;
	arg.hWnd = m_hWnd;

#ifdef _DEBUG
	gap_schedule = 5000; // 5초후 체크(디버그시 빨랑하게)
#else 
	gap_schedule = 60000; // 10분후 체크
#endif

	WatchDog_Enable(false);

	// 서버 홀딩 방지용 Wath Dog 기능: 2015.12.21	황덕하
	SetTimer(TIMER_ID_WATCH_DOG, TIME_WATCH_DOG_SEC*1000, NULL); // Watch Dog 주기적으로 Write함

	
	g_pMsgOutThread = new CMsgOutThread(*this);

	message_output("Start UWorkServer Service.");
	tmr_schedule = SetTimer(TIMER_SCHEDULE, gap_schedule, NULL); // 10분후 체크

//	NTSERVICE로 동작하기 위한 쓰레드 (NT계열만 됨)
//	Debugging 시 주석처리하면 됨
#ifndef _DEBUG
	m_pSrvThd = AfxBeginThread((AFX_THREADPROC)MainServiceThdFunc, &arg, THREAD_PRIORITY_NORMAL);
#endif

	iRecvLen = 0;
	iTotalRecvLen = 0;

	m_pListenSocket = NULL;
	m_pClientSocket = NULL;

//	if (m_pClientSocket) ClientClose();
	
	m_pListenSocket = new CListenSocket();
	if (m_pListenSocket->SocketInitial(this))
	{
		message_output("Init Socket OK !!!!");
	}
	else
	{
		message_output("Init Socket Fail !!!!");
	}
//	if(m_pListenSocket->Create(nSaeAllPortNum) == 0)
	if(m_pListenSocket->CreateServer(nSaeAllPortNum, SOCK_STREAM, IPPROTO_TCP) == 0)
	{
		message_output("Create Socket Fail !!!!");
	}
	else
	{
		m_pListenSocket->Listen();
	}

	WatchDog_Enable(true);

	return 0;
}

void CMainFrame::OnDestroy() 
{
	if(tmr_schedule) 
	{ 
		KillTimer(TIMER_SCHEDULE); 
		tmr_schedule = 0; 
	}

	KillTimer(CLIENT_SOCKET_TIMER);
	if (m_pListenSocket) delete m_pListenSocket;
	if (m_pClientSocket)
	{
		m_pClientSocket->Close();
		delete m_pClientSocket;
		m_pClientSocket = NULL;
		message_output("Client Close!!!");

		iRecvLen = 0;
		iTotalRecvLen = 0;
	}
	
	WatchDog_Enable(false);
	KillTimer(TIMER_ID_WATCH_DOG);	//2015.12.21	황덕하

	g_pMsgOutThread->m_br = FALSE;
	SetEvent(g_hEventMsgOut);
	g_pMsgOutThread->WaitForTermination(5000);
	
	while(g_lstMsgOut.GetCount())
	{
		free(g_lstMsgOut.GetTail());
		g_lstMsgOut.RemoveTail();
	}
	
	DeleteCriticalSection(&g_csMsgOut);
	if (g_pMsgOutThread != NULL)
	{
		delete g_pMsgOutThread;
		g_pMsgOutThread = NULL;
	}
	CloseHandle(g_hEventMsgOut);

	//message_output("End UWorkServer Service.");
	message_write("End UWorkServer Service.");
	CFrameWnd::OnDestroy();
}

UINT MainServiceThdFunc(LPVOID pParam)
{
	ARG * arg = (ARG *) pParam;

	CNTService * pMyService = CNTService::Create("UWorkServer", (LPTHREAD_START_ROUTINE)NULL, NULL);
	pMyService->m_hMainWnd = arg->hWnd;

    if (!pMyService->ParseStandardArgs(arg->argc, arg->argv)) 
	{		
		//start service
		pMyService->StartService();
		
    }

	//end service
	delete pMyService;
	pMyService = NULL;
	
	::SendMessage(arg->hWnd, WM_CLOSE, NULL, NULL);
	return 0;
}


void CMainFrame::OnTimer(UINT nIDEvent) 
{
	if(nIDEvent == TIMER_SCHEDULE)
	{
		if(KillTimer(TIMER_SCHEDULE)) tmr_schedule = 0;

		COleDateTime curDT = COleDateTime::GetCurrentTime();
		if(theApp.udbConnect == false)
		{
			if(theApp.udb.fConnSvr == false)
			{
				if(theApp.udb.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
				{
					message_output(theApp.udb.ErrorString("Fail to connect UDBServer.!!!"));
				}
			}
			
			if(theApp.udb.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) == RSP_OK)
			{
				message_output(theApp.udb.ErrorString("Success to connect UDBServer.!!!"));
				theApp.udbConnect = true;
			}
			else
			{
				message_output(theApp.udb.ErrorString("[C:UNIS] Fail to connect UNIS_Database"));
				theApp.udbConnect = false;
				
				// 재접속 예외처리 추가 - 190527 otk
				theApp.udb.dbDisconnect();
				theApp.udb.svrDisconnect();

				CString strDBConnectmsg = "";
				strDBConnectmsg.Format("[C:UNIS] Reconnect UDB !!!");
				message_output(strDBConnectmsg);
			}
		}
		bool	bResult = true;
		if(theApp.udbConnect)
		{
			// 근태 관련 설정값 읽기
			long	len;
			BYTE retVal = theApp.udb.dbRecordRead("wWorkConfig", 11, "",				// 시도 행정 추가 11 -> 13 otk
					"L_MoneyDigit", COL_LONG, &sc.moneyDigit, sizeof sc.moneyDigit, &len,
					"L_TimeShape", COL_LONG, &sc.timeShape, sizeof sc.timeShape, &len,
					"L_MinuteDigit", COL_LONG, &sc.minuteDigit, sizeof sc.minuteDigit, &len,
					"L_SumPeriodType", COL_LONG, &sc.sumPeriodType, sizeof sc.sumPeriodType, &len,
					"L_SumStartDay", COL_LONG, &sc.sumStartDay, sizeof sc.sumStartDay, &len,
					"L_AutoExecTime", COL_LONG, &sc.autoExecTime, sizeof sc.autoExecTime, &len,
					"C_LastResultDate", COL_CHAR, sc.wLastResultDate, sizeof sc.wLastResultDate, &len,
					"C_LastSumDate", COL_CHAR, sc.wLastSumDate, sizeof sc.wLastSumDate, &len,
					"L_LastSumWeek", COL_LONG, &sc.wLastSumWeek, sizeof sc.wLastSumWeek, &len,
					"L_NeisUsed", COL_LONG, &sc.nNeisUsed, sizeof sc.nNeisUsed, &len,
					"C_NeisSavePath", COL_VCHAR, sc.NeisSavePath, sizeof sc.NeisSavePath, &len,
					"L_SidoUsed", COL_LONG, &sc.nSidoUsed, sizeof sc.nNeisUsed, &len,
					"C_SidoSavePath", COL_VCHAR, sc.SidoSavePath, sizeof sc.NeisSavePath, &len
					);

			if(retVal == RSP_OK)
			{
				if(sc.autoExecTime >= 4320) sc.autoExecTime = 2880; // 담날 00:00(+00:00)
				if(!strlen(sc.wLastResultDate)) strcpy(sc.wLastResultDate, "20010101");
				if(!strlen(sc.wLastSumDate)) strcpy(sc.wLastSumDate, "20010101");
			}
			else
			{
				message_output(theApp.udb.ErrorString("[R:wWorkConfig] Fail to get Server Config about Work.!!!"));
				theApp.udbConnect = false;
				bResult = false;
			}

			// 근태 처리 시간이면서 최종 근태 처리일이 다르면 당일 근태처리 행함
			if(bResult) // 자동 근태 처리 옵션시만
			{
				if(sc.autoExecTime == -1) // 자동 처리 않음
				{
					tmr_schedule = SetTimer(TIMER_SCHEDULE, gap_schedule, NULL);
					return;
				}

				CString curDate, exeDate;
				curDate.Format("%04d%02d%02d", curDT.GetYear(), curDT.GetMonth(), curDT.GetDay());
				long checkTime;

				if(sc.autoExecTime < 1440) // 오늘 내일 근태처리
				{
					exeDate = GetDiffDate(curDate, +1);
					checkTime = sc.autoExecTime;
				}
				else if(sc.autoExecTime < 2880) // 오늘 오늘 근태처리
				{
					exeDate = curDate;
					checkTime = sc.autoExecTime - 1440;
				}
				else // 오늘 어제 근태처리
				{
					exeDate = GetDiffDate(curDate, -1);
					checkTime = sc.autoExecTime - 2880;
				}

				// 자동 처리시간 지나고 최종 근태처리일 보다 이후면 ==> 근태처리시작
				if((curDT.GetHour()*60 + curDT.GetMinute()) > checkTime && curDate > sc.wLastResultDate)
				{
					CString strMsg;
					strMsg.Format("Start AutoWorkProcess(%s)", exeDate);
					message_output(strMsg);
					
					if(AutoWorkProcess(exeDate))
					{
						// 처리완료시 최종 처리일자 오늘로 갱신(금일 다시 처리 없음)
						strcpy(sc.wLastResultDate, curDate);
						retVal = theApp.udb.dbRecordUpdate("wWorkConfig", 1, "",
								"C_LastResultDate", COL_CHAR, sc.wLastResultDate, strlen(sc.wLastResultDate));
						if(retVal != RSP_OK)
						{
							message_output(theApp.udb.ErrorString("[U:wWorkConfig] Fail to update Last_Date_Result.!!!"));
							theApp.udbConnect = false;
							bResult = false;
						}

//						WriteToFile(exeDate);

						message_output("End AutoWorkProcess()");

						//Nice 연동
						if(sc.nNeisUsed == 1)
						{
							SaveFileWorkResult();	
						}
						// 시도 행정 연동 otk
						if(sc.nSidoUsed == 1)
						{
							message_output("Sido TxtFile AutoProcess!!");
							WriteToSidoFile(exeDate);
						}
					}
					else
					{
						bResult = false;
						theApp.udbConnect = false;
					}
				}
			}
		}
		tmr_schedule = SetTimer(TIMER_SCHEDULE, gap_schedule, NULL);
	}
	else if (nIDEvent == CLIENT_SOCKET_TIMER)
	{
		ClientClose();
		message_output("Client TimeOut!!!");
	}
	else if (nIDEvent == TIMER_ID_WATCH_DOG)
	{
		KillTimer(nIDEvent);
		WatchDog_Check();

		SetTimer(TIMER_ID_WATCH_DOG, TIME_WATCH_DOG_SEC*1000, NULL);
	}
	CFrameWnd::OnTimer(nIDEvent);
}

bool CMainFrame::AutoWorkProcess(LPCSTR exeDate)
{
	bool bResult = true;

	// 근태 처리에 필요한 환경 데이타 읽기
	if(!CreateAllCodeNameList()) return false;
	
	// 개인정보 읽어서 리스트 처리
	if(!CreateEmployeList(lstEmploye)) return false;

	// 근태 처리 프로세서 클레스 생성(필요 정보 전달)
	CUWorkProc	uwp;
	if(!uwp.SetProcResultEnv(&theApp.udb, &sc, exeDate, exeDate))
	{
		message_output(uwp.GetLastErrorString());
		return false;
	}

	// 개인별 근태 처리
	stEmployeInfo*	pEI;
	POSITION	pos;
	for(pos=lstEmploye.GetHeadPosition(); pos != NULL; )
	{
		pEI = (stEmployeInfo*)lstEmploye.GetAt(pos);
		if(!uwp.ProcResultOneEmploye(pEI, false))
		{
			bResult = false;
			message_output(uwp.GetLastErrorString());
		}
		lstEmploye.GetNext(pos);
	}
	
	// 개인정보 삭제
	RemoveEmployeList(lstEmploye);
	// 환경 데이타들 모두 제거
	RemoveAllCodeNameList();
	
	return bResult;
}

bool CMainFrame::WriteToFile(CString exeDate)
{
//	HANDLE	hwFile = NULL;
//	DWORD	dwActBytes;
//
//	CString sPath = "D:\\timecheck\\ovrwrk_" + exeDate + ".txt";
////	"ovrwrk_yyyymmdd.txt"
//
//	hwFile = CreateFile(sPath, GENERIC_READ | GENERIC_WRITE,
//					   0, //FILE_SHARE_READ,
//					   (LPSECURITY_ATTRIBUTES) NULL,
//					   CREATE_ALWAYS,
//					   FILE_ATTRIBUTE_NORMAL,
//					   (HANDLE) NULL);
//
//
//	if(hwFile == INVALID_HANDLE_VALUE) 
//	{
//		char *ptr = NULL;
//		FormatMessage(
//			FORMAT_MESSAGE_ALLOCATE_BUFFER |
//			FORMAT_MESSAGE_FROM_SYSTEM,
//			0,
//			GetLastError(),
//			0,
//			(char *)&ptr,
//			1024,
//			NULL);
//
//		AfxMessageBox(ptr);
//		LocalFree(ptr);
//		return false;
//	}
//
//	CString str;
//	CString str2;
//	char inTime[5] = {0,};
//	char outTime[5] = {0,};
//	BYTE retVal = RSP_ERROR;
//	char d_unique[SIZE_UNIQUEID+1] = {0,};
//	char regno[10] = {0,};
//	char d_workDate[SIZE_DATETIME+1] = {0,};
//	long d_intime = 0;
//	long d_outtime = 0;
//	long d_wt1time = 0;
//	long d_wt2time = 0;
//	long d_wt3time = 0;
//	long d_wt4time = 0;
//	long d_wt5time = 0;
//	long d_wt6time = 0;
//	long nTime = 0;
//	long len = 0;
//	bool bPrint = false;
//
//	str.Format("WHERE C_WorkDate = '%s' and l_complete = 1 ", exeDate.GetBuffer(0));
//	
//	retVal = theApp.udb.dbFetchRead("wWorkResult", 10, str,
//					"C_Unique", COL_VCHAR, d_unique, sizeof(d_unique), &len,
//					"C_WorkDate", COL_CHAR, d_workDate, sizeof(d_workDate), &len,
//					"L_InTime", COL_LONG, &d_intime, sizeof(LONG), &len,		// 출근시간
//					"L_OutTime", COL_LONG, &d_outtime, sizeof(LONG), &len,		// 퇴근시간
//					"L_WT1Time", COL_LONG, &d_wt1time, sizeof(LONG), &len,		// 기본근무
//					"L_WT2Time", COL_LONG, &d_wt2time, sizeof(LONG), &len,		// 조기근무
//					"L_WT3Time", COL_LONG, &d_wt3time, sizeof(LONG), &len,		// 연장근무
//					"L_WT4Time", COL_LONG, &d_wt4time, sizeof(LONG), &len,		// 야간근무
//					"L_WT5Time", COL_LONG, &d_wt5time, sizeof(LONG), &len,		// 휴일근무
//					"L_WT6Time", COL_LONG, &d_wt6time, sizeof(LONG), &len		// 초과근무
//					);
//
//	while (retVal == RSP_OK)
//	{
//		ZeroMemory(inTime, sizeof(inTime));
//		ZeroMemory(outTime, sizeof(outTime));
//
//		retVal = theApp.udb.dbFetchGet();
//		if (retVal == RSP_OK)
//		{
//			nTime = 0;
//			ConvHHMMfromMinute2(inTime, d_intime);
//			ConvHHMMfromMinute2(outTime, d_outtime);
//
//TRACE2("inTime : %s, outTime : %s\n", inTime, outTime);
//
//			if (strlen(inTime) == 0 && strlen(outTime) == 0)   
//				continue;
//			
//			DecrytoString(regno, d_unique);
//			
//			str = regno;
//			str += "|";
//			str += d_workDate;
//			str += "|";
//			str += inTime;
//			str += "|";
//			str += outTime;
//			str += "||";
//			str2.Format("%d", d_wt2time + d_wt3time + d_wt4time + d_wt6time);
//			str += str2;
//			str += "|";
//			nTime = d_wt2time + d_wt3time + d_wt4time + d_wt6time - 60; // 공제시간 60분
//			if (nTime <0)
//			{
//				nTime = 0;
//			}
//			if (nTime > 240 )
//			{
//				nTime = 240;  // 4시간 이상이면 4시간.
//			}
//			str2.Format("%d", nTime);
//			str += str2;
//			str += "\r\n";
//
//			WriteFile(hwFile, str, str.GetLength(), &dwActBytes, NULL);
//		}
//	}
//	theApp.udb.dbFetchEnd();
//
//	CloseHandle(hwFile);
	return true;
}

void CMainFrame::ClientRecvData() 
{
	char chTmp[1024];
	char chLength[9];
	
	iRecvLen = m_pClientSocket->Receive(&recvData[iTotalRecvLen], sizeof(recvData) - iTotalRecvLen);
	
	if(iRecvLen > 0)
	{
		iTotalRecvLen += iRecvLen;
		//최소한 8바이트를 받아야 전체 길이를 체크를 할 수있다.
		if(iRecvLen >= 8)
		{
			sprintf(chLength, "%.8s", &recvData[0]);
			int iLength = atoi(chLength);
			if(iTotalRecvLen >= iLength)
			{
				recvData[iTotalRecvLen] = 0x00;
				
				CString m_recvdata = &recvData[0];
				sprintf(chTmp, "%s Recv Data OK!!!!", m_recvdata);
				
				message_output(chTmp);
				
				//send
				ParsingReq(m_pClientSocket, (TCHAR *)recvData);
				//m_pClientSocket->Send(recvData, iRecvLen);
				iRecvLen = 0;
			}
			else
			{				
				message_output("Recving Data !!!!");			
			}
		}
		else
		{			
			message_output("Recving Data !!!!");
		}
	}
	else
	{
		message_output("Length 0 Recv !!!!");		
	}
	//클라이언트 소켓종료
	ClientClose();
}

void CMainFrame::ClientClose()
{
	//타이머 종료
	if(m_iTimer == CLIENT_SOCKET_TIMER)
		m_iTimer = KillTimer(CLIENT_SOCKET_TIMER);
	
	//클라이언트 종료
	if(m_pClientSocket)
	{
		m_pClientSocket->Close();
		delete m_pClientSocket;
		m_pClientSocket = NULL;
		message_output("Client Close!!!!!");
		UpdateData(FALSE);
		
		iRecvLen = 0;
		iTotalRecvLen = 0;
	}
}

void CMainFrame::ClientSetTimer()
{	
	m_iTimer = SetTimer(CLIENT_SOCKET_TIMER, 60000, NULL);
}

void CMainFrame::ClientKillTimer()
{	
	if(m_iTimer == CLIENT_SOCKET_TIMER)
		m_iTimer = KillTimer(CLIENT_SOCKET_TIMER);
}

void CMainFrame::SaveFileWorkResult()
{
	SYSTEMTIME st;
	GetLocalTime(&st);

	CString strPath;
	char workinfo[2048];
	char d_unique[SIZE_UNIQUEID + 1];		long l_unique;
	char d_name[SIZE_NAME + 1];				long l_name;
	char d_date[SIZE_DATETIME + 1];			long l_date;
	long d_intime;							long l_intime;
	long d_outtime;							long l_outtime;
	long d_early;							long l_early;
	long d_late;							long l_late;
	long d_night;							long l_night;
	long d_holiday;							long l_holiday;
	long d_over;							long l_over;
	long allowtime = 0;
//	long d_deducttime[6];					long l_deducttime[6];
	char sIntime[5], sOuttime[5], sAllowTime[5];

	CString strQ;
	strQ.Format("where C_WorkDate = '%04d%02d%02d'", st.wYear, st.wMonth, st.wDay);

	
	BYTE retVal = theApp.udb.dbFetchRead("wWorkResult", 10, strQ,
		"C_Unique", COL_VCHAR, d_unique, sizeof(d_unique), &l_unique,
		"C_Name", COL_VCHAR, d_name, sizeof(d_name), &l_name,
		"C_WorkDate", COL_VCHAR, d_date, sizeof(d_date), &l_date,
		"L_InTime", COL_LONG, &d_intime, sizeof(LONG), &l_intime,			//출근시간
		"L_OutTime", COL_LONG, &d_outtime, sizeof(LONG), &l_outtime,		//퇴근시간		
		"L_WT2Time", COL_LONG, &d_early, sizeof(LONG), &l_early,			//조기근무
		"L_WT3Time", COL_LONG, &d_late, sizeof(LONG), &l_late,				//연장근무
		"L_WT4Time", COL_LONG, &d_night, sizeof(LONG), &l_night,			//야간근무
		"L_WT5Time", COL_LONG, &d_holiday, sizeof(LONG), &l_holiday,		//휴일근무
		"L_WT6Time", COL_LONG, &d_over, sizeof(LONG), &l_over				//초과근무
// 		"L_DeductTime1", COL_LONG, &d_deducttime[0], sizeof(LONG), &l_deducttime[0],
// 		"L_DeductTime2", COL_LONG, &d_deducttime[1], sizeof(LONG), &l_deducttime[1],
// 		"L_DeductTime3", COL_LONG, &d_deducttime[2], sizeof(LONG), &l_deducttime[2],
// 		"L_DeductTime4", COL_LONG, &d_deducttime[3], sizeof(LONG), &l_deducttime[3],
// 		"L_DeductTime5", COL_LONG, &d_deducttime[4], sizeof(LONG), &l_deducttime[4],
// 		"L_DeductTime6", COL_LONG, &d_deducttime[5], sizeof(LONG), &l_deducttime[5]		
		);		//

	while(retVal == RSP_OK)
	{
		memset(&d_unique, 0x00, sizeof(d_unique));
		memset(&d_name, 0x00, sizeof(d_name));
		memset(&d_date, 0x00, sizeof(d_date));

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			//출근시간
			ConvHHMMfromMinute2(sIntime, d_intime);
			//퇴근시간
			ConvHHMMfromMinute2(sOuttime, d_outtime);

			allowtime = (d_early + d_late + d_night + d_over + d_holiday);// - (d_deducttime[1] + d_deducttime[2] + d_deducttime[3] + d_deducttime[4] + d_deducttime[5]);
			ConvHHMMfromMinute2(sAllowTime, allowtime);

			strPath.Format("%s\\%s%s%s", sc.NeisSavePath, "Export_", d_date, ".txt");
			
			sprintf(workinfo, "%s,%s,%s,%04s,%04s,%04s\r\n", d_unique, d_name, d_date, sIntime, sOuttime, sAllowTime);

			WriteOutputFile(strPath.GetBuffer(0), workinfo);		
		}
	}
	theApp.udb.dbFetchEnd();	
	
}

void CMainFrame::WriteToSidoFile(CString strYesterDay)
{
	
	SYSTEMTIME st;
	GetLocalTime(&st);
	
	CString strPath;
	char workinfo[2048];
	char d_unique[SIZE_UNIQUEID + 1];		long l_unique;
	char d_name[SIZE_NAME + 1];				long l_name;
	char d_date[SIZE_DATETIME + 1];			long l_date;
	long d_intime;							long l_intime;
	long d_outtime;							long l_outtime;
	long d_early;							long l_early;
	long d_late;							long l_late;
	long d_night;							long l_night;
	long d_holiday;							long l_holiday;
	long d_over;							long l_over;
	long allowtime = 0;
	long totime = 0;
	long d_realtime;						long l_realtime;
	//	long d_deducttime[6];					long l_deducttime[6];
	char sIntime[5], sOuttime[5], sAllowTime[5];
	
	CString strQ;
	//strQ.Format("where C_WorkDate = '%04d%02d%02d'", st.wYear, st.wMonth, st.wDay);
	strQ.Format("where C_WorkDate = '%s'", strYesterDay);
	
	
	BYTE retVal = theApp.udb.dbFetchRead("wWorkResult", 11, strQ,
		"C_Unique", COL_VCHAR, d_unique, sizeof(d_unique), &l_unique,
		"C_Name", COL_VCHAR, d_name, sizeof(d_name), &l_name,
		"C_WorkDate", COL_VCHAR, d_date, sizeof(d_date), &l_date,
		"L_InTime", COL_LONG, &d_intime, sizeof(LONG), &l_intime,			//출근시간
		"L_OutTime", COL_LONG, &d_outtime, sizeof(LONG), &l_outtime,		//퇴근시간
		"L_WT1Time", COL_LONG, &d_realtime, sizeof(LONG), &l_realtime,		//근무시간
		"L_WT2Time", COL_LONG, &d_early, sizeof(LONG), &l_early,			//조기근무
		"L_WT3Time", COL_LONG, &d_late, sizeof(LONG), &l_late,				//연장근무
		"L_WT4Time", COL_LONG, &d_night, sizeof(LONG), &l_night,			//야간근무
		"L_WT5Time", COL_LONG, &d_holiday, sizeof(LONG), &l_holiday,		//휴일근무
		"L_WT6Time", COL_LONG, &d_over, sizeof(LONG), &l_over				//초과근무
		);		
	
	while(retVal == RSP_OK)
	{
		memset(&d_unique, 0x00, sizeof(d_unique));
		memset(&d_name, 0x00, sizeof(d_name));
		memset(&d_date, 0x00, sizeof(d_date));
		
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			CString strUnique = "", strWorkDate = "";
			strUnique.Format("%s", d_unique);
			strWorkDate.Format("%s", d_date);
			
			//출근시간
			ConvHHMMfromMinute2(sIntime, d_intime);
			//퇴근시간
			ConvHHMMfromMinute2(sOuttime, d_outtime);
			
			allowtime = (d_early + d_late + d_night + d_over + d_holiday);		// - (d_deducttime[1] + d_deducttime[2] + d_deducttime[3] + d_deducttime[4] + d_deducttime[5]);
			ConvHHMMfromMinute2(sAllowTime, allowtime);
			
			strPath.Format("%s\\%s%s%s", sc.SidoSavePath, "Export_", d_date, ".txt");
			
			// 총 근무 시간
			totime = (d_realtime + d_early + d_late + d_night + d_over + d_holiday);
			
			sprintf(workinfo, "%s|%0.8s|%0.4s|%0.4s|업무연장|%d|%d\r\n", strUnique, strWorkDate, sIntime, sOuttime, totime, allowtime);
			
			WriteOutputFile(strPath.GetBuffer(0), workinfo);		
		}
	}
	
	if(retVal == RSP_NODATA)
	{
		CString strNodatemsg = "";
		strNodatemsg.Format("[시도행정] 근태정보가 없어서 파일 생성 불가!!!");
		message_output(strNodatemsg);
		
	}
	
	theApp.udb.dbFetchEnd();
}

void CMainFrame::WriteOutputFile(char *szPath, char *szData)
{
	FILE *		fp;
	if((fp = fopen( szPath, "a+b")) != NULL )
	{
		fwrite(szData, strlen(szData), 1, fp);
		fclose( fp );			
	}
}

// MainFrm.cpp : implementation of the CMainFrame class
//

#include "stdafx.h"
#include "AceAccess.h"
#include "MainFrm.h"
#include "AceAccessDoc.h"
#include "AceAccessView.h"
#include "OutLookView.h"

#include "ViewMonitor.h"

#include "ViewVisitor.h"
#include "ViewPeopleCount.h"
#include "ViewEmploye.h"
#include "ViewTerminal.h"
#include "ViewAccess.h"
#include "ViewWork.h"
#include "ViewMapImage.h"
#include "ViewMeal.h"
#include "logondlg.h"
#include "TerminalUserMgrDlg.h"
#include "SetTerminalDlg.h"
#include "SetMCP040Dlg.h"
#include "ConnectServerDlg.h"
#include "ImportUserDlg.h"
#include "ImportLogDlg.h"
#include "SetOptionDlg.h"
#include "MasterRegistDlg.h"
#include "MasterModifyDlg.h"
#include "SetAdminDlg.h"
#include "SetCardLayoutDlg.h"
#include "RegCompanyInfoDlg.h"
#include "RegHolidayDlg.h"
#include "RegAuthorityDlg.h"
#include "RegAntipassbackDlg.h"
#include "LogAuditServerDlg.h"
#include "LogAuditTerminalDlg.h"
#include "GlobalFunc.h"
#include "InfoVisitorDlg.h"
#include "InfoEmployeDlg.h"

#include "SetServerDlg.h"

#include "RegMealpay.h"
#include "MealHistory.h"
#include "OutputMealResult.h"
#include "MealAddCodeDlg.h"
#include "MealAddMealCodeDlg.h"
#include "OutputMealPersonDlg.h"

#include "SetAlarmSchedule.h"

#include "SetRegionAdminDlg.h"

#include "ViewInitMenu.h"


#include "ViewCCTVLive.h"
#ifdef _NVR	

#include "CCTVConfigDlg.h"
#include "CCTVImageDB.h"
#include "CCTVFullRecDlg.h"
#endif //_NVR

#include "SetNecessityTabDlg.h"

#include <tlhelp32.h>   // Toolhelp 32

// Win95 functions
typedef BOOL (WINAPI *PROCESSWALK)(
								   HANDLE hSnapshot,    
								   LPPROCESSENTRY32 lppe
								   );

typedef HANDLE (WINAPI *CREATESNAPSHOT)(
										DWORD dwFlags, 
										DWORD th32ProcessID
										); 

#include "HTMLhelp.h"		// HTML Help API Header

#include "InfoTerminalDlg.h"
#include "DVRConfigDlg.h"	//DVR

#include "SyncTerminalDlg.h"
#include "CreateFpCardDlg.h"
#include "LogAccessDlg.h"
#include "LogAdminLogonDlg.h"
#include "ACTimezoneDlg.h"
#include "ACAccessTimeDlg.h"
#include "ACAccessAreaDlg.h"
#include "ACAccessGroupDlg.h"
#include "AceAccessView.h"
#include "LogSearchMainDlg.h"
#include "MapSetTerminalDlg.h"
#include "MapSetDrawingDlg.h"
#include "NoticeDlg.h"
#include "FindItemDlg.h"
#include "PrePrintView.h"
#include "DataQueryDlg.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "LogMapEventDlg.h"
#include "SetWiegandInDlg.h"
#include "SetWiegandOutDlg.h"
#include "RegWorkShiftDlg.h"
#include "RegWorkTypeDlg.h"
#include "SetEmployeWorkDlg.h"
#include "RegPayMoneyDlg.h"
#include "SetSpecialShiftDlg.h"
#include "ExecWorkProcessDlg.h"
#include "ExecWorkSummaryDlg.h"

#include "ModifyWorkResultDlg.h"

#include "OutputPeriodResultDlg.h"
#include "OutputPersonResultDlg.h"

#include "OutputWorkStateDlg.h"
#include "OutputExceptRecordDlg.h"
#include "ModifyWorkSummaryDlg.h"
#include "OutputPeriodSummaryDlg.h"
#include "OutputPersonSummaryDlg.h"

#include "ShiftGroupDlg.h"
#include "AccessShiftScheduleDlg.h"
#include "TransWorkResultDlg.h"

#include "UserFileDownloadDlg.h"
#include "MakeLogFileDlg.h"
#include "MergeLogFileDlg.h"
#include "ViewBlacklist.h"
#include "ChangeRemotePasswd.h"

#include "BranchUserDlg.h"
#include "InactiveUserDlg.h"
#include "SearchMethodDlg.h"

// External Controller Interlock
#include "ViewExternalControl.h"

#include "SynchCenterDlg.h"
#include "SearchUserDlg.h"
#include "SetDatabaseConfigDlg.h"
//Mobile Key
#include "SetMobileKeyDlg.h"
#include "MobileKeyManageDlg.h"

#include "SetDatabaseConfigDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

extern System_Config	sc;
extern int	_dberr;

// TailGate를 위한 메시지
#define WM_USER_INIT			WM_USER+9
#define WM_USER_READY			WM_USER+10
#define WM_USER_ADD				WM_USER+11
#define WM_USER_PROGRESS		WM_USER+12
#define WM_USER_PLAY			WM_USER+13
#define WM_USER_STOP			WM_USER+14
#define WM_USER_NO_FILE			WM_USER+15
#define WM_USER_NO_RESPONSE		WM_USER+16
#define WM_USER_LOCAL			WM_USER+17
#define WM_USER_CLOSE			WM_USER+18

BYTE _thdrun;
UINT ConnectManagerThdFunc(LPVOID pParam);

#define ktx_synch_from_center			"Synch from center"


/////////////////////////////////////////////////////////////////////////////
// CMainFrame

IMPLEMENT_DYNCREATE(CMainFrame, CFrameWnd)

BEGIN_MESSAGE_MAP(CMainFrame, CFrameWnd)
	//{{AFX_MSG_MAP(CMainFrame)
	ON_MESSAGE(UM_SOCKET_CLOSE, OnSocketClose)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_CREATE()
	ON_WM_SYSCOLORCHANGE()
	ON_WM_CLOSE()
	ON_COMMAND(IDM_TRAYICON, OnMenuTrayicon)
	ON_COMMAND(IDM_ACTIVE, OnMenuActive)
	ON_COMMAND(IDM_SET_TERMINAL, OnMenuSetterminal)
	ON_COMMAND(IDM_FW_DOWNLOAD, OnMenuFwDownload)
	ON_COMMAND(IDM_USER_DOWNLOAD, OnMenuUserDownload)
	ON_COMMAND(IDM_MASTER_MODIFY, OnMasterModify)
	ON_COMMAND(IDM_SET_ADMIN, OnSetAdmin)
	ON_COMMAND(IDM_REG_HOLIDAY, OnRegHoliday)
	ON_COMMAND(IDM_REG_AUTHORITY, OnRegAuthority)
	ON_WM_SIZING()
	ON_COMMAND(IDM_EMPLOYE_INSERT, OnEmployeInsert)
	ON_COMMAND(IDM_VISITOR_INSERT, OnVisitorInsert)
	ON_COMMAND(IDM_TERMINAL_INSERT, OnTerminalInsert)
	ON_COMMAND(IDM_EMPLOYE_DELETE, OnEmployeDelete)
	ON_COMMAND(IDM_TERMINAL_DELETE, OnTerminalDelete)
	ON_COMMAND(IDM_VISITOR_DELETE, OnVisitorDelete)
	ON_COMMAND(IDM_MONITOR_INITIAL, OnMonitorInitial)
	ON_COMMAND(IDM_SET_CARDLAYOUT, OnSetCardLayout)
	ON_COMMAND(IDM_CREATE_FPCARD, OnCreateFpCard)
	ON_COMMAND(IDM_RESULT_SEARCH, OnResultSearch)
	ON_COMMAND(IDM_CLIENT_LOG, OnClientLog)
	ON_COMMAND(IDM_AC_TIMEZONE, OnMenuACTimezone)
	ON_COMMAND(IDM_AC_ACCESSTIME, OnMenuACAccessTime)
	ON_COMMAND(IDM_AC_ACCESSAREA, OnMenuACAccessArea)
	ON_COMMAND(IDM_AC_ACCESSGROUP, OnMenuACAccessGroup)
	ON_COMMAND(IDM_AC_DELETE, OnMenuACDelete)
	ON_COMMAND(IDM_AC_DOWNLOAD, OnMenuACDownload)
	ON_COMMAND(ID_FILE_PRINT_PREVIEW, OnFilePrintPreview)
	ON_COMMAND(ID_FILE_PRINT_SETUP, OnFilePrintSetup)
	ON_COMMAND(IDM_TERMINAL_USER_MGR, OnTerminalEmploye)
	ON_COMMAND(ID_FILE_PRINT, OnFilePrint)
	ON_COMMAND(IDM_REG_ANTIPASSBACK, OnRegAntipassback)
	ON_COMMAND(IDM_SET_NECESSITY_FIELD, OnSetNecessityField)
	ON_COMMAND(IDM_REG_COMPANY_INFO, OnRegCompanyInfo)
	ON_COMMAND(IDM_MANAGEMENT_LOG, OnMenuLogManagement)
	ON_COMMAND(IDM_EXIT, OnExit)
	ON_MESSAGE(UM_SAVED_PICTURE_WINDOW_CLOSED, OnSavedPictureWindowClosed)
	ON_COMMAND(IDM_DB_BACKUP, OnMenuDbBackup)
	ON_COMMAND(IDM_MAP_SET_TERMINAL, OnMapSetTerminal)
	ON_COMMAND(IDM_MAP_SET_DRAWING, OnMapSetDrawing)
	ON_COMMAND(IDM_SET_OPTION, OnMenuSetOption)
	ON_COMMAND(IDM_NOTICE_SEND, OnNoticeSend)
	ON_COMMAND(IDM_IMPORT_USER, OnMenuImportUser)
	ON_COMMAND(IDM_SET_PRINT_PAGE, OnMenuSetPrintPage)
	ON_COMMAND(IDM_DATA_QUERY, OnMenuDataQuery)
	ON_COMMAND(IDM_SEARCH_USER, OnMenuSearchUser)
	ON_COMMAND(IDM_SET_WIEGAND_IN, OnSetWiegandIn)
	ON_COMMAND(IDM_SET_WIEGAND_OUT, OnSetWiegandOut)
	ON_COMMAND(IDM_WORKING_TIME_DOWNLOAD, OnMenuWorkingTimeDownload)
	ON_COMMAND(IDM_MAP_EVENT_LOG, OnMapEventLog)
	ON_COMMAND(IDM_IMPORT_LOG, OnMenuImportLog)
	ON_COMMAND(IDM_HELP, OnMenuProgramHelp)
	ON_COMMAND(IDM_REG_PAYMONEY, OnRegPayMoney)
	ON_COMMAND(IDM_REG_WORK_TYPE, OnRegWorkType)
	ON_COMMAND(IDM_REG_WORK_SHIFT, OnRegWorkShift)
	ON_COMMAND(IDM_SET_EMPLOYE_WORK, OnSetEmployeWork)
	ON_COMMAND(IDM_SET_SPECIAL_SHIFT, OnSetSpecialShift)
	ON_COMMAND(IDM_EXEC_WORK_PROCESS, OnExecWorkProcess)
	ON_COMMAND(IDM_MODIFY_WORK_RESULT, OnModifyWorkResult)
	ON_COMMAND(IDM_OUTPUT_PERIOD_RESULT, OnOutputPeriodResult)
	ON_COMMAND(IDM_OUTPUT_PERSON_RESULT, OnOutputPersonResult)
	ON_COMMAND(IDM_OUTPUT_WORK_STATE, OnOutputWorkState)
	ON_COMMAND(IDM_EXEC_WORK_SUMMARY, OnExecWorkSummary)
	ON_COMMAND(IDM_OUTPUT_PERIOD_SUMMARY, OnOutputPeriodSummary)
	ON_COMMAND(IDM_OUTPUT_PERSON_SUMMARY, OnOutputPersonSummary)
	ON_COMMAND(IDM_MODIFY_WORK_SUMMARY, OnModifyWorkSummary)
	ON_COMMAND(IDM_OUTPUT_EXCEPT_RECORD, OnOutputExceptRecord)
	ON_COMMAND(IDM_GROUP_SHIFT_SETTINS, OnMenuGroupShiftSettins)
	ON_COMMAND(IDM_TRANS_WORK_RESULT, OnTransWorkResult)
	ON_COMMAND(IDM_COMPARE_LOG, OnCompareLog)
	ON_COMMAND(IDM_APP_LINK, OnMenuAppLink)
	ON_COMMAND(IDM_EMERGENCY_RELEASE, OnEmergencyRelease)
	ON_COMMAND(IDM_USERFILE_DOWNLOAD, OnUserFileDownload)
	ON_COMMAND(IDM_MAKE_LOG_FILE, OnMakeLogFile)
	ON_COMMAND(IDM_MERGE_LOG_FILE, OnMergeLogFile)
	ON_COMMAND(IDM_BLACKLIST_DELETE, OnBlacklistDelete)
	ON_COMMAND(IDM_ACCESS_SHIFT_SCHEDULE, OnAccessShiftSchedule)
	ON_COMMAND(IDM_OUTPUT_MEAL_HISTORY, OnOutputMealHistory)
	ON_COMMAND(IDM_SET_MEALPAY, OnMenuSetMealpay)
	ON_COMMAND(IDM_OUTPUT_MEAL_POST, OnOutputMealPost)
	ON_COMMAND(IDM_MEAL_ADD_CODE, OnMealAddCode)
	ON_COMMAND(IDM_MEAL_ADD_MEALCODE, OnMealAddMealcode)	
	ON_WM_TIMER()
	ON_COMMAND(IDM_REG_CENTER, OnRegCenter)
	ON_COMMAND(IDM_CLOCK_MANAGER, OnClockManager)
	ON_COMMAND(IDM_BRANCH_USER, OnBranchUser)
	ON_COMMAND(IDM_INACTIVE_USER, OnInactiveUser)
	ON_COMMAND(IDM_SEARCH_METHOD_EMPLOYE, OnSearchMethodEmploye)
	ON_COMMAND(IDM_EXTERNALCONTROL, OnExternalControl)
	ON_COMMAND(IDM_SEARCH_METHOD_VISITOR, OnSearchMethodVisitor)
	ON_COMMAND(IDM_BLACKLIST_DOWNLOAD, OnBlacklistDownload)
	ON_COMMAND(IDM_SET_TERMINAL_SHUTDOWN, OnSetTerminalShutdown)
	ON_COMMAND(IDM_RELEASE_TERMINAL_SHUTDOWN, OnReleaseTerminalShutdown)
	ON_COMMAND(IDM_SET_REGION_ADMIN, OnSetRegionAdmin)
	ON_COMMAND(IDM_OUTPUT_MEAL_PERSON, OnOutputMealPerson)
	ON_COMMAND(IDM_SYNCH_CENTER, OnSynchCenter)
#ifdef _NVR
	ON_COMMAND(IDM_CCTVLIVE_CONFIG, OnCCTVLiveConfig)
	ON_COMMAND(IDM_CCTVLIVE_IMAGEDB, OnCCTVLiveImageDB)
	ON_COMMAND(IDM_CCTVLIVE_FULLREC, OnCCTVLiveFullRec)
	ON_MESSAGE(UM_CCTVRECVIEWER_WINDOW_CLOSED, OnCCTVRecViewerClosed)
#endif

//DVR
	ON_COMMAND(IDM_DVR_CONFIG, OnDVRConfig)
//~DVR

//Mobile Key
	ON_COMMAND(IDM_SET_MOBILEKEY, OnSetMobileKey)
	ON_COMMAND(IDM_MOBILEKEY_BATCH, OnMobilekeyBatch)

	ON_COMMAND(IDM_SET_DATABASE_CONFIG, OnSetDatabaseConfig)

	//}}AFX_MSG_MAP
	ON_MESSAGE(UM_TOOLFOLDOPEN		,OnToolFoldOpen)
	ON_MESSAGE(UM_MESSAGEBOX,	OnMessageBox)

END_MESSAGE_MAP()
		
static UINT indicators[] =
{
	ID_SEPARATOR,           // status line indicator
	ID_INDICATOR_CAPS,
	ID_INDICATOR_NUM,
	ID_INDICATOR_SCRL,
};

UINT ConnectManagerThdFunc(LPVOID pParam)
{
	CMainFrame * pMain = (CMainFrame *)pParam;

	_thdrun = 1;

	while(_thdrun)
	{
		if(_dberr == 2) 
		{
//			if(DBReconnection()) _dberr = 0;
		}
		Sleep(1000);
	}

	AfxEndThread(0, TRUE);
	return 0;
}

/////////////////////////////////////////////////////////////////////////////
// CMainFrame construction/destruction
CMainFrame::CMainFrame()
{
	m_pTopDlg = NULL;
	m_DlgFlag = 0;
	m_TrayIcon = NULL;
	m_bTray = FALSE;
	sc.cid = 0;
	m_pSavedPicDlg = NULL;
	m_pTemplate = NULL;
	m_bPrintPreview = false;


	memset(m_viewIndex, 0, sizeof m_viewIndex);
	
#ifdef _NVR
	m_pCCTVEventRecDlg = NULL;		//hwang
	m_IsNvrRun = FALSE;
	m_IsNvrLicense = FALSE;
#endif	//_NVR
}

CMainFrame::~CMainFrame()
{
	DisconnectServer();
	theApp.pSocket->UnRegisterWnd(m_hWnd);
	if(theApp.pSocket) delete theApp.pSocket;
	//delete m_pFindItemDlg;
}


LRESULT CMainFrame::OnSocketClose(BYTE* rcvBuf, long rcvLen)
{
	sc.cid = 0;
	theApp.pSocket->Close();

	// 단말기 모두 단절 표시
	((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->SetTerminalStatus('C', 0, NULL, 0, NULL, NULL, NULL);


	// 접속 끊김 갱신위함 2007.09.20
	ChangeClientTitle();

	if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RELOGON), MB_YESNO) == IDYES)
	{
		ConnectServer();


#ifdef _NVR		
		//hwang : 추후 NVR 라이센스 체크
		((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->StartLive(TRUE);
		//~hwang
#endif
	}

	return 0;
}

LRESULT CMainFrame::OnSocketReceive(BYTE* rcvBuf, long rcvLen)
{
	PACKET_HEADER	ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	UpdateData(TRUE);

	switch(ph.Command)
	{
		case CMD_REQUEST_CLIENTLOGON:// Svr LogOn
		{
			memcpy(&ph, rcvBuf, BLOCKHEADSIZE);
			if(ph.ErrorCode[0] == '0') // No Error
			{
				if(ph.Param2 == 0)
				{
					AfxMessageBox("UNIS_Temp is not working... Check please...");
					Sleep(2000);  // Popup 재발생 막음
				}
				sc.cid = (BYTE)ph.ClientID;
				if(ph.ExtraDataLen > 0) // Server Version
				{
					strncpy(theApp.m_szSvrVersion, (char*)&rcvBuf[BLOCKHEADSIZE], min(ph.ExtraDataLen, SIZE_APP_VERSION));
				}
				
				// Require Terminal Info
				SendRequireTerminalInfo();
			}
			else // Error
			{
				sc.cid = 0;
				AfxMessageBox("Server Logon Fail !!!");
				theApp.pSocket->Close();
			}
			ChangeClientTitle();
			break;
		}
		case CMD_NOTIFY_CLIENTLOGOFF:// Svr Close
		{
			sc.cid = 0;
			theApp.pSocket->Close();

			// 단말기 모두 단절 표시
			((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->SetTerminalStatus('C', 0, NULL, 0, NULL, NULL, NULL);

			ChangeClientTitle();

			if(AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RELOGON), MB_YESNO) == IDYES)
			{
				ConnectServer();

#ifdef _NVR
//hwang : 추후 NVR 라이센스 체크
				((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->StartLive(TRUE);
				//~hwang
#endif
			}
			break;
		}
		case CMD_REQUEST_TERMINALLIST_2:
		{
			SendRequireClientInfo();
			break;
		}
		case CMD_REQUEST_PICTURE:
		{
			CString strEventTime, strUserName;
			memcpy(&ph, rcvBuf, BLOCKHEADSIZE);
			if(ph.ExtraDataLen)
			{
				BYTE PictureData[SIZE_PICTURE_BUFF] = {0,};
				if(IsValidPicture(&rcvBuf[BLOCKHEADSIZE], ph.ExtraDataLen))
				{
					memcpy(PictureData, &rcvBuf[BLOCKHEADSIZE], ph.ExtraDataLen);
					if(m_pSavedPicDlg)
					{
						m_pSavedPicDlg->InitImage((BYTE*)PictureData);
						m_pSavedPicDlg->ShowWindow(SW_SHOW);
					}
				}
			}
			break;
		}
		case CMD_BROADCAST_SYNCH_DATA:
		{
			if(ph.ClientID == sc.cid) return 0L;	// 본인것 제외
			// View가 존재하는것들은 View에서 처리함.
			switch(ph.Param1)
			{
				case JOB_CLASS_CONFIG:
				{
					CString str;
					long	changeID, len;
					char	changeName[SIZE_NAME + 1] = {0,};
					memcpy(&changeID, ph.Param3, sizeof(long));
					if(changeID <= 0) strcpy(changeName, theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN));
					else
					{
						theApp.udb.dbRecordRead("tUser", 1, str,
								"C_Name", COL_VCHAR, changeName, sizeof changeName, &len);
					}
					CString strFormat = theApp.multiLang->GetTextItem(TDF_CHANGE_SERVER_CONFIG);
					if(strFormat.GetLength() > 0)
					{
						str.Format(strFormat, Val2Str(changeID, sc.uidCipher), changeName);
					}
					else
					{
						str.Format("[%s : %s] Changed Server_Config. Please restart program!!!", Val2Str(changeID, sc.uidCipher), changeName);
					}
					char *pMsg = (char*)malloc(str.GetLength()+1);
					strcpy(pMsg, str);
					PostMessage(UM_MESSAGEBOX, 0, (LPARAM)pMsg);
					DBGetServerConfig();
					theApp.InitializeFastSearchEngine();
				}	break;
				case JOB_CLASS_MAIL:
				{
					CString str;
					long	changeID, len;
					char	changeName[SIZE_NAME + 1] = {0,};
					memcpy(&changeID, ph.Param3, sizeof(long));
					if(changeID <= 0) strcpy(changeName, theApp.multiLang->GetTextItem(TDS_MASTER_ADMIN));
					else
					{
						theApp.udb.dbRecordRead("tUser", 1, str,
								"C_Name", COL_VCHAR, changeName, sizeof changeName, &len);
					}
					CString strFormat = theApp.multiLang->GetTextItem(TDF_CHANGE_MAIL_CONFIG);
					if(strFormat.GetLength() > 0)
					{
						str.Format(strFormat, Val2Str(changeID, sc.uidCipher), changeName);
					}
					else
					{
						str.Format("[%s : %s] Changed Mail_Config.", Val2Str(changeID, sc.uidCipher), changeName);
					}
					char *pMsg = (char*)malloc(str.GetLength()+1);
					strcpy(pMsg, str);
					PostMessage(UM_MESSAGEBOX, 0, (LPARAM)pMsg);
				}	break;
				case JOB_CLASS_DBBACKUP:
					theApp.udb.dbDisconnect();
					theApp.udb.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
					break;
				case JOB_CLASS_ACCESS:
					CreateRestrictAccessGroupList(sc.listAccess);
					break;
				case JOB_CLASS_OFFICE:
					CreateCodeNameList(sc.listOffice, "cOffice");
					break;
				case JOB_CLASS_POST:
					CreateCodeNameList(sc.listPost, "cPost");
					break;
				case JOB_CLASS_STAFF:
					CreateCodeNameList(sc.listStaff, "cStaff");
					break;
				case JOB_CLASS_HOLIDAY:
					CreateCodeNameList(sc.listHoliday, "cHoliday");
					break;
				case JOB_CLASS_AUTHORITY:
					CreateCodeNameList(sc.listAuthority, "cAuthority");
					break;
				case JOB_CLASS_MONEY:
					if(sc.bUnisWork)
					{
						CreateCodeNameList(sc.listMoney, "tMoney", CNTYPE_MONEY);
					}
					else
					{
						CreateCodeNameList(sc.listMoney, "tMoney");
					}
					break;
				case JOB_CLASS_ANTIPASSBACK:
					CreateCodeNameList(sc.listPassback, "cPassback");
					break;
				case JOB_CLASS_FINGERPRINT:
					AfxBeginThread((AFX_THREADPROC)CreateFingerDataList, this, THREAD_PRIORITY_BELOW_NORMAL);
					break;
			}
			UpdateRegistCode(ph.Param1, ph.Param2, ""); // 삽입외는 View  정보  다시 로딩하여 데이타 일치시킴
			break;
		}
		case CMD_BYPASS_TO_IBOX:
		{	
			int size = 0;
			int ret = 0;
			int nChannel = ph.Param3[2]; // 0 ~ 3

			CString strCaption;
			//strCaption.Format("wmPlayer%d", nChannel);
			strCaption.Format("wmPlayer");
			HWND hWMP = ::FindWindow(NULL, strCaption);
			memcpy(&ph, rcvBuf, BLOCKHEADSIZE);
			COPYDATASTRUCT cds; memset(&cds, 0, sizeof(COPYDATASTRUCT));

			KillTimer(nChannel);
			
			IBOX_MOVIE_PROGRESS mvProgress;
			mvProgress.CurrentBlock = 0;
			mvProgress.TotalBlock = 0;
			memcpy(mvProgress.szPath, m_szMoviePath[nChannel], MAX_PATH);
			cds.cbData = sizeof(IBOX_MOVIE_PROGRESS);
			cds.lpData = (PVOID)&mvProgress;

			if(!memcmp(ph.ErrorCode, "0000", 4))
			{
				if(ph.Param2 == 0) 
				{
					// 첫번째 데이터
					cds.dwData = WM_USER_ADD;
					if(::IsWindow(hWMP)) 
					{
						::SendMessage(hWMP, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
					}

					CreateDirectoryWithFullPath(m_szMovieDir[nChannel]);
					m_mvSize[nChannel] = 0;
				}

				// Save File
				FILE* fps = fopen(m_szMoviePath[nChannel], "a+b");
				if(fps)
				{
					if(ph.ExtraDataLen > 0)
					{
						fseek(fps, 0, SEEK_END);
						size = ftell(fps);
						ret = fwrite(&rcvBuf[BLOCKHEADSIZE], ph.ExtraDataLen, 1, fps);
						fclose(fps);
						m_mvSize[nChannel] += ph.ExtraDataLen;
					}
				}

				if(ph.Param1 == ph.Param2+1)
				{
					// 마지막

				}
				else
				{

					ph.ClientID = sc.cid;
					ph.Param2 = ph.Param2 + 1;
					//ph.TerminalID = atoi(strTerminalID);
					ph.ExtraDataLen = 0;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = 0;
					theApp.pSocket->SendPacket(ph);
					SetTimer(nChannel, TRANS_TIMEOUT, NULL);
				}
				
				mvProgress.CurrentBlock = ph.Param2;
				mvProgress.TotalBlock = ph.Param1;
				memcpy(mvProgress.szPath, m_szMoviePath[nChannel], MAX_PATH);
				cds.cbData = sizeof(IBOX_MOVIE_PROGRESS);
				cds.lpData = (PVOID)&mvProgress;
				cds.dwData = WM_USER_PROGRESS;
				
				if(::IsWindow(hWMP)) 
				{
					::SendMessage(hWMP, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
				}
			}
			else
			{
				// 해당 파일을 찾을수 없음
#ifdef _DEBUG
				message_output("해당 파일을 찾을수 없음");
#endif

				if(!memcmp(ph.ErrorCode, "1010", 4))
				{
					cds.dwData = WM_USER_NO_RESPONSE;
					if(::IsWindow(hWMP)) 
					{
						::SendMessage(hWMP, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
					}
				}

				if(!memcmp(ph.ErrorCode, "3001", 4))
				{
					cds.dwData = WM_USER_NO_FILE;
					if(::IsWindow(hWMP)) 
					{
						::SendMessage(hWMP, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
					}
				}
			}
			break;
		}
		case 0x72: //create 2012-04-03 by kyc
		{	
			m_bIsImageDownload=TRUE;

			int size = 0;
			int ret = 0;
			int nChannelID = ph.Param3[2]; // 0 ~ 3

			memcpy(&ph, rcvBuf, BLOCKHEADSIZE);
			KillTimer(nChannelID);
			
			IBOX_MOVIE_PROGRESS mvProgress;
			mvProgress.CurrentBlock = 0;
			mvProgress.TotalBlock = 0;
			memcpy(mvProgress.szPath, m_szMoviePath[nChannelID], MAX_PATH);

			if(!memcmp(ph.ErrorCode, "0000", 4))
			{
				if(ph.Param2 == 0) // current block
				{
					CreateDirectoryWithFullPath(m_szMovieDir[nChannelID]);
					m_mvSize[nChannelID] = 0;
				}

				// Save File
				FILE* fps = fopen(m_szMoviePath[nChannelID], "a+b");
				if(fps)
				{
					if(ph.ExtraDataLen > 0)
					{
						fseek(fps, 0, SEEK_END);
						size = ftell(fps);
						ret = fwrite(&rcvBuf[BLOCKHEADSIZE], ph.ExtraDataLen, 1, fps);
						m_mvSize[nChannelID] += ph.ExtraDataLen;
						m_rcvBlock ++;
					}
					else
					{
						int a = 0;  // 삭제할것 
					}
					fclose(fps);
				}


				if(ph.Param1 == ph.Param2+1)
				{
					// 마지막
					m_nCompleteCount++;
					if(m_nCompleteCount>3)
					{
						m_bIsImageDownload=FALSE;

						m_nCompleteCount=0;
						if(m_ImageLoadTerminalList.GetCount() > 0)
							CheckRequestPictureToIBox();
					}

				}
				else
				{

					ph.ClientID = sc.cid;
					ph.Param2 = ph.Param2 + 1; // current block
					//ph.TerminalID = atoi(strTerminalID);
					ph.ExtraDataLen = 0;
					ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
					ph.ExtraCheckSum = 0;
					theApp.pSocket->SendPacket(ph);
					SetTimer(nChannelID, TRANS_TIMEOUT, NULL);
				}
				
				mvProgress.CurrentBlock = ph.Param2;
				mvProgress.TotalBlock = ph.Param1;
				memcpy(mvProgress.szPath, m_szMoviePath[nChannelID], MAX_PATH);
			}
			else
			{
				// 해당 파일을 찾을수 없음
				m_bIsImageDownload=FALSE;
				if(!memcmp(ph.ErrorCode, "1010", 4))
				{
					//WM_USER_NO_RESPONSE;					
				}

				if(!memcmp(ph.ErrorCode, "3001", 4))// WM_USER_NO_FILE;					
				{
					m_nCompleteCount++;
					if(m_nCompleteCount>3)
					{
						m_bIsImageDownload=FALSE;
						m_nCompleteCount=0;
						if(m_ImageLoadTerminalList.GetCount() > 0)
							CheckRequestPictureToIBox();
					}
				}
			}
			break;
		}
		case 0xA7: // 서버 NVR 라이센스 정보
		{

#ifndef _NVR
			return 0;
#else
			CString strWarningMsg; 
			CString strLock;
			strWarningMsg = "";

			BOOL bUsbLock = ph.Param3[1];
			BOOL bEvaluation = ph.Param3[2];
			BOOL bExpire = ph.Param3[3];

			strWarningMsg.Format("");

			m_IsNvrLicense = TRUE;

			// 라이센스는 서버 우선으로 동작한다.
			if(bUsbLock == TRUE)	//서버에 USB 락이 있다면
			{
				if(strcmp(sc.unisServerIP, "127.0.0.1") == 0)
				{
					m_IsNvrLicense = TRUE;
					strWarningMsg.Format("");					
				}
				else	//UNIS 서버와 물리적으로 다른위치라면	
				{
					if(theApp.GetUSBLockString(strLock))		
					{
						sc.NvrLicense.LicenseFlag.UsbLock = theApp.CompareUSBLockKey(strLock, "u_n");
						
						if(sc.NvrLicense.LicenseFlag.UsbLock == TRUE)
						{
							m_IsNvrLicense = TRUE;
							strWarningMsg.Format("");
						}
						else
						{
							m_IsNvrLicense = FALSE;
							strWarningMsg.Format("This version doesn't have NVR license");
						}
					}
					else
					{
						m_IsNvrLicense = FALSE;
						strWarningMsg.Format("This version doesn't have NVR license");
					}
				}		
			}
			else if(bEvaluation == TRUE)
			{
				// Evaluation 라이센스
				if(ph.ExtraDataLen > 0)
				{
					// Evaluation Version으로 동작
					sc.NvrLicense.LicenseFlag.Evaluation = bEvaluation;
					sc.NvrLicense.LicenseFlag.Expire = bExpire;

					NVR_LICENSE_INFO License; memset(&License, 0 ,sizeof(License));
					BYTE bTargetBuf[1024]={0,};
					memcpy(bTargetBuf, &rcvBuf[LEN_HEADER], ph.ExtraDataLen);

					int idx = 0;
					int cryptoCount = ph.ExtraDataLen / 16;
					for(int i=0; i<cryptoCount; i++)
					{
						SeedDecrypt(&bTargetBuf[idx], theApp.pdwRoundKey);
						idx+= 16;
					}		
					memcpy(&License, bTargetBuf, sizeof(NVR_LICENSE_INFO));
					CheckNvrLicense(License);
					return 0;
				}
			}
			else
			{
				// 라이센스 없다
				strWarningMsg.Format("This version doesn't have NVR license");
				m_IsNvrLicense = FALSE;
			}

			((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->UpdateLicenseText(strWarningMsg);
#endif	//
			break;
		}	
	}
	return 0;
}

BOOL CMainFrame::PreCreateWindow(CREATESTRUCT& cs)
{
	if( !CFrameWnd::PreCreateWindow(cs) ) return FALSE;

//	cs.style &= SWP_NOSIZE;
	cs.style |= WS_SYSMENU;
	cs.style |= WS_MINIMIZEBOX;
	cs.style |= WS_MAXIMIZEBOX;

	cs.cx = 1024;
	cs.cy = 768;
	return TRUE;
}

BOOL CMainFrame::OnCreateClient(LPCREATESTRUCT lpcs, CCreateContext* pContext) 
{
	// TODO: Add your specialized code here and/or call the base class

	if (!m_wndSplitter.CreateStatic(this, 1, 2))
	{
		TRACE0("Failed to create splitter window\n");
		return FALSE;
	}
	
	// Outlook bar view. (좌측버튼)
	if (!m_wndSplitter.CreateView(0, 0, RUNTIME_CLASS(COutLookView),
		//CSize(180, 0), pContext))
		CSize(220, 0), pContext))
	{
		TRACE0("Failed to create CGOut\n"); 
		return FALSE;
	}	

	if (!m_wndSplitter.CreateView(0,1, RUNTIME_CLASS(CAceAccessView),
		CSize(90, 0), pContext))
	{
		TRACE0("Failed to create CGOut\n"); 
		return FALSE;
	}	
	return TRUE; //return CFrameWnd::OnCreateClient(lpcs, pContext);
}

int CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct)
{

	if (CFrameWnd::OnCreate(lpCreateStruct) == -1)
		return -1;

	
#ifdef _DEBUG // programming by jwlee. 2013.1.24
//	theApp.m_pIntroDlg = new CPopupIntroDlg(this);
//	theApp.m_pIntroDlg->Create(CPopupIntroDlg::IDD, GetDesktopWindow());
	//theApp.m_pIntroDlg->ShowWindow(SW_SHOW);
#endif
	
	InitStatusBar(indicators,sizeof(indicators)/sizeof(UINT)); 
	EnableDocking(CBRS_ALIGN_ANY);

	InitializeMenu(MakeMenu(IDR_MAINFRAME));
	m_wndMenuBar.EnableDocking(CBRS_ALIGN_ANY);	
	DockControlBar(&m_wndMenuBar,m_dockTop);

	OSVERSIONINFO ov;
	ov.dwOSVersionInfoSize = sizeof(OSVERSIONINFO);
	GetVersionEx(&ov);

	SetStyle(GUISTYLE_2003);

//	if(ov.dwMajorVersion == 6)
//		SetStyle(GUISTYLE_XP);
//	else
//		SetStyle(GUISTYLE_2003);


	WINDOWPLACEMENT *lwp;
	UINT nl;


	if(AfxGetApp()->GetProfileBinary("Window Position", "WP", (LPBYTE*)&lwp, &nl))
	{
		if( lwp->showCmd != SW_SHOWMAXIMIZED )
			lwp->showCmd=SW_SHOWNORMAL; // 
		SetWindowPlacement(lwp);
		delete lwp;
	}


	// 여기서 Modal Dialog띄우면 죽음 다른곳에서 우회해서 띄우삼 : 원인은 찾기 귀찮음
	//Server Connect
//	ConnectServer(); // KKS : 여기서 다얄로그 띄우면 죽는다니깐
	theApp.pSocket->RegisterWnd(m_hWnd);
	// 로그온에 따른 타이틀 변경
	ChangeClientTitle();
	
	m_pSessionThread = AfxBeginThread((AFX_THREADPROC)ConnectManagerThdFunc, this, THREAD_PRIORITY_BELOW_NORMAL/*THREAD_PRIORITY_HIGHEST*/);


/*

		BYTE retVal = theApp.udb.dbExecuteQuery("delete from tPeopleEnter where c_date='2011113' and c_Office='0002'");
		retVal = theApp.udb.dbExecuteQuery("delete from tHourlyCount where c_date='2011113' and c_Office='0002'");
		//retVal = theApp.udb.dbExecuteQuery("delete from tDailyCount where c_date='2011113' and c_Office='0002'");
*/

	//m_pFindItemDlg = new CFindItemDlg(this);
	//m_pFindItemDlg->Create(CFindItemDlg::IDD, GetDesktopWindow());
	//m_pFindItemDlg->ShowWindow(SW_SHOW);

#ifdef _DEBUG
// 피플카운트 웹 가짜 데이터 만들기
/*
#define MAX_BRANCH 16

#define randomize() srand ( (unsigned int) time ( NULL ) )
#define random( min, max ) ((rand() % ((max)-(min)+1)) + (min))

	char	d_Date[SIZE_DATEONLY+1]={0,};
	char	d_Time[SIZE_TIMEONLY+1]={0,};
	
	long	d_Zone = 1;
	long    d_InTotalCount = 0, d_OutTotalCount = 0;
	long	d_InCount = 0, d_OutCount = 0;
	char	d_office[MAX_BRANCH][SIZE_OFFICE_CODE+1];			
	long	l_office[MAX_BRANCH]={0,};
	char	d_create[SIZE_DATETIME+1]={0,};
	long	d_TerminalID[MAX_BRANCH] = {42154774,42152477,42157626,42159007,42158747,42124744,42125662,42127626,
									    42129017,42128777,42174774,42175622,42172447,42179047,42178747,42194774};

	DWORD   dwLen;

	CTime Base(2009, 1, 1, 10, 0, 0);
	//CTime Today = CTime::GetCurrentTime();

	int min[MAX_BRANCH]={200, 100, 20,  100, 50,  100, 1,  1,  50,  1,   1,  1,   1,   1,  1,  1};
	int max[MAX_BRANCH]={400, 300, 100, 150, 200, 400, 50, 80, 190, 100, 30, 110, 190, 40, 20, 100};
	int incratio = 0;
	

	memset(d_office, 0, sizeof(d_office));
	randomize();

	for(int j = 0; j < MAX_BRANCH; j ++)
	{
		CTime Today(2011, 12, 31, 22, 0, 0);
		CTime ProcessDay;
		int idx = 0;
		int oldYear = Base.GetYear();
		int oldMonth = Base.GetMonth();

		l_office[j] = sprintf(d_office[j], "%04d", j+1);

		while(1)
		{
			ProcessDay = Base + CTimeSpan(idx++,0,0,0);

			if(oldYear != ProcessDay.GetYear())
			{
				oldYear = ProcessDay.GetYear();
				if(oldYear == 2010) max[j] += max[j] * 0.1; // 2010년 카운트 10% 증가
				if(oldYear == 2011) max[j] += max[j] * 0.2; // 2011년 카운트 20% 증가
			}

			if(oldMonth != ProcessDay.GetMonth())
			{
				oldMonth = ProcessDay.GetMonth();
				if(oldMonth >= 6 && oldMonth <=9)
					max[j] += max[j] * 0.3; // 2010년 카운트 10% 증가
				else if(oldMonth >= 11 && oldMonth <=12)
					max[j] += max[j] * 0.2; // 2010년 카운트 10% 증가

			}
				
			int sumIn = 0, sumOut = 0;
			
			int add = 0;
			int week = ProcessDay.GetDayOfWeek();
			if(week == 1) add = max[j] * 0.3; // 일요일이면 30% 증가
			else if(week == 7) add = max[j] * 0.2; // 토요일이면 20% 증가
			else if(week == 6) add = max[j] * 0.1; // 금요일이면 20% 증가

			for (int i = 10; i < 22; i ++)
			{
				d_InCount = random(min[j],max[j]) + add;
				d_OutCount = random(min[j],max[j]) + add;

				sumIn += d_InCount;
				sumOut += d_OutCount;

				sprintf(d_Date, "%04d%02d%02d", ProcessDay.GetYear(), ProcessDay.GetMonth(), ProcessDay.GetDay());
				sprintf(d_Time, "%02d%02d%02d", i, 0, 0);
				

				DWORD dwError = theApp.udb.dbRecordWrite("tPeopleEnter", 8,
					"C_Date", COL_CHAR, d_Date, strlen(d_Date),
					"C_Time", COL_CHAR, d_Time, strlen(d_Time),
					"L_TID", COL_LONG, &d_TerminalID[j], sizeof LONG,
					"L_Zone", COL_LONG, &d_Zone, sizeof LONG,
					"L_SensorNo", COL_LONG, &d_Zone, sizeof LONG,
					"L_InCount", COL_LONG, &d_InCount, sizeof LONG,
					"L_OutCount", COL_LONG, &d_OutCount, sizeof LONG,
					"C_Office", COL_VCHAR, d_office[j], strlen(d_office[j]));	

					dwError = theApp.udb.dbRecordWrite("tHourlyCount", 9,
						"C_Date", COL_CHAR, d_Date, strlen(d_Date),
						"L_Time", COL_LONG, &i, sizeof(LONG),
						"C_Office", COL_VCHAR, d_office[j], strlen(d_office[j]),
						"L_TID", COL_LONG, &d_TerminalID[j], sizeof(LONG), // Web Hosting을 위해서 추가됨.
						"L_Zone", COL_LONG, &d_Zone, sizeof(LONG),
						"L_SensorNo", COL_LONG, &d_Zone, sizeof(LONG),
						"L_InCount", COL_LONG, &d_InCount, sizeof(LONG),
						"L_OutCount", COL_LONG, &d_OutCount, sizeof(LONG),
						"C_CreateDate", COL_CHAR, d_create, strlen(d_create));

				if(i == 21)
				{
					dwError = theApp.udb.dbRecordWrite("tDailyCount", 7,
						"C_Date", COL_CHAR, d_Date, strlen(d_Date),
						"L_TID", COL_LONG, &d_TerminalID[j], sizeof LONG,
						"L_Zone", COL_LONG, &d_Zone, sizeof LONG,
						"L_SensorNo", COL_LONG, &d_Zone, sizeof LONG,
						"C_Office", COL_VCHAR, d_office[j], strlen(d_office[j]),
						"L_InCount", COL_LONG, &sumIn, sizeof LONG,
						"L_OutCount", COL_LONG, &sumOut, sizeof LONG);
				}
			}
			if(Today.GetYear() == ProcessDay.GetYear() && Today.GetMonth()==ProcessDay.GetMonth() && Today.GetDay() == ProcessDay.GetDay()) 
				break;
		}

	}
*/
#endif
	return 0;
}

void CMainFrame::OnSysColorChange() 
{
	CFrameWnd::OnSysColorChange();
	GuiDrawLayer::IsThemeXP();
}

BOOL CMainFrame::DestroyWindow()
{
	// TODO: Add your specialized code here and/or call the base class
	WINDOWPLACEMENT wp;
    GetWindowPlacement(&wp);
    AfxGetApp()->WriteProfileBinary("Window Position", "WP", (LPBYTE)&wp, sizeof(wp));

#ifdef _NVR
	m_ClientApi.Stop();
#endif

	return CFrameWnd::DestroyWindow();
}

void CMainFrame::SetStyle(UINT guiStyle)
{
	GuiDrawLayer::m_Style=guiStyle;
	StyleDispl(guiStyle);

	m_wndSplitter.StyleDispl(guiStyle);
	COutLookView* pWnd =(COutLookView*)m_wndSplitter.GetPane(0, 0);
	pWnd->SetStyle(guiStyle);
}

HMENU CMainFrame::MakeMenu(WORD nMenuID)
{
	UINT	nPosition;

	HMENU hMenu = ::LoadMenu(AfxGetInstanceHandle(), MAKEINTRESOURCE(nMenuID));
	HMENU pSub;

	nPosition = 0;
	ModifyMenu(hMenu, nPosition, MF_BYPOSITION | MF_STRING, 0, theApp.multiLang->GetTextItem(TDM_SYSTEM));
	pSub = GetSubMenu(hMenu, nPosition);
	ModifyMenu(pSub, IDM_MASTER_MODIFY, MF_BYCOMMAND | MF_STRING, IDM_MASTER_MODIFY, theApp.multiLang->GetTextItem(TDM_MASTER_PWD_CHANGE));
	ModifyMenu(pSub, IDM_SET_DATABASE_CONFIG, MF_BYCOMMAND | MF_STRING, IDM_SET_DATABASE_CONFIG, theApp.multiLang->GetTextItem(TDS_SET_DATABASE_CONFIG));
	ModifyMenu(pSub, IDM_DB_BACKUP, MF_BYCOMMAND | MF_STRING, IDM_DB_BACKUP, theApp.multiLang->GetTextItem(TDM_DB_BACKUP));
	ModifyMenu(pSub, IDM_EMERGENCY_RELEASE, MF_BYCOMMAND | MF_STRING, IDM_EMERGENCY_RELEASE, theApp.multiLang->GetTextItem(TDS_EMERGENCY_REALSE));
	ModifyMenu(pSub, IDM_SET_TERMINAL_SHUTDOWN, MF_BYCOMMAND | MF_STRING, IDM_SET_TERMINAL_SHUTDOWN, theApp.multiLang->GetTextItem(TDS_SET_TERMINAL_SHUTDOWN));
	ModifyMenu(pSub, IDM_RELEASE_TERMINAL_SHUTDOWN, MF_BYCOMMAND | MF_STRING, IDM_RELEASE_TERMINAL_SHUTDOWN, theApp.multiLang->GetTextItem(TDS_RELEASE_TERMINAL_SHUTDOWN));
	ModifyMenu(pSub, IDM_EXIT, MF_BYCOMMAND | MF_STRING, IDM_EXIT, theApp.multiLang->GetTextItem(TDM_EXIT));

	nPosition++;
	ModifyMenu(hMenu, nPosition, MF_BYPOSITION | MF_STRING, 0, theApp.multiLang->GetTextItem(TDM_MANAGEMENT_DATA));
	pSub = GetSubMenu(hMenu, nPosition);
	ModifyMenu(pSub, IDM_MANAGEMENT_LOG, MF_BYCOMMAND | MF_STRING, IDM_MANAGEMENT_LOG, theApp.multiLang->GetTextItem(TDM_MANAGEMENT_LOG));
	ModifyMenu(pSub, IDM_DATA_QUERY, MF_BYCOMMAND | MF_STRING, IDM_DATA_QUERY, theApp.multiLang->GetTextItem(TDM_DATA_QUERY));
	ModifyMenu(pSub, IDM_SEARCH_USER, MF_BYCOMMAND | MF_STRING, IDM_SEARCH_USER, theApp.multiLang->GetTextItem(TDM_SEARCH_USER));
	ModifyMenu(pSub, IDM_REG_OFFICE, MF_BYCOMMAND | MF_STRING, IDM_REG_OFFICE, theApp.multiLang->GetTextItem(TDM_MANAGEMENT_COMPANY));
	ModifyMenu(pSub, IDM_REG_HOLIDAY, MF_BYCOMMAND | MF_STRING, IDM_REG_HOLIDAY, theApp.multiLang->GetTextItem(TDM_MANAGEMENT_HOLIDAY));
	ModifyMenu(pSub, IDM_REG_AUTHORITY, MF_BYCOMMAND | MF_STRING, IDM_REG_AUTHORITY, theApp.multiLang->GetTextItem(TDM_MANAGEMENT_AUTHORITY));
	ModifyMenu(pSub, IDM_REG_ANTIPASSBACK, MF_BYCOMMAND | MF_STRING, IDM_REG_ANTIPASSBACK, theApp.multiLang->GetTextItem(TDM_MANAGEMENT_ANTIPASSBACK));
	ModifyMenu(pSub, IDM_SET_NECESSITY_FIELD, MF_BYCOMMAND | MF_STRING, IDM_SET_NECESSITY_FIELD, theApp.multiLang->GetTextItem(TDM_SET_NECESSITY_FIELD));
	ModifyMenu(pSub, IDM_IMPORT_USER, MF_BYCOMMAND | MF_STRING, IDM_IMPORT_USER, theApp.multiLang->GetTextItem(TDM_IMPORT_USER));
	ModifyMenu(pSub, IDM_IMPORT_LOG, MF_BYCOMMAND | MF_STRING, IDM_IMPORT_LOG, theApp.multiLang->GetTextItem(TDM_IMPORT_LOG));
	ModifyMenu(pSub, IDM_MAKE_LOG_FILE, MF_BYCOMMAND | MF_STRING, IDM_MAKE_LOG_FILE, theApp.multiLang->GetTextItem(TDC_MAKE_LOG_FILE));
	ModifyMenu(pSub, IDM_MERGE_LOG_FILE, MF_BYCOMMAND | MF_STRING, IDM_MERGE_LOG_FILE, theApp.multiLang->GetTextItem(TDC_MERGE_LOG_FILE));
#ifdef _SHOPRITE_ACCESS
	AppendMenu(pSub, MF_SEPARATOR, 0, "");
	AppendMenu(pSub, MF_BYCOMMAND | MF_STRING, IDM_SYNCH_CENTER, ktx_synch_from_center);
#endif


	nPosition++;
	ModifyMenu(hMenu, nPosition, MF_BYPOSITION | MF_STRING, 0, theApp.multiLang->GetTextItem(TDM_TOOLS));
	pSub = GetSubMenu(hMenu, nPosition);
	ModifyMenu(pSub, IDM_SET_WIEGAND_OUT, MF_BYCOMMAND | MF_STRING, IDM_SET_WIEGAND_OUT, theApp.multiLang->GetTextItem(TDS_SET_WIEGAND_OUT));	
	ModifyMenu(pSub, IDM_SET_WIEGAND_IN, MF_BYCOMMAND | MF_STRING, IDM_SET_WIEGAND_IN, theApp.multiLang->GetTextItem(TDS_SET_WIEGAND_IN));	
	ModifyMenu(pSub, IDM_SET_CARDLAYOUT, MF_BYCOMMAND | MF_STRING, IDM_SET_CARDLAYOUT, theApp.multiLang->GetTextItem(TDM_CARDLAYOUT_SETTINGS));	
	ModifyMenu(pSub, IDM_CREATE_FPCARD, MF_BYCOMMAND | MF_STRING, IDM_CREATE_FPCARD, theApp.multiLang->GetTextItem(TDM_ISSUE_FPCARD));	
	ModifyMenu(pSub, IDM_NOTICE_SEND, MF_BYCOMMAND | MF_STRING, IDM_NOTICE_SEND, theApp.multiLang->GetTextItem(TDM_NOTICE));	
	ModifyMenu(pSub, IDM_ACCESS_SHIFT_SCHEDULE, MF_BYCOMMAND | MF_STRING, IDM_ACCESS_SHIFT_SCHEDULE, theApp.multiLang->GetTextItem(TDM_GROUP_SHIFT_SETTINS));
	//DVR
	ModifyMenu(pSub, IDM_DVR_CONFIG, MF_BYCOMMAND | MF_STRING, IDM_DVR_CONFIG, theApp.multiLang->GetTextItem(TDS_SET_DVR));
	//~DVR

	//MobileKey
	ModifyMenu(pSub, IDM_SET_MOBILEKEY, MF_BYCOMMAND | MF_STRING, IDM_SET_MOBILEKEY, theApp.multiLang->GetTextItem(TDS_MOBILEKEY_SET_MANAGER));
	ModifyMenu(pSub, IDM_SET_OPTION, MF_BYCOMMAND | MF_STRING, IDM_SET_OPTION, theApp.multiLang->GetTextItem(TDM_ENVIRONMENT_SETTINGS));
	
	if(sc.bUnisWork)
	{
		nPosition++;
		ModifyMenu(hMenu, nPosition, MF_BYPOSITION | MF_STRING, 0, theApp.multiLang->GetTextItem(TDS_SET_WORK));
		pSub = GetSubMenu(hMenu, nPosition);
		ModifyMenu(pSub, IDM_REG_WORK_SHIFT, MF_BYCOMMAND | MF_STRING, IDM_REG_WORK_SHIFT, theApp.multiLang->GetTextItem(TDS_REG_WORK_SHIFT));
		ModifyMenu(pSub, IDM_REG_WORK_TYPE, MF_BYCOMMAND | MF_STRING, IDM_REG_WORK_TYPE, theApp.multiLang->GetTextItem(TDS_REG_WORK_TYPE));
		ModifyMenu(pSub, IDM_SET_EMPLOYE_WORK, MF_BYCOMMAND | MF_STRING, IDM_SET_EMPLOYE_WORK, theApp.multiLang->GetTextItem(TDS_SET_EMPLOYE_WORK));
		ModifyMenu(pSub, IDM_REG_PAYMONEY, MF_BYCOMMAND | MF_STRING, IDM_REG_PAYMONEY, theApp.multiLang->GetTextItem(TDS_REG_PAYMONEY));
	}
	else
	{
		nPosition++;
		DeleteMenu(hMenu, nPosition, MF_BYPOSITION);
		nPosition--;
	}
/* ##식수확인## */
//	if(sc.bUnisMeal)
//	{
//		nPosition++;
//		ModifyMenu(hMenu, nPosition, MF_BYPOSITION | MF_STRING, 0, theApp.multiLang->GetTextItem(TDS_SET_MEAL));
//		pSub = GetSubMenu(hMenu, nPosition);
//		ModifyMenu(pSub, IDM_SET_MEALPAY, MF_BYCOMMAND | MF_STRING, IDM_SET_MEALPAY, theApp.multiLang->GetTextItem(TDS_SET_MEALPAY));
//		ModifyMenu(pSub, IDM_SET_MEALLIMIT, MF_BYCOMMAND | MF_STRING, IDM_SET_MEALLIMIT, theApp.multiLang->GetTextItem(TDS_SET_MEALLIMIT));
//	}
//	else
//	{
//		nPosition++;
//		DeleteMenu(hMenu, nPosition, MF_BYPOSITION);
//		nPosition--;
//	}

	nPosition++;
	ModifyMenu(hMenu, nPosition, MF_BYPOSITION | MF_STRING, 0, theApp.multiLang->GetTextItem(TDM_OTHER));
	pSub = GetSubMenu(hMenu, nPosition);
	ModifyMenu(pSub, IDM_TRAYICON, MF_BYCOMMAND | MF_STRING, IDM_TRAYICON, theApp.multiLang->GetTextItem(TDM_TRAYICON));
	
	nPosition++;
	ModifyMenu(hMenu, nPosition, MF_BYPOSITION | MF_STRING, 0, theApp.multiLang->GetTextItem(TDM_HELP));
	pSub = GetSubMenu(hMenu, nPosition);
	ModifyMenu(pSub, IDM_HELP, MF_BYCOMMAND | MF_STRING, IDM_HELP, theApp.multiLang->GetTextItem(TDM_PROGRAM_HELP));
	ModifyMenu(pSub, IDM_ABOUT, MF_BYCOMMAND | MF_STRING, IDM_ABOUT, theApp.multiLang->GetTextItem(TDM_PROGRAM_INFO));

	nPosition++;
	ModifyMenu(hMenu, nPosition, MF_BYPOSITION | MF_STRING, 0, theApp.multiLang->GetTextItem(TDS_MANAGEMENT_MAPIMAGE));
	pSub = GetSubMenu(hMenu, nPosition);
	ModifyMenu(pSub, IDM_MAP_EVENT_LOG, MF_BYCOMMAND | MF_STRING, IDM_MAP_EVENT_LOG, theApp.multiLang->GetTextItem(TDC_MAP_EVENT_LOG));
	ModifyMenu(pSub, IDM_MAP_SET_TERMINAL, MF_BYCOMMAND | MF_STRING, IDM_MAP_SET_TERMINAL, theApp.multiLang->GetTextItem(TDS_TITLE_MAPSETTERMINAL));
	ModifyMenu(pSub, IDM_MAP_SET_DRAWING, MF_BYCOMMAND | MF_STRING, IDM_MAP_SET_DRAWING, theApp.multiLang->GetTextItem(TDS_TITLE_MAPSETDRAWING));

	/*
	ModifyMenu(pSub, IDM_TRANS_CARDLAYOUT, MF_BYCOMMAND | MF_STRING, IDM_TRANS_CARDLAYOUT, theApp.multiLang->GetTextItem(TDM_CARDLAYOUT_SEND));	
	ModifyMenu(pSub, IDM_SET_WIEGAND, MF_BYCOMMAND | MF_STRING, IDM_SET_WIEGAND, theApp.multiLang->GetTextItem(TDM_WIEGAND_SETTINGS));
	ModifyMenu(pSub, IDM_SVR_DISCONNECT, MF_BYCOMMAND | MF_STRING, IDM_SVR_DISCONNECT, theApp.multiLang->GetTextItem(TDM_SVRDISCONNECT));
	//ModifyMenu(pSub, IDM_REG_POST, MF_BYCOMMAND | MF_STRING, IDM_REG_POST, theApp.multiLang->GetTextItem(TDC_MENU_REGPOST));
	//ModifyMenu(pSub, IDM_REG_STAFF, MF_BYCOMMAND | MF_STRING, IDM_REG_STAFF, theApp.multiLang->GetTextItem(TDC_MENU_REGSTAFF));
	*/

	return hMenu;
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
void CMainFrame::OnMessageBox(UINT wParam, LONG lParam)
{
	AfxMessageBox((char*)lParam);
	free((char*)lParam);
}

void CMainFrame::OnToolFoldOpen(UINT wParam, LONG lParam)
{
	if(wParam < VIEW_COUNT) 
	{

//		if(wParam >= 2) wParam++; // People Count View를 건너 띈다.
//		if (!sc.bUnisWork && sc.bUnisMeal && wParam > 6) wParam++;  // 근태없이 식수만 있을때

		ChangeView(m_viewIndex[wParam]);
	}
}

void CMainFrame::CreateChildView()
{
	int idx = 0;

	for(int viewID = 0; viewID < VIEW_COUNT; viewID++)
	{
		switch(viewID)
		{

		case VIEW_INITMENU:
			if(theApp.pChildView[viewID] == NULL)
			{
				theApp.pChildView[viewID] = new CViewInitMenu;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE,
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		case VIEW_MONITOR:
			if(theApp.pChildView[viewID] == NULL)
			{
				theApp.pChildView[viewID] = new CViewMonitor;

				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);

				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;

		case VIEW_CCTVLIVE:
			if(theApp.pChildView[viewID] == NULL)
			{
				theApp.pChildView[viewID] = new CViewCCTVLive;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE,
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		case VIEW_TERMINAL:
			if(theApp.pChildView[viewID] == NULL)
			{
				theApp.pChildView[viewID] = new CViewTerminal;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		case VIEW_PEOPLE_COUNT:
			if(theApp.pChildView[viewID] == NULL)
			{
#ifdef _PEOPLE_COUNT
				theApp.pChildView[viewID] = new CViewPeopleCount;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
#endif //_PEOPLE_COUNT
//hwang: 20150121//#ifdef _PEOPLE_COUNT
				m_viewIndex[idx++] = viewID;
//#endif
			}
			break;			
		case VIEW_EMPLOYE:
			if(theApp.pChildView[viewID] == NULL)
			{
				theApp.pChildView[viewID] = new CViewEmploye;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		case VIEW_VISITOR:
			if(theApp.pChildView[viewID] == NULL)
			{
				theApp.pChildView[viewID] = new CViewVisitor;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		case VIEW_BLACKLIST:
			if(theApp.pChildView[viewID] == NULL)
			{
				theApp.pChildView[viewID] = new CViewBlacklist;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		case VIEW_ACCESS:
			if(theApp.pChildView[viewID] == NULL)
			{
				theApp.pChildView[viewID] = new CViewAccess;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		case VIEW_MAPIMAGE:
			if(theApp.pChildView[viewID] == NULL)
			{
				theApp.pChildView[viewID] = new CViewMapImage;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		case VIEW_WORK:
			if(theApp.pChildView[viewID] == NULL && sc.bUnisWork)
			{
				theApp.pChildView[viewID] = new CViewWork;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		case VIEW_MEAL:
			if(theApp.pChildView[viewID] == NULL && sc.bUnisMeal)
			{
				theApp.pChildView[viewID] = new CViewMeal;
				theApp.pChildView[viewID]->Create(NULL, NULL, WS_CHILD | WS_VISIBLE, 
					rectDefault, &m_wndSplitter, AFX_IDW_PANE_FIRST+20, NULL);
				GetActiveDocument()->AddView(theApp.pChildView[viewID]);
				theApp.pChildView[viewID]->OnInitialUpdate();
				m_viewIndex[idx++] = viewID;
			}
			break;
		}
	}
}

void CMainFrame::ShowInitView(UINT viewID)
{
	COutLookView* pWnd =(COutLookView*)m_wndSplitter.GetPane(0, 0);
	pWnd->cf.SelectFolder(viewID);

	ChangeView(viewID);
	pWnd->cf.Invalidate();

}

void CMainFrame::ChangeView(UINT viewID)
{

	//AfxMessageBox("#출입권한 정보가 변경되었습니다. 변경된 정보를 단말기에 적용하시기 바랍니다.");
	// 뷰 전환 체크
	CView *pViewOld = (CView*)m_wndSplitter.GetPane(0, 1);
	CView *pViewNew = theApp.pChildView[viewID];
	if(pViewOld == pViewNew) return;

	// 뷰 전환 작업
	int nSwitchChildID = pViewNew->GetDlgCtrlID();
	pViewNew->SetDlgCtrlID(m_wndSplitter.IdFromRowCol(0, 1));
	pViewOld->SetDlgCtrlID(nSwitchChildID);

	pViewNew->ShowWindow(SW_SHOW);
	pViewNew->SetFocus();
	pViewOld->ShowWindow(SW_HIDE);
	
	sc.pTopView = pViewNew;
	
	// RECALC TO UPDATE INITIAL SIZE
	m_wndSplitter.RecalcLayout();

//#ifndef _NO_NVR
#ifdef _NVR
	if(viewID == VIEW_CCTVLIVE)
	{

		SetTimer(200, 100, NULL);
	}
	else
	{
		((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->StopLive();
	}
#endif

}

void CMainFrame::OnClose() 
{

	/*
	// 사진 정보 수정
	int		UserID, UserIDLen;
	BYTE	d_picture[SIZE_PICTURE]={0,};		long l_picture=0;
	BYTE	d_picture2[SIZE_PICTURE]={0,};		long l_picture2=0;

	CUDBClient	udb2;
	if(udb2.svrConnect(sc.udbServerIP, sc.udbServerPort) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UDB_Server");
		return;
	}
	if(udb2.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		udb2.ErrorMessage("[C:UDB2] Fail to connect UNIS_Database");
		return ;
	}


	BYTE retVal = theApp.udb.dbFetchRead("iUserPicture", 2, "",
		"L_UID", COL_LONG, &UserID, sizeof LONG, &UserIDLen,
		"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);

	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		
		if(l_picture)
		{
			memcpy(d_picture2, "JPG", 3);
			l_picture2 = l_picture + sizeof(PICTURE_HEADER);
			memcpy(&d_picture2[4], &l_picture2, 4);
			memcpy(&d_picture2[8], d_picture, l_picture);
			CString str;
			str.Format("where L_UID=%d", UserID);
			//retVal = udb2.dbRecordUpdate("iUserPicture", 1, str, 
			//			"B_Picture", COL_LVBINARY, d_picture2, l_picture2);
			if(retVal != RSP_OK)
			{
			}
		}
	}
	retVal = theApp.udb.dbFetchEnd();
	
	udb2.dbDisconnect();
	udb2.svrDisconnect();
	*/

	if(MessageBox(theApp.multiLang->GetTextItem(TDS_MSG_CONFIRM_EXIT), 
		theApp.multiLang->GetTextItem(TDS_PROGRAM_EXIT), MB_YESNO|MB_ICONEXCLAMATION|MB_DEFBUTTON2) == IDYES)
	{
		ExitRoutine();
		KillwmPlayerProc();
		CFrameWnd::OnClose();
	}
}

void CMainFrame::ExitRoutine()
{
	// Server Logout
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_NOTIFY_CLIENTLOGOFF;
	ph.ClientID = sc.cid;
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;

	theApp.pSocket->SendPacket(ph);
	DBSaveClientLog(sc.logon.uid, 2, 1); // 해지 로그 남김

	//Batch thread 종료
	if(m_TrayIcon != NULL) delete m_TrayIcon;
	m_TrayIcon = NULL;
	_thdrun = 0;
	WaitForMultipleObjects(1, &m_pSessionThread->m_hThread, TRUE, INFINITE);
}

bool CMainFrame::ExcuteLogonProcess()
{
	sc.logon.bChangePasswd = FALSE;
	if(strlen(sc.masterpwd) == 0) // 마스타 없음 ==> 등록부터 시행
	{
		CMasterRegistDlg	dlg;
		sc.pTopDlg = &dlg;
		if(dlg.DoModal())
		{
			SetMasterInfomation();
			sc.pTopDlg = NULL;
			return true;
		}
		else
		{
			sc.pTopDlg = NULL;
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_MASTERREGIST));
			return false;
		}
	}
	else
	{
		// 관리자 로그온 실행
		CLogonDlg dlg;
		sc.pTopDlg = &dlg;
		dlg.startID = sc.logon.uid;
		int ret = dlg.DoModal();
		sc.pTopDlg = NULL;
		if(ret == IDOK)
		{
			if (sc.logon.bChangePasswd)
			{
				CChangeRemotePasswd dlg2;
				sc.pTopDlg = &dlg2;
				ret = dlg2.DoModal();
				sc.pTopDlg = NULL;
				if (ret != IDOK)
				{
					AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MUST_CHANGE_PWD));
					return false;
				}
			}
			SetMasterInfomation();
			return true;
		}
		else
		{
			//AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_LOGON));
			return false;
		}
	}
}

void CMainFrame::ChangeClientTitle()
{
	CString	title;
	sc.logon.sLastLogonTime.TrimRight();
	if (sc.logon.sLastLogonTime.GetLength() == 14)
	{
		title.Format("%s [Logon %s : %s] [Last Logon Time : %s-%s-%s %s:%s:%s]", 
			DEF_PRGM_TITLE, Val2Str(sc.logon.uid, sc.uidCipher), sc.logon.sName, 
			sc.logon.sLastLogonTime.Mid(0,4),
			sc.logon.sLastLogonTime.Mid(4,2),
			sc.logon.sLastLogonTime.Mid(6,2),
			sc.logon.sLastLogonTime.Mid(8,2),
			sc.logon.sLastLogonTime.Mid(10,2),
			sc.logon.sLastLogonTime.Mid(12,2));
	}
	else
	{
		title.Format("%s [Logon %s : %s] ", 
			DEF_PRGM_TITLE, Val2Str(sc.logon.uid, sc.uidCipher), sc.logon.sName);
	}

	if(sc.cid)
	{
		CString strCID;
		strCID.Format("%03d", sc.cid);
		title += "(CONNECT:";
		title += strCID;
		title += ")";
	}
	else
	{
		title += "(DISCONNECT)";
	}
	SetTitle(title);
	SetWindowText(title);
}

void CMainFrame::MoveTrayicon()
{
	if(m_TrayIcon == NULL)
	{
		CString		title;
		title = DEF_PRGM_TITLE;
		// Create Systray
		m_TrayIcon = new CSystemTray;
		if (m_TrayIcon->Create(NULL,               // Parent window
							   UM_ICON_NOTIFY,     // Icon notify message to use
							   title,			   // tooltip
							   ::LoadIcon(AfxGetApp()->m_hInstance, MAKEINTRESOURCE(IDR_MAINFRAME)),  // Icon to use
							   IDR_POPUP_SYSTRAY))       // ID of tray icon
		{
			m_TrayIcon->SetMenuDefaultItem(0, TRUE);
			DBSaveClientLog(sc.logon.uid, 3, 1);
		}
		else
		{
			delete m_TrayIcon;
			m_TrayIcon = NULL;
			m_bTray = TRUE;
			return;
		}
	}
	ShowWindow(SW_HIDE);

	m_bTray = TRUE;
}

void CMainFrame::OnMenuTrayicon() 
{
	MoveTrayicon();
}

void CMainFrame::OnMenuActive() 
{
	if(m_bTray == FALSE) return;

	m_bTray = FALSE;

	if(sc.traylogon == 0) // 로그온 없이 ACTIVE함
	{
		ShowWindow(SW_SHOWNORMAL);
		m_bTray = FALSE;
	}
	else
	{
		
		if(ExcuteLogonProcess())
		{
			ChangeClientTitle();
			ShowWindow(SW_SHOWNORMAL);
			m_bTray = FALSE;
		}
		else
		{
			m_bTray = TRUE;
			MoveTrayicon();
		}
	}
}

void CMainFrame::OnMasterModify() 
{
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CMasterModifyDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::ConnectServer() 
{
	if(sc.cid != 0)
	{
		//m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_SVR_CONNECTED));
		return;
	}

	if(theApp.pSocket == NULL)
	{
		theApp.pSocket = new CUCSocketClient();
		theApp.pSocket->RegisterWnd(m_hWnd);
	}

	//theApp.pSocket->Create();
	if(!theApp.pSocket->ConnectServer(sc.unisServerIP, sc.unisServerPort))
	{
		CConnectServerDlg dlg;
		sc.pTopDlg = &dlg;
		dlg.m_ipStr = sc.unisServerIP;
		if(dlg.DoModal() == IDCANCEL)
		{
			theApp.pSocket->Close();
			sc.pTopDlg = NULL;
			return;
		}
		sc.pTopDlg = NULL;
	}

	PACKET_HEADER	ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	char name[MAX_COMPUTERNAME_LENGTH+1];
	gethostname(name, sizeof name);
	hostent *hent = gethostbyname(name);

	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_CLIENTLOGON;
	ph.Param1 = sc.logon.uid;	
	memcpy(&ph.Param2, *hent->h_addr_list, 4);
	ph.ExtraDataLen = strlen(theApp.m_szAppVersion);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)theApp.m_szAppVersion, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, theApp.m_szAppVersion);
	return;
}

void CMainFrame::DisconnectServer() 
{
	if(sc.cid == 0)
	{
		//m_wndStatusBar.SetWindowText(theApp.multiLang->GetTextItem(TDS_SVR_DISCONNECT));
		return;
	}
	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.ClientID = sc.cid;
	ph.Command = CMD_NOTIFY_CLIENTLOGOFF;
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(ph);

	sc.cid = 0;
	// Process Socket Close
	theApp.pSocket->OnClose(0);
	DBSaveClientLog(sc.logon.uid, 2, 1);
}


void CMainFrame::OnMenuSetOption() 
{
	// TODO: Add your command handler code here
	if(!sc.logon.auth.setLocal)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}		
	CSetOptionDlg dlg;
	sc.pTopDlg = &dlg;
	if(dlg.DoModal() == IDOK)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RESTART));
		DestroyWindow();
	}
	sc.pTopDlg = NULL;
	
}

void CMainFrame::OnMenuSetterminal() 
{
	if(!sc.logon.auth.mgrTerminal)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	
	long TerminalID = 0;
	int nItem = ((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist.GetNextItem(-1, LVNI_SELECTED);
	if(nItem >= 0)
	{
		CString strTerminalID = ((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->m_lclist.GetItemText(nItem, 1);
		TerminalID = atoi(strTerminalID);
	}
	else
	{
		//AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		TerminalID = -1;
	}

	CString	str;
	str.Format(" where L_ID = %d", TerminalID);
	long d_type = 0;							
	long l_type = 0;
	if(TerminalID > 0)
	{
		BYTE retVal = theApp.udb.dbRecordRead("tTerminal", 1, str, "L_Type", COL_LONG, &d_type, sizeof d_type, &l_type);
		if(retVal != RSP_OK)
		{
			d_type = TERMINAL_TYPE_NORMAL;
		}
	}

	if(d_type == TERMINAL_TYPE_NORMAL)
	{
		// Normal
		CSetTerminalDlg dlg;
		dlg.m_TerminalID = TerminalID;
		sc.pTopDlg = &dlg;
		dlg.m_ClientID = sc.cid;
		dlg.DoModal();
		sc.pTopDlg = NULL;
	}
	else if(d_type == TERMINAL_TYPE_MCP040)
	{
		// ACU
		CSetMCP040Dlg dlg;
		dlg.m_TerminalID = TerminalID;
		sc.pTopDlg = &dlg;
		dlg.m_ClientID = sc.cid;
		dlg.DoModal();
		sc.pTopDlg = NULL;
	}
	else
	{
		// Normal
		CSetTerminalDlg dlg;
		dlg.m_TerminalID = TerminalID;
		sc.pTopDlg = &dlg;
		dlg.m_ClientID = sc.cid;
		dlg.DoModal();
		sc.pTopDlg = NULL;
	}
	
}

void CMainFrame::OnMenuFwDownload() 
{
	if(!sc.logon.auth.mgrTerminal)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CFileDialog dlg( TRUE, "BIN", "*.bin",
					 OFN_PATHMUSTEXIST |OFN_FILEMUSTEXIST,
					 "bin files (*.bin)|*.bin|All Files (*.*)|*.*||",
					 this ) ;


	if (dlg.DoModal() == IDOK)
	{
		CString strPath = dlg.GetPathName();
		
		CSyncTerminalDlg dlg;
		sc.pTopDlg = &dlg;
		dlg.m_pListView = NULL;
		dlg.m_SendType = CMD_SEND_FW;
		dlg.m_ClientID = sc.cid;
		dlg.m_ProcessCount = 0;
		sprintf(dlg.m_szFilePath, "%s", strPath);
		dlg.DoModal();

	}
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMenuUserDownload() 
{
 	if(!sc.logon.auth.mgrTerminal)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	int nSelect = 0;
	for(int i = 0; i < ((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetItemCount(); i ++)
	{
		if(((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist.GetCheck(i))
			nSelect ++;
	}
	if(nSelect == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}
	
	CSyncTerminalDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_pListView = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;
	dlg.m_SendType = CMD_SEND_USER3;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}


void CMainFrame::OnSetAdmin() 
{
	if(!sc.logon.auth.mgrTerminal)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSetAdminDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();	
	sc.pTopDlg = NULL;
}


void CMainFrame::OnSetCardLayout() 
{
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSetCardLayoutDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();	
	sc.pTopDlg = NULL;
}

void CMainFrame::OnRegCompanyInfo() 
{
	// TODO: Add your command handler code here
	if(!sc.logon.auth.regInfo)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CRegCompanyInfoDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();	
	sc.pTopDlg = NULL;
}

void CMainFrame::OnSetNecessityField() 
{
	// TODO: Add your command handler code here
	if(!sc.logon.auth.regInfo)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSetNecessityTabDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();		
	sc.pTopDlg = NULL;
}


void CMainFrame::OnRegHoliday() 
{
	if(!sc.logon.auth.regInfo)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CRegHolidayDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();	
	sc.pTopDlg = NULL;
}

void CMainFrame::OnRegAuthority() 
{
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CRegAuthorityDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();	
	sc.pTopDlg = NULL;
}

void CMainFrame::OnRegAntipassback() 
{
	// TODO: Add your command handler code here
	if(!sc.logon.auth.regControl)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CRegAntipassbackDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();		
	sc.pTopDlg = NULL;
}

void CMainFrame::OnSizing(UINT fwSide, LPRECT pRect) 
{
	int min_cx = 1024, min_cy = 768;

	switch(fwSide)
	{
	case 1: // left
		if(pRect->right - pRect->left < min_cx) pRect->left = pRect->right - min_cx;
		break;
	case 2: // right
		if(pRect->right - pRect->left < min_cx) pRect->right = pRect->left + min_cx;
		break;
	case 3: // top
		if(pRect->bottom - pRect->top < min_cy) pRect->top = pRect->bottom - min_cy;
		break;
	case 6: // bottom
		if(pRect->bottom - pRect->top < min_cy) pRect->bottom = pRect->top + min_cy;
		break;
	case 4: // top, left
		if(pRect->bottom - pRect->top < min_cy) pRect->top = pRect->bottom - min_cy;
		if(pRect->right - pRect->left < min_cx) pRect->left = pRect->right - min_cx;
		break;
	case 5: // top, right
		if(pRect->bottom - pRect->top < min_cy) pRect->top = pRect->bottom - min_cy;
		if(pRect->right - pRect->left < min_cx) pRect->right = pRect->left + min_cx;
		break;
	case 7: // bottom left
		if(pRect->bottom - pRect->top < min_cy) pRect->bottom = pRect->top + min_cy;
		if(pRect->right - pRect->left < min_cx) pRect->left = pRect->right - min_cx;
		break;
	case 8: // bottom, right
		if(pRect->bottom - pRect->top < min_cy) pRect->bottom = pRect->top + min_cy;
		if(pRect->right - pRect->left < min_cx) pRect->right = pRect->left + min_cx;
		break;
	}
	CFrameWnd::OnSizing(fwSide, pRect);
}

void CMainFrame::OnEmployeInsert() 
{
	if(!sc.logon.auth.regEmploye)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CInfoEmployeDlg	dlg;

	sc.pTopDlg = &dlg;
	dlg.d_id = 0;
	dlg.procType = JOB_PROC_INSERT;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnVisitorInsert() 
{
	if(!sc.logon.auth.regVisitor)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CInfoVisitorDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.d_id = 0;
	dlg.procType = JOB_PROC_INSERT;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnTerminalInsert() 
{

	if(!sc.logon.auth.mgrTerminal)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CInfoTerminalDlg	dlg;

	sc.pTopDlg = &dlg;
	dlg.d_id = 0;
	dlg.procType = JOB_PROC_INSERT;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMonitorInitial() 
{
	((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcresult.DeleteAllItems();
	((CViewMonitor*)theApp.pChildView[VIEW_MONITOR])->m_lcevent.DeleteAllItems();
	m_wndStatusBar.SetWindowText("");
}



void CMainFrame::OnTerminalDelete() 
{
	if(!sc.logon.auth.mgrTerminal)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->DeleteCheckedTerminal();
}

void CMainFrame::OnEmployeDelete() 
{
	if(!sc.logon.auth.regEmploye)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->DeleteCheckedEmploye();
}

void CMainFrame::OnVisitorDelete() 
{
	if(!sc.logon.auth.regVisitor)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->DeleteCheckedVisitor();
}

void CMainFrame::SendRequireTerminalInfo()
{
	if(sc.cid == 0) return;

	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_TERMINALLIST_2;
	ph.ClientID = sc.cid;
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(ph);
	return;
}

void CMainFrame::SendRequireClientInfo()
{
	if(sc.cid == 0) return;

	PACKET_HEADER ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_CLIENTLIST_2; // Full Version 받음
	ph.ClientID = sc.cid;
	ph.ExtraDataLen = 0;
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = 0;
	theApp.pSocket->SendPacket(ph);
	return;
}

void CMainFrame::OnCreateFpCard() 
{
	CCreateFpCardDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnResultSearch() 
{
	if(!sc.logon.auth.outEmploye || !sc.logon.auth.outVisitor) // 사원, 방문객 조회 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	//CLogAccessDlg	dlg;
	CLogSearchMainDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnClientLog() 
{
	if(sc.logon.uid != 0) // 마스타 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CLogAdminLogonDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMenuACTimezone()
{
	if(!sc.logon.auth.regControl)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CACTimezoneDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;

}

void CMainFrame::OnMenuACAccessTime()
{
	if(!sc.logon.auth.regControl)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CACAccessTimeDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_strCode = "";
	dlg.procType = JOB_PROC_INSERT;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMenuACAccessArea()
{
	if(!sc.logon.auth.regControl)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CACAccessAreaDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_strCode = "";
	dlg.procType = JOB_PROC_INSERT;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMenuACAccessGroup()
{
	if(!sc.logon.auth.regControl)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CACAccessGroupDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_strCode = "";
	dlg.procType = JOB_PROC_INSERT;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMenuACDelete()
{
	if(!sc.logon.auth.delControl)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CViewAccess* pView = ((CViewAccess*)theApp.pChildView[VIEW_ACCESS]);

	switch(pView->m_tabCtrl.m_tabCurrent)
	{
	case 0: // Time Zone
		pView->m_tabCtrl.m_tab1->DeleteCheckedCode();
		break;
	case 1: // Access Time
		pView->m_tabCtrl.m_tab2->DeleteCheckedCode();
		break;
	case 2:	// Access Area
		pView->m_tabCtrl.m_tab3->DeleteCheckedCode();
		break;
	case 3: // Access Group
		pView->m_tabCtrl.m_tab4->DeleteCheckedCode();
		CreateCodeNameList(sc.listAccess, "cAccessGroup");
		CreateRestrictAccessGroupList(sc.listAccess);
		break;
	}
}

void CMainFrame::OnMenuACDownload()
{
	if(!sc.logon.auth.mgrTerminal) // 단말기 관리 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CSyncTerminalDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_pListView = NULL;
	dlg.m_SendType = CMD_SEND_ACCESSINFO;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();
	sc.pTopDlg = NULL;

}

void CMainFrame::OnFilePrint() 
{
	if(sc.pTopDlg) 
	{
		sc.pTopDlg->SendMessage(WM_COMMAND, ID_FILE_PRINT, 0);
	}
	else
	{
		sc.pTopView->SendMessage(WM_COMMAND, ID_FILE_PRINT, 0);
	}
}

void CMainFrame::OnFilePrintPreview() 
{
	if(sc.pTopDlg) 
	{
		sc.pTopDlg->SendMessage(WM_COMMAND, ID_FILE_PRINT_PREVIEW, 0);
	}
	else
	{
		sc.pTopView->SendMessage(WM_COMMAND, ID_FILE_PRINT_PREVIEW, 0);
	}
}

void CMainFrame::OnFilePrintSetup() 
{
	if(sc.pTopDlg) 
	{
		sc.pTopDlg->SendMessage(WM_COMMAND, ID_FILE_PRINT_SETUP, 0);
	}
	else
	{
		sc.pTopView->SendMessage(WM_COMMAND, ID_FILE_PRINT_SETUP, 0);
	}
}

void CMainFrame::OnTerminalEmploye() 
{
	// TODO: Add your command handler code here
	if(!sc.logon.auth.mgrTerminal || !sc.logon.auth.outEmploye)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	
	CTerminalUserMgrDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_ClientID = sc.cid;
	dlg.DoModal();		
	sc.pTopDlg = NULL;
}

void CMainFrame::UpdateRegistCode(long jobClass, long jobType, LPCSTR jobCode)
{
	switch(jobClass)
	{
	case JOB_CLASS_OFFICE:
		if(jobType == JOB_PROC_MODIFY || jobType == JOB_PROC_DELETE) //관련 뷰 수정
		{
			((CViewTerminal*)theApp.pChildView[VIEW_TERMINAL])->InitializeData();
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InitializeData();
			((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->InitializeData();
		}
		break;
	case JOB_CLASS_POST:
		if(jobType == JOB_PROC_MODIFY || jobType == JOB_PROC_DELETE) //관련 뷰 수정
		{
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InitializeData();
			((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->InitializeData();
		}
		break;
	case JOB_CLASS_STAFF:
		if(jobType == JOB_PROC_MODIFY || jobType == JOB_PROC_DELETE) //관련 뷰 수정
		{
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InitializeData();
		}
		break;
	case JOB_CLASS_AUTHORITY:
		if(jobType == JOB_PROC_MODIFY || jobType == JOB_PROC_DELETE) //관련 뷰 수정
		{
			((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->InitializeData();
		}
		break;
	}
}

void CMainFrame::OnMenuLogManagement() 
{
	// TODO: Add your command handler code here
	/*
	if(!sc.logon.auth.outEmploye || !sc.logon.auth.outVisitor) // 사원, 방문객 조회 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	*/
	CLogSearchMainDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnExit() 
{
	// TODO: Add your command handler code here

	OnClose();
}

void CMainFrame::OnSavedPictureWindowClosed(WPARAM wParam, LPARAM nIndex)
{
	if(m_pSavedPicDlg) delete m_pSavedPicDlg;
	m_pSavedPicDlg = NULL;
}

BOOL CMainFrame::RequestPictureToServer(CListCtrlEx& ListCtrl, int nItem, char* pszListName)
{
	CString strDateTime;
	char	szDateTime[20]={0,};
	char	szTerminalID[SIZE_TERMINALIDSTR+1]={0,};
	char	szUserID[SIZE_USERIDSTR+1]={0,};
	char	szUserName[SIZE_NAME+1]={0,};

	LVITEM     lv; memset(&lv, 0, sizeof(LVITEM));

	CString strListName = pszListName;

	if(strListName == "Monitor Result")
	{
		lv.iSubItem = 0;
		ListCtrl.GetItemText(nItem, MNT_TIME, szDateTime, sizeof(szDateTime));
		ListCtrl.GetItemText(nItem, MNT_TERMINAL, szTerminalID, sizeof(szTerminalID));
		ListCtrl.GetItemText(nItem, MNT_USERID, szUserID, sizeof(szUserID));
		ListCtrl.GetItemText(nItem, MNT_USERNAME, szUserName, sizeof(szUserName));

	}
	else if(strListName == "Log Search")
	{
		lv.iSubItem = 1;
		ListCtrl.GetItemText(nItem, ACL_TIME, szDateTime, sizeof(szDateTime));
		ListCtrl.GetItemText(nItem, ACL_TERMINAL, szTerminalID, sizeof(szTerminalID));
		ListCtrl.GetItemText(nItem, ACL_USERID, szUserID, sizeof(szUserID));
		ListCtrl.GetItemText(nItem, ACL_USERNAME, szUserName, sizeof(szUserName));
	}
	else
	{
		return FALSE;
	}

	
	lv.iItem = nItem;
	lv.mask        = TCIF_IMAGE;
	ListCtrl.GetItem(&lv);
	if(lv.iImage == 0) return FALSE;

	strDateTime = szDateTime;
	strDateTime.Remove('-');
	strDateTime.Remove(' ');
	strDateTime.Remove(':');

	PICTURE_INFO pi; memset(&pi, 0, sizeof(PICTURE_INFO));
	
	pi.ti.year = atoi(strDateTime.Mid(0,4));
	pi.ti.mon = atoi(strDateTime.Mid(4,2));
	pi.ti.day = atoi(strDateTime.Mid(6,2));
	pi.ti.hour = atoi(strDateTime.Mid(8,2));
	pi.ti.min = atoi(strDateTime.Mid(10,2));
	pi.ti.sec = atoi(strDateTime.Mid(12,2));
	pi.TerminalID = atoi(szTerminalID);
	pi.UserID = atoi(szUserID);
	if(pi.UserID == 0) pi.UserID = -1;

	PACKET_HEADER ph;
	memset(&ph, 0, sizeof(PACKET_HEADER));

	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_PICTURE;
	ph.ClientID = sc.cid;
	ph.Param3[0] = 0x01; // Get Picture
	ph.ExtraDataLen = sizeof(PICTURE_INFO);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)&pi, ph.ExtraDataLen);

	theApp.pSocket->SendPacket(ph, &pi);

	if(m_pSavedPicDlg == NULL)
	{
		m_pSavedPicDlg = new CPopupPictureDlg(this);
		m_pSavedPicDlg->m_pParentClient = (CWnd*)&ListCtrl;
		m_pSavedPicDlg->m_ImageType = 1;
		m_pSavedPicDlg->m_Index = 0;
		m_pSavedPicDlg->Create(CPopupPictureDlg::IDD, GetDesktopWindow());
	}

	CString strEventTime;
	strEventTime.Format("Time: %04d-%02d-%02d %02d:%02d:%02d", 
		pi.ti.year, pi.ti.mon, pi.ti.day,
		pi.ti.hour, pi.ti.min, pi.ti.sec);
	m_pSavedPicDlg->InitData(pi.TerminalID, pi.UserID, szUserName, strEventTime, NULL);
	m_pSavedPicDlg->DisplayWindow();
	m_pSavedPicDlg->ShowWindow(SW_SHOW);
	
	return TRUE;
}

BOOL CMainFrame::RequestMoiveToIBox(IBOX_MOVIE_INFO* pmvInfo)
{
	// 먼저 로컬 디스크에 해당 파일이 있는지 검사한다.
	CString strCaption;
	//strCaption.Format("wmPlayer%d", i);
	strCaption.Format("wmPlayer");
	HWND hWMP = ::FindWindow(NULL, strCaption);

	if(::IsWindow(hWMP) == FALSE)
	{
		ExecwmPlayerProc(1);
		GFSleep(1000);
		hWMP = ::FindWindow(NULL, strCaption);
	}	

	COPYDATASTRUCT cds; memset(&cds, 0, sizeof(COPYDATASTRUCT));
	IBOX_MOVIE_PROGRESS mvProgress; memset(&mvProgress, 0, sizeof(IBOX_MOVIE_PROGRESS));
	cds.cbData = sizeof(IBOX_MOVIE_PROGRESS);
	cds.lpData = (PVOID)&mvProgress;
	cds.dwData = WM_USER_INIT;
	::SendMessage(hWMP, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
			
	for(int ChannelID = 1; ChannelID < MAX_CHANNEL; ChannelID ++) // ChannelID는 0,1,2,3 이며 파일명에서는 1부터 4까지 이다.
	{
		pmvInfo->ChannelID = ChannelID;
		
		CString strMovieName;
		
		strMovieName.Format("%04d%02d%02d-%02d%02d%02d-%08d-%08d-%d.avi", 
			pmvInfo->TimeInfo.year, pmvInfo->TimeInfo.mon, pmvInfo->TimeInfo.day,
			pmvInfo->TimeInfo.hour, pmvInfo->TimeInfo.min, pmvInfo->TimeInfo.sec,
			pmvInfo->TerminalID, pmvInfo->UserID, ChannelID+1);

		sprintf(m_szMovieDir[pmvInfo->ChannelID], "%s\\Record\\TailGate\\%04d%02d%02d", theApp.m_szProgramDir, 
			pmvInfo->TimeInfo.year, pmvInfo->TimeInfo.mon, pmvInfo->TimeInfo.day);

		sprintf(m_szMoviePath[pmvInfo->ChannelID], "%s\\%s", m_szMovieDir[pmvInfo->ChannelID], strMovieName);	

#ifdef _DEBUG
//		DeleteFile(m_szMoviePath[pmvInfo->ChannelID]);
#endif

		mvProgress.CurrentBlock = 0;
		mvProgress.TotalBlock = 0;
		memcpy(mvProgress.szPath, m_szMoviePath[pmvInfo->ChannelID], MAX_PATH);
		cds.cbData = sizeof(IBOX_MOVIE_PROGRESS);
		cds.lpData = (PVOID)&mvProgress;
		cds.dwData = WM_USER_READY;

		if(::IsWindow(hWMP)) 
		{
			//cds.lpData = m_szMoviePath[i];
			//cds.cbData = sizeof(m_szMoviePath[i]);

			cds.dwData = WM_USER_READY;
			::SendMessage(hWMP, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
		}

		FILE* fp = fopen(m_szMoviePath[pmvInfo->ChannelID], "r");

		if(fp)
		{
			// 파일이 로컬 디스크에 존재한다.
			fclose(fp);
			cds.dwData = WM_USER_LOCAL;
			if(::IsWindow(hWMP)) 
			{
				::SendMessage(hWMP, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
			}
		}		
		else
		{
			// IBox로 동영상 요청
			PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));

			ph.Start = START_MARK;
			ph.Command = CMD_BYPASS_TO_IBOX;
			ph.ClientID = sc.cid;
			ph.TerminalID = pmvInfo->TerminalID;
			ph.Param3[0] = 0x01;
			ph.Param3[2] = ChannelID;
			memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
			ph.ExtraDataLen = sizeof(IBOX_MOVIE_INFO);

			theApp.pSocket->SendPacket(ph, pmvInfo); 

			SetTimer(ChannelID, TRANS_TIMEOUT, NULL);
	#ifdef _DEBUG
			message_output("동영상요청");
	#endif
		}
	}

	return TRUE;
}

BOOL CMainFrame::RequestPictureToIBox(int terminalID) //create 2012-04-03 by kyc
{
	if(m_bIsImageDownload==TRUE)
		return FALSE;

	m_bIsImageDownload=TRUE;

	m_nCompleteCount=0;
	IBOX_MOVIE_INFO mvInfo; memset(&mvInfo, 0, sizeof(IBOX_MOVIE_INFO));
	IBOX_MOVIE_PROGRESS mvProgress; memset(&mvProgress, 0, sizeof(IBOX_MOVIE_PROGRESS));
	memset(m_szMovieDir, 0, sizeof(m_szMovieDir));
	memset(m_szMoviePath, 0, sizeof(m_szMoviePath));
	m_rcvBlock = 0;
	for(int ChannelID = 0; ChannelID < MAX_CHANNEL; ChannelID ++) // ChannelID는 0,1,2,3 이며 파일명에서는 1부터 4까지 이다.
	{
		mvInfo.ChannelID = ChannelID;
		
		CString strMovieName;
		strMovieName.Format("ch_%d.jpg", ChannelID+1);
		SYSTEMTIME	time;
		GetLocalTime(&time);	
		CString strToday;
		strToday.Format("%04d%02d%02d", time.wYear, time.wMonth, time.wDay);


		sprintf(m_szMovieDir[mvInfo.ChannelID], "%s\\ROI\\img\\terminal_%d\\%s",theApp.m_szProgramDir, terminalID, strToday);
		sprintf(m_szMoviePath[mvInfo.ChannelID], "%s\\%s", m_szMovieDir[mvInfo.ChannelID], strMovieName);	

		mvProgress.CurrentBlock = 0;
		mvProgress.TotalBlock = 0;
		memcpy(mvProgress.szPath, m_szMoviePath[mvInfo.ChannelID], MAX_PATH); 

		FILE* fp = fopen(m_szMoviePath[mvInfo.ChannelID], "r");

		//if(fp)
		//{
		//	// 파일이 로컬 디스크에 존재한다.
		//	fclose(fp);
		//}		
		//else
		//{
			// IBox로 동영상 요청
			PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));

			ph.Start = START_MARK;
			ph.Command = 0x72;
			ph.ClientID = sc.cid;
			ph.TerminalID = terminalID;
			ph.Param3[0] = 0x01;
			ph.Param3[2] = ChannelID;
			memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
			ph.ExtraDataLen = sizeof(IBOX_MOVIE_INFO);

			theApp.pSocket->SendPacket(ph, &mvInfo); 

			SetTimer(ChannelID, TRANS_TIMEOUT, NULL);
		//}
	}
	return TRUE;
}

BOOL CMainFrame::RequestPictureToIBox(int terminalID, int channelID) //create 2012-04-03 by kyc
{
	m_nCompleteCount=0;
	IBOX_MOVIE_INFO mvInfo; memset(&mvInfo, 0, sizeof(IBOX_MOVIE_INFO));
	IBOX_MOVIE_PROGRESS mvProgress; memset(&mvProgress, 0, sizeof(IBOX_MOVIE_PROGRESS));
	memset(m_szMovieDir, 0, sizeof(m_szMovieDir));
	memset(m_szMoviePath, 0, sizeof(m_szMoviePath));
	m_rcvBlock = 0;

	mvInfo.ChannelID = channelID;
	
	CString strMovieName;
	strMovieName.Format("ch_%d.jpg", channelID);
	SYSTEMTIME	time;
	GetLocalTime(&time);	
	CString strToday;
		strToday.Format("%04d%02d%02d", time.wYear, time.wMonth, time.wDay);

	sprintf(m_szMovieDir[mvInfo.ChannelID], "%s\\ROI\\img\\terminal_%d\\%s",theApp.m_szProgramDir, terminalID, strToday);
	sprintf(m_szMoviePath[mvInfo.ChannelID], "%s\\%s", m_szMovieDir[mvInfo.ChannelID], strMovieName);	

	mvProgress.CurrentBlock = 0;
	mvProgress.TotalBlock = 0;
	memcpy(mvProgress.szPath, m_szMoviePath[mvInfo.ChannelID], MAX_PATH); 

	FILE* fp = fopen(m_szMoviePath[mvInfo.ChannelID], "r");

	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));

	ph.Start = START_MARK;
	ph.Command = 0x72;
	ph.ClientID = sc.cid;
	ph.TerminalID = terminalID;
	ph.Param3[0] = 0x01;
	ph.Param3[2] = channelID;
	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
	ph.ExtraDataLen = sizeof(IBOX_MOVIE_INFO);

	theApp.pSocket->SendPacket(ph, &mvInfo); 

	SetTimer(channelID, TRANS_TIMEOUT, NULL);

	return TRUE;
}
void CMainFrame::RequestPeopleCountUpdate(int terminalID)
{
	BYTE temp[1024]={0,};
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));

	ph.Start = START_MARK;
	ph.Command = 0x73;
	ph.ClientID = sc.cid;
	ph.TerminalID = terminalID;
	ph.Param3[0] = 0x01;
	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);
	//ph.ExtraDataLen = sizeof(IBOX_MOVIE_INFO);

	theApp.pSocket->SendPacket(ph, &temp); 

	SetTimer(73, TRANS_TIMEOUT, NULL);
}

void CMainFrame::RequestROICountUpdate(int terminalID)
{
//	BYTE temp[1024]={0,};
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));

	ph.Start = START_MARK;
	ph.Command = 0x73;
	ph.ClientID = sc.cid;
	ph.TerminalID = terminalID;
	ph.Param3[0] = 0x02;
	memset(ph.ErrorCode, 0x30, LEN_ERRORCODE);

	theApp.pSocket->SendPacket(ph); 

	SetTimer(73, TRANS_TIMEOUT, NULL);
}

void CMainFrame::RequestPictureToIBox(CPtrList* pTerminalList) 
{
	//m_ImageLoadTerminalList.AddTail(&d_ID);		
	
	memcpy(&m_ImageLoadTerminalList,pTerminalList,sizeof pTerminalList);

	long* pTerminalID = NULL;
	BOOL bResult = FALSE;
	//CString strPath;
	POSITION	pos1, pos2;

	for( pos1 = pTerminalList->GetHeadPosition(); ( pos2 = pos1 ) != NULL; )
	{
		if( (long*)pTerminalList->GetNext(pos1) != NULL )
		{
			pTerminalID = (LONG*)pTerminalList->GetAt( pos2 ); // Save the old pointer for deletion.
			m_ImageLoadTerminalList.AddTail(pTerminalID);
			bResult = TRUE;		
		}
		if(bResult == TRUE) 
		{
			pTerminalList->RemoveAt( pos2 );
		}
	}
	CheckRequestPictureToIBox();
	//return m_EventList.GetCount();

}

void CMainFrame::CheckRequestPictureToIBox() 
{
	long* pTerminalID = NULL;
	BOOL bResult = FALSE;
	//CString strPath;
	POSITION	pos1, pos2;

	for( pos1 = m_ImageLoadTerminalList.GetHeadPosition(); ( pos2 = pos1 ) != NULL; )
	{
		if( (LONG*)m_ImageLoadTerminalList.GetNext(pos1) != NULL )
		{
			pTerminalID = (LONG*)m_ImageLoadTerminalList.GetAt( pos2 ); // Save the old pointer for deletion.
			long terminalID=(long)pTerminalID;
			RequestPictureToIBox(terminalID);
			bResult = TRUE;		
		}
		if(bResult == TRUE) 
		{
			m_ImageLoadTerminalList.RemoveAt( pos2 );
		}
		break;
	}
}


void CMainFrame::OnMenuDbBackup() 
{
	// TODO: Add your command handler code here
	if(!sc.logon.auth.dataBackup)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	DWORD dwError = theApp.udb.dbBackup();
	if(RSP_OK == dwError)
	{
		theApp.udb.dbDisconnect();
		theApp.udb.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
		long jobDest = 0;
		AfxMessageBox("Database backup is completed !!!");
	}
	else
	{
		theApp.udb.ErrorMessage("[MDB_Backup] Database backup is failed !!!");
	}
}

void CMainFrame::OnMapEventLog() 
{

	/*
	if(!sc.logon.auth.mgrTerminal) // 단말기 관리 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	*/

	//CLogMapEventDlg	dlg;
	CLogSearchMainDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_BasicTabID = TAB_MAP_EVENT;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMapSetDrawing() 
{
	if(sc.logon.auth.mgrScope != 2) // 전체 관리자만
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CMapSetDrawingDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMapSetTerminal() 
{
	if(sc.logon.auth.mgrScope != 1 && sc.logon.auth.mgrScope != 2) // 사업장관리자 or 전체 관리자만
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CMapSetTerminalDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnNoticeSend() 
{
	// TODO: Add your command handler code here
	if(sc.logon.auth.mgrScope == 0) // 부서관리자는 제외
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CNoticeDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();		
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMenuImportUser() 
{
	if(!sc.logon.auth.regEmploye)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CImportUserDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();		
	sc.pTopDlg = NULL;

}


void CMainFrame::OnMenuSetPrintPage() 
{
	// TODO: Add your command handler code here
	CPrintDialog printDlg(TRUE); //프린터 설정 DLG 생성
	AfxGetApp()->GetPrinterDeviceDefaults(&printDlg.m_pd);
	// 기존 설정값 지정
	LPDEVMODE pDevMode = printDlg.GetDevMode();
	LoadPrinterDevmode(&pDevMode->dmPaperSize, &pDevMode->dmOrientation, _T("People Count"));
	printDlg.m_pd.hDevMode = pDevMode;
	if(printDlg.DoModal() != IDOK) return; // Get printer settings from user
	// 설정값 저장
	SavePrinterDevmode(pDevMode->dmPaperSize, pDevMode->dmOrientation, _T("People Count"));	
}


void CMainFrame::OnMenuDataQuery() 
{
	// TODO: Add your command handler code here
	if(!sc.logon.auth.outEmploye || !sc.logon.auth.outVisitor) // 사원, 방문객 조회 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CDataQueryDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;		
}

void CMainFrame::OnMenuSearchUser() 
{
	// TODO: Add your command handler code here
	if(!sc.logon.auth.outEmploye || !sc.logon.auth.outVisitor) // 사원, 방문객 조회 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSearchUserDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;		
}

void CMainFrame::OnSetWiegandIn() 
{
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSetWiegandInDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.m_ClientID = sc.cid;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnSetWiegandOut() 
{
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSetWiegandOutDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMenuWorkingTimeDownload() 
{
	// TODO: Add your command handler code here
	if(!sc.logon.auth.mgrTerminal)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CSyncTerminalDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_pListView = NULL;
	dlg.m_SendType = CMD_WORKING_TIME;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}


void CMainFrame::OnMenuImportLog() 
{
	// TODO: Add your command handler code here
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CImportLogDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();		
	sc.pTopDlg = NULL;	
}
void CMainFrame::OnMenuGroupShiftSettins() 
{
	// TODO: Add your command handler code here
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CShiftGroupDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();		
	sc.pTopDlg = NULL;		
	
}

void CMainFrame::OnAccessShiftSchedule() 
{
	// TODO: Add your command handler code here
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CAccessShiftScheduleDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();		
	sc.pTopDlg = NULL;		
}

void CMainFrame::OnRegWorkShift() 
{
	if(!sc.logon.auth.regWork) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CRegWorkShiftDlg	dlg;
	dlg.DoModal();
}

void CMainFrame::OnRegWorkType() 
{
	if(!sc.logon.auth.regWork) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CRegWorkTypeDlg	dlg;
	dlg.DoModal();
}

void CMainFrame::OnSetEmployeWork() 
{
	if(!sc.logon.auth.setWork) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSetEmployeWorkDlg	dlg;
	dlg.DoModal();
}

void CMainFrame::OnRegPayMoney() 
{
	if(!sc.logon.auth.regMoney) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CRegPayMoneyDlg	dlg;
	dlg.DoModal();
}

void CMainFrame::OnSetSpecialShift() 
{
	if(!sc.logon.auth.setWork) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSetSpecialShiftDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnExecWorkProcess() 
{
	if(!sc.logon.auth.regWork || !sc.logon.auth.setWork) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	// 근태 처리
	CExecWorkProcessDlg	dlg;
	dlg.DoModal();
}

void CMainFrame::OnModifyWorkResult() 
{
	if(!sc.logon.auth.modWork) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CModifyWorkResultDlg dlg;

	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnOutputPeriodResult() 
{
	// 기간별 근태 결과 조회
	COutputPeriodResultDlg dlg;

	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnOutputPersonResult() 
{
	// 개인별 근태 결과 조회
	COutputPersonResultDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnOutputWorkState() 
{
	// 지각, 조퇴, 결근 조회
	COutputWorkStateDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnOutputExceptRecord() 
{
	// 외근, 중퇴 등 근무 제외된 기록 조회
	COutputExceptRecordDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnExecWorkSummary() 
{
	if(!sc.logon.auth.regWork || !sc.logon.auth.setWork) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CExecWorkSummaryDlg	dlg;
	dlg.DoModal();
}

void CMainFrame::OnOutputPeriodSummary() 
{
	// 기간별 집계 조회
	COutputPeriodSummaryDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnOutputPersonSummary() 
{
	// 개인별 집계 조회
	COutputPersonSummaryDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnModifyWorkSummary() 
{
	if(!sc.logon.auth.modWork) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	// 근태 집계 조회
	CModifyWorkSummaryDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnTransWorkResult() 
{
	if(!sc.logon.auth.regWork) // 권한 체크(근태 등록 권한)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	// 근태 결과 전송
	CTransWorkResultDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;	
}

void CMainFrame::OnMenuProgramHelp() 
{
	// TODO: Add your command handler code here
	CString strPath;
	strPath.Format("%sHelp\\UnisHelp.chm", theApp.m_szProgramDir);

	HtmlHelp(NULL, strPath, HH_DISPLAY_TOPIC, 0);
}

void CMainFrame::OnCompareLog() 
{
	if(sc.logon.auth.mgrScope != 2) // 전체 관리자만
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
}


void CMainFrame::OnMenuAppLink() 
{
	// TODO: Add your command handler code here
	char szFileName[MAX_PATH+1]={0,};
	GetPrivateProfileString("Application Link", "Path", "", szFileName, sizeof szFileName, theApp.m_szINIPath);

	WinExec(szFileName, SW_SHOW);
}

void CMainFrame::OnEmergencyRelease() 
{
	if(sc.logon.auth.mgrScope != 2) // 전체 관리자만
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSyncTerminalDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_pListView = NULL;
	dlg.m_SendType = CMD_SET_EMERGENCY;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}


void CMainFrame::OnUserFileDownload() 
{
	if(!sc.logon.auth.mgrTerminal) // 단말기 관리 권한
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CUserFileDownloadDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMakeLogFile() 
{
	CMakeLogFileDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnMergeLogFile() 
{
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CMergeLogFileDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnBlacklistDelete() 
{
	if(!sc.logon.auth.delBlacklist) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->DeleteCheckedBlacklist();
}


void CMainFrame::OnOutputMealHistory() 
{
	CMealHistory dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
	
}

void CMainFrame::OnMenuSetMealpay() 
{
	if(!sc.logon.auth.setMeal) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CRegMealpay	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
	
}

void CMainFrame::OnOutputMealPost() 
{
	if(!sc.logon.auth.modMeal) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	COutputMealResult	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
	
}

void CMainFrame::OnMealAddCode() 
{
	if(!sc.logon.auth.regMeal) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CMealAddCodeDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
	
}

void CMainFrame::OnMealAddMealcode() 
{
	if(!sc.logon.auth.regMeal) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CMealAddMealCodeDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
	
}


void CMainFrame::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	if(nIDEvent == 100)
	{
		// UNIS, UDB Server 연결 체크
		KillTimer(nIDEvent);
		if(theApp.pSocket->fConnSvr == 0)
		{
			// Try connect to unis server
			ConnectServer();
		}

		BYTE retVal = theApp.udb.dbExecuteQuery("select L_Status from tStatusCheck");

		if(retVal != RSP_OK)
		{
			theApp.udb.dbDisconnect();
			theApp.udb.svrDisconnect();
			
			// Try connect to udb server
			if(theApp.udb.svrConnect(sc.udbServerIP, sc.udbServerPort, theApp.m_szUDBVersion) == RSP_OK)
			{
				if(theApp.udb.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
				{
					theApp.udb.svrDisconnect();
				}
			}
		}
		SetTimer(100, 5000, NULL);

	}

	//NVR Tab Click  
	else if(nIDEvent == 200)
	{
		KillTimer(nIDEvent);		

#ifdef _NVR
		((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->CheckImageDBToServer();
#endif
	}
	else
	{
		KillTimer(nIDEvent);
		PACKET_HEADER	ph;
		memset(&ph, 0x00, BLOCKHEADSIZE);
		ph.Start = START_MARK;
		ph.Command = CMD_BYPASS_TO_IBOX;
		ph.ClientID = sc.cid;
		memcpy(ph.ErrorCode, "1010", 4); // Server Response TimeOut
		ph.ExtraDataLen = 0;

		OnSocketReceive((BYTE*)&ph, BLOCKHEADSIZE);
	}	

	CFrameWnd::OnTimer(nIDEvent);
}

BOOL CMainFrame::ExecwmPlayerProc(long nChannel)
{
	BOOL rc = FALSE;
	
	STARTUPINFO si = { 0 };
	si.cb = sizeof(si);
	si.dwFlags = STARTF_USESHOWWINDOW;
	si.wShowWindow = SW_HIDE;
	
	PROCESS_INFORMATION pi = { 0 };
	char  szCmdLine[1024];
	
	//for(int i=1; i<MAX_CHANNEL; i++)
//	{
		//sprintf(szCmdLine, "%s\wmPlayer.exe %d", theApp.m_szProgramDir, nChannel);
	sprintf(szCmdLine, "%s\\wmPlayer.exe", theApp.m_szProgramDir);
		rc = ::CreateProcess(NULL, (LPTSTR)szCmdLine, NULL, NULL, FALSE, 
			NORMAL_PRIORITY_CLASS, NULL, NULL, &si, &pi);
		
		// close process and thread handles now (app will continue to run)
		if (pi.hProcess)
			::CloseHandle(pi.hProcess);
		if (pi.hThread)
			::CloseHandle(pi.hThread);
	//}
	
	return rc;
}

int CMainFrame::KillwmPlayerProc()
{
	CString strCaption;
	//strCaption.Format("wmPlayer%d", i);
	strCaption.Format("wmPlayer");
	HWND hWMP = ::FindWindow(NULL, strCaption);
	COPYDATASTRUCT cds; memset(&cds, 0, sizeof(COPYDATASTRUCT));
	cds.cbData = 0;
	cds.lpData = NULL;
	cds.dwData = WM_USER_CLOSE;
	if(::IsWindow(hWMP)) 
	{
		::SendMessage(hWMP, WM_COPYDATA, (WPARAM)NULL, (LPARAM)&cds);
	}
/*
	if(::IsWindow(hWMP) == FALSE)
	int	nCount = 0;
	CREATESNAPSHOT	CreateToolhelp32Snapshot; 
	PROCESSWALK		Process32First; 
	PROCESSWALK		Process32Next; 
	HANDLE kernel = NULL;
	HANDLE snapshot = NULL;
	PROCESSENTRY32 proc;
	
	kernel = GetModuleHandle("KERNEL32.DLL");
	if(kernel == NULL) 
		return FALSE;
	
	CreateToolhelp32Snapshot = (CREATESNAPSHOT)GetProcAddress((HINSTANCE)kernel, "CreateToolhelp32Snapshot"); 
	Process32First = (PROCESSWALK)GetProcAddress((HINSTANCE)kernel, "Process32First"); 
	Process32Next  = (PROCESSWALK)GetProcAddress((HINSTANCE)kernel, "Process32Next"); 
	
	if (NULL == CreateToolhelp32Snapshot || NULL == Process32First || NULL == Process32Next)
	{
		//m_ctlmsg.SetWindowText("Load library failed (KERNEL32.DLL)");
		return 0;
	}
	
	proc.dwSize = sizeof(proc);
	
	snapshot = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
	
	Process32First(snapshot, &proc);
	
	do
	{
		CString exeFile = proc.szExeFile;
		exeFile.MakeLower();
		
		if(exeFile.Find("wmPlayer.exe") != -1)
		{
			HANDLE hProcess = OpenProcess(PROCESS_TERMINATE, 0, proc.th32ProcessID);
			TerminateProcess(hProcess, (unsigned)-1);
			Sleep(500);
		}
		
	} while (Process32Next(snapshot, &proc) == TRUE);
	
	CloseHandle(snapshot);
*/	
	return TRUE;
}

void CMainFrame::OnRegCenter() 
{
}

void CMainFrame::OnClockManager() 
{
}


void CMainFrame::OnBranchUser() 
{
}

void CMainFrame::OnInactiveUser() 
{
}

void CMainFrame::OnSearchMethodEmploye() 
{
	CSearchMethodDlg dlg;
	dlg.jobType = JOB_CLASS_EMPLOYE;
	dlg.pViewList = &((CViewEmploye*)theApp.pChildView[VIEW_EMPLOYE])->m_lclist;
	
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnExternalControl()
{
#ifdef _EXT_CONTROLLER
	CViewExternalControl dlg;
	dlg.DoModal();
#endif
}

void CMainFrame::OnSearchMethodVisitor() 
{
	CSearchMethodDlg dlg;
	dlg.jobType = JOB_CLASS_VISITOR;
	dlg.pViewList = &((CViewVisitor*)theApp.pChildView[VIEW_VISITOR])->m_lclist;
	
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnBlacklistDownload() 
{
	if(!sc.logon.auth.mgrTerminal || !sc.logon.auth.chgBlacklist)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	if(((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->m_lclist.GetCheckedItemCount() == 0)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_NOSELECT));
		return;
	}
	
	CSyncTerminalDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_strTitle = theApp.multiLang->GetTextItem(TDC_BLACKLIST_DOWNLOAD);
	dlg.m_pListView = &((CViewBlacklist*)theApp.pChildView[VIEW_BLACKLIST])->m_lclist;
	dlg.m_SendType = CMD_SEND_USER3;
	dlg.m_ClientID = sc.cid;
	dlg.m_ProcessCount = 0;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnSetTerminalShutdown() 
{
	if(!sc.logon.auth.setShutdown)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSyncTerminalDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_strTitle = theApp.multiLang->GetTextItem(TDS_SET_TERMINAL_SHUTDOWN);
	dlg.m_pListView = NULL;
	dlg.m_SendType = CMD_TERMINAL_LOCK_CONTROL;
	dlg.m_procType = 1; // 단말기 폐쇄 설정
	dlg.m_ClientID = sc.cid;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnReleaseTerminalShutdown() 
{
	if(!sc.logon.auth.setShutdown)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSyncTerminalDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.m_strTitle = theApp.multiLang->GetTextItem(TDS_SET_TERMINAL_SHUTDOWN);
	dlg.m_pListView = NULL;
	dlg.m_SendType = CMD_TERMINAL_LOCK_CONTROL;
	dlg.m_procType = 0; // 단말기 폐쇄 해지
	dlg.m_ClientID = sc.cid;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}


void CMainFrame::OnSetRegionAdmin() 
{
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSetRegionAdminDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnOutputMealPerson()
{
	if(!sc.logon.auth.modMeal) // 권한 체크
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	COutputMealPersonDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

void CMainFrame::OnSynchCenter() 
{
#ifdef _SHOPRITE_ACCESS
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSynchCenterDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
#endif
}

#ifdef _NVR
void CMainFrame::OnCCTVLiveConfig()
{
	if(m_IsNvrLicense == FALSE) return;
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
//	((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->m_Api.Setup();
	CCCTVConfigDlg dlg;
	dlg.DoModal();


	((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->GetDeviceInfo();
}

void CMainFrame::OnCCTVLiveImageDB()
{
	if(m_IsNvrLicense == FALSE) return;
	
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}

	CCCTVImageDB dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
}


void CMainFrame::ShowCCTVRecViewer(int nTid, int nYear, int nMonth, int nDay, int nHour, int nMinute, int nSecond)
{
	if(m_IsNvrLicense == FALSE) return;

	if(m_pCCTVEventRecDlg == NULL)
	{
		m_pCCTVEventRecDlg = new CCCTVEventRecDlg(this);
		m_pCCTVEventRecDlg->Create(CCCTVEventRecDlg::IDD, GetDesktopWindow());
		OutputDebugString("recview create...\n\n");
	}
	
	int nPreCh1, nPreCh2, nPreCh3, nPreCh4;
	int nMaxPre, nMaxPost;
	GetPrePost(nTid, &nPreCh1, &nPreCh2, &nPreCh3, &nPreCh4, &nMaxPre, &nMaxPost);

	m_pCCTVEventRecDlg->InitData(nYear, nMonth, nDay, nHour, nMinute, nSecond, nPreCh1, nPreCh2, nPreCh3, nPreCh4, nMaxPre, nMaxPost);
	m_pCCTVEventRecDlg->DisplayWindow();
	m_pCCTVEventRecDlg->ShowWindow(SW_SHOW);
	m_pCCTVEventRecDlg->Run();
}

void CMainFrame::OnCCTVLiveFullRec()
{
	if(m_IsNvrLicense == FALSE) return;

	OnCCTVRecViewerClosed(0, 0);

	CCCTVFullRecDlg dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
}

void CMainFrame::OnCCTVRecViewerClosed(WPARAM wParam, LPARAM lParam)
{
	if(m_pCCTVEventRecDlg)
	{
		OutputDebugString("Rec Viewer Close Prev\n\n");
		m_pCCTVEventRecDlg->m_bStopFlag = TRUE;
		m_pCCTVEventRecDlg->OnBtnRecstop();
//		OutputDebugString("Rec Viewer StopRecPlay()");
		delete m_pCCTVEventRecDlg;
		OutputDebugString("Rec Viewer Close Next\n\n");
		m_pCCTVEventRecDlg = NULL;
	}
}

void CMainFrame::GetPrePost(int nTid, int *nCh1, int *nCh2, int *nCh3, int *nCh4, int *nMaxPre, int *nMaxPost)
{
	BYTE retVal;

	long Len;
	/*
	long nChannel1, nChannel2, nChannel3, nChannel4;
	

	CString strQ;
	strQ.Format("where L_ID = %d", nTid);
	retVal = theApp.udb.dbRecordRead("tTerminal", 4, strQ,
		"L_NvrChannel1", COL_LONG, &nChannel1, sizeof(nChannel1), &Len,
		"L_NvrChannel2", COL_LONG, &nChannel2, sizeof(nChannel2), &Len,
		"L_NvrChannel3", COL_LONG, &nChannel3, sizeof(nChannel3), &Len,
		"L_NvrChannel4", COL_LONG, &nChannel4, sizeof(nChannel4), &Len);

	if(retVal != RSP_OK)
	{
		CString strMsg;
		strMsg.Format("tTerminal NVR Channel Info Get Fail!! ==> Tid:[%d]", nTid);
		AfxMessageBox(strMsg);
		return ;
	}
	*/

#ifdef _NVR
	long nRecType, nPreValue, nPostValue;
	retVal = theApp.udb.dbFetchRead("tNvrChannelConfig", 3, "",	
		"L_RecType", COL_LONG, &nRecType, sizeof(LONG), &Len,
		"L_PreRecord", COL_LONG, &nPreValue, sizeof(LONG), &Len,
		"L_PostRecord", COL_LONG, &nPostValue, sizeof(LONG), &Len);

	int idx = 0;
	int nArrayPre[4] = {0,};
	int nPre = 0, nPost = 0;
	while(retVal == RSP_OK)
	{
		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			/*
			if(nRecType == 1)	//전체화면
			{
				nArrayPre[idx] = 0;
			}
			else
			{
				nArrayPre[idx] = nPreValue;
			}
			*/
			nArrayPre[idx] = nPreValue;

			if(nPre < nPreValue)
			{
				nPre = nPreValue;
			}

			if(nPost < nPostValue)
			{
				nPost = nPostValue;
			}
			idx ++;
		}
	}
	if(retVal == RSP_ERROR)
	{
		theApp.udb.ErrorMessage("[R:tNvrChannelConfig] Read Fail!");
	}
	else
	{
		*nMaxPre = nPre;
		*nMaxPost = nPost;
		*nCh1 = nArrayPre[0];
		*nCh2 = nArrayPre[1];
		*nCh3 = nArrayPre[2];
		*nCh4 = nArrayPre[3];
	}
	theApp.udb.dbFetchEnd();
#endif //_NVR
}


void CMainFrame::SetOSDText(BYTE obj, int ch, int idx, int x, int y, LPSTR txt, COLORREF txtColor)
{
	// 사용안함
	
	LOGFONT txtFont = {0,};

	txtFont.lfHeight = 12;//-14;
//	txtFont.lfWidth = 10;
	txtFont.lfEscapement = 0;
	txtFont.lfOrientation = 0;
	txtFont.lfWeight = 600;
	txtFont.lfItalic = 0;
	txtFont.lfUnderline = 0;
	txtFont.lfStrikeOut = 0;
	txtFont.lfCharSet = DEFAULT_CHARSET;
	txtFont.lfOutPrecision = OUT_CHARACTER_PRECIS;
	txtFont.lfClipPrecision = CLIP_CHARACTER_PRECIS;
	txtFont.lfQuality = PROOF_QUALITY;
	txtFont.lfPitchAndFamily = DEFAULT_PITCH|FF_ROMAN;
	strcpy(txtFont.lfFaceName, "ms sans serif");

	m_ClientApi.SetOSDFont(1, txtFont);
	m_ClientApi.SetOSD(obj, ch, idx, x, y, txt, COLORREF(RGB(127,255,23)));
}


BOOL CMainFrame::CheckNvrLicense(NVR_LICENSE_INFO& License)
{
#ifndef _NVR
	return TRUE;
#endif
//	HKEY	hKey;
	DWORD   dwType = 0;
	DWORD	dwKeyLen = 64;
	BYTE	bNvrLicense[64]={0,};
	BYTE	bTargetBuf[1024]={0,};
	int		idx = 0;
//	NVR_LICENSE_INFO License; memset(&License, 0 ,sizeof(License));
	PACKET_HEADER ph; memset(&ph, 0, sizeof(PACKET_HEADER));

//	if(RegOpenKey(HKEY_LOCAL_MACHINE, _T("SOFTWARE\\UNIS"), &hKey) == ERROR_SUCCESS)
	{
//		RegQueryValueEx(hKey, "License", NULL, &dwType, (LPBYTE)bNvrLicense, &dwKeyLen);
//		RegCloseKey(hKey);
 		
		CTime current = CTime::GetCurrentTime();
		CString strExpireDate(License.ExpireDate);
		CTime timeExpire(atoi(strExpireDate.Left(4)), atoi(strExpireDate.Mid(4,2)), atoi(strExpireDate.Mid(6,2)), 
			atoi(strExpireDate.Mid(8,2)), atoi(strExpireDate.Mid(10,2)), atoi(strExpireDate.Mid(12,2)));
		
		CTimeSpan timeSpan = timeExpire - current;

		/*
		// Remained date
		int days = timeSpan.GetDays();
		int hour = timeSpan.GetHours();
		int min = timeSpan.GetMinutes();
		*/

		int day = timeExpire.GetDay();
		int month = timeExpire.GetMonth();
		int year = timeExpire.GetYear();

		CString strWarningMsg;
	
		if(timeSpan.GetTotalMinutes() > 0) 
		{
			strWarningMsg.Format("This version can be used until %d/%d/%d only for evaluating of NVR", day, month, year);

			((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->UpdateLicenseText(strWarningMsg);

			sc.NvrLicense.LicenseFlag.Expire = FALSE;
			m_IsNvrLicense = TRUE;
			return TRUE;
		}
		else
		{
			//strWarningMsg.Format("This version is expired when %d/%d/%d.\nPlease contact to 'http://www.unioncomm.co.kr'.", day, month, year);
			strWarningMsg.Format("This version is expired when %d/%d/%d.", day, month, year);

			((CViewCCTVLive *)theApp.pChildView[VIEW_CCTVLIVE])->UpdateLicenseText(strWarningMsg);

			sc.NvrLicense.LicenseFlag.Expire = TRUE;
			m_IsNvrLicense = FALSE;
		}
	}

	return FALSE;	
}

#endif //_NVR

//DVR
void CMainFrame::OnDVRConfig()
{
	CDVRConfigDlg dlg;
	dlg.DoModal();
}
//~DVR

void CMainFrame::OnSetDatabaseConfig()
{
	if(sc.logon.uid != 0) // 마스타만 허용
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return;
	}
	CSetDatabaseConfigDlg	dlg;
	sc.pTopDlg = &dlg;
	dlg.DoModal();
	sc.pTopDlg = NULL;
}

//Mobile Key
void CMainFrame::OnSetMobileKey()
{
	if(sc.logon.auth.mgrScope != 2)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return ;
	}

	CSetMobileKeyDlg dlg;
	dlg.DoModal();
}

void CMainFrame::OnMobilekeyBatch()
{
	if(sc.logon.auth.mgrScope != 2)
	{
		AfxMessageBox(theApp.multiLang->GetTextItem(TDS_FAIL_AUTHORITY));
		return ;
	}
	
	CMobileKeyManageDlg dlg;
	dlg.DoModal();
}


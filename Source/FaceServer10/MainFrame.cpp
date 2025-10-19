// MainFrame.cpp : implementation of the CMainFrame class
//

#include "stdafx.h"
#include "FaceServer.h"

#include "MainFrame.h"
#include "NTServiceThread.h"
#include "MsgOutThread.h"
#include "Util.h"
#include "CheckThread.h"
#include "DBFunction.h"
#include "../Common/UCSocketClient/UCSocketClientType.h" 

#include "User.h"
#include "AuthThread.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// 전역 변수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
HANDLE				g_hEventMsgOut;
CPtrList			g_lstMsgOut;
CPtrList			g_AuthList;			// 인증요청 list
char				g_szInstallPath[MAX_PATH+1];

CCheckThread		*g_pCheckThread;
CMsgOutThread		*g_pMsgOutThread;


/////////////////////////////////////////////////////////////////////////////
// CMainFrame

IMPLEMENT_DYNCREATE(CMainFrame, CFrameWnd)

BEGIN_MESSAGE_MAP(CMainFrame, CFrameWnd)
	//{{AFX_MSG_MAP(CMainFrame)
	ON_MESSAGE(WM_THREAD_REQUEST, OnThreadMessage)
	ON_MESSAGE(UM_SOCKET_CLOSE, OnSocketClose)
	ON_MESSAGE(UM_SOCKET_RECEIVE, OnSocketReceive)
	ON_WM_CREATE()
	ON_WM_COPYDATA()
	ON_WM_CLOSE()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

static UINT indicators[] =
{
	ID_SEPARATOR,           // status line indicator
	ID_INDICATOR_CAPS,
	ID_INDICATOR_NUM,
	ID_INDICATOR_SCRL,
};

/////////////////////////////////////////////////////////////////////////////
// CMainFrame construction/destruction

CMainFrame::CMainFrame()
{
	// TODO: add member initialization code here

	g_pCheckThread = NULL;
	m_pCmdDownThread = NULL;	

	g_hEventMsgOut = CreateEvent(NULL, TRUE, FALSE, NULL);
	g_pMsgOutThread = NULL;
	g_lstMsgOut.RemoveAll();
	
	m_hAuthEvent = CreateEvent(NULL, TRUE, FALSE, NULL);

	m_pUser = NULL;
//	m_pTerminal = NULL;
	
	m_bTerminate = FALSE;

	InitializeGCS(GCS_MSGOUT, "csMsgOut");
	
//	m_pTerminalPool = new CTerminalSocketPool(*this);	
	
	// Initialize Global CS
	InitializeGCS(GCS_AUTH, "csAuth");
	InitializeGCS(GCS_LOGREQ, "csLogReq");
	InitializeGCS(GCS_PICTURE, "csPicture");
	
	InitializeGCS(GCS_TCMDDOWN, "csCmdDown"); // pack #1.
	
	m_hUCBioAPI = NULL;
	m_hUCBioAPIForVerify = NULL;
}

CMainFrame::~CMainFrame()
{
	SAFE_DELETE(m_pNTServiceThread);	
	NCore::OnExit(NFalse);
}

int CMainFrame::OnCreate(LPCREATESTRUCT lpCreateStruct)
{
	if (CFrameWnd::OnCreate(lpCreateStruct) == -1)
		return -1;


	message_output("CMainFrame::OnCreate() Start");
	
	bStopProcess = false;
	
	m_Arg.argc = 2;
	m_Arg.argv[1] = ((CFaceServerApp *)AfxGetApp())->m_lpCmdLine;
	m_Arg.hWnd = m_hWnd;
	
	// NT계열과 98계열을 구분하여 처리하기 위함이다.
	m_dwPlatformId = GetOsVersion();
	
	m_fInitializeServer = false;
	
#ifndef _DEBUG
	m_pNTServiceThread = new CNTServiceThread(*this);
#endif
	
	if(stricmp(m_Arg.argv[1], "-v") == 0 ||
		stricmp(m_Arg.argv[1], "-i") == 0 ||
		stricmp(m_Arg.argv[1], "-u") == 0)
	{
		if(stricmp(m_Arg.argv[1], "-i") == 0)
		{
			
		}	
		return true;
	}
	
	if(theApp.pSocket == NULL)
	{
		return 0;
	}
	theApp.pSocket->RegisterWnd(m_hWnd);
	
	//Neurotechnology SDK 10 라이센스 체크
	const NChar * components = { N_T("Biometrics.FaceMatchingFast") };
	if (!NLicense::ObtainComponents(N_T("/local"), N_T("5000"), components))
	{
		components = { N_T("Biometrics.FaceMatching") };
		if (!NLicense::ObtainComponents(N_T("/local"), N_T("5000"), components))
		{
			message_output("Could not obtain licenses for components");
			m_bLicense = FALSE;
		}
		else
		{
			message_output("Find License - Biometrics.FaceMatching");
			m_bLicense = TRUE;
		}
		
	}
	else
	{
		message_output("Find License - Biometrics.FaceMatchingFast");
		m_bLicense = TRUE;
	}

	//Main DB 연결 시도
	DBConnect_Main();
	
	InitializeServer();	
	
	g_pCheckThread = new CCheckThread(*this);

	// Message Thread 생성
	g_pMsgOutThread = new CMsgOutThread(*this);

	m_pAuthThread = new CAuthThread(*this);

// 	if(!DBGetServerConfig())
// 	{
// 		return FALSE;
// 	}
	// 서버 홀딩 방지용 Wath Dog 기능
	SetTimer(TIMER_ID_WATCH_DOG, TIME_WATCH_DOG_SEC*1000, NULL); // Watch Dog 주기적으로 Write함
	
	WatchDog_Enable(true);
	


	return 0;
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


void CMainFrame::RequestLogon()
{
	message_output("Logon Request!!!");
	
	// 클라이언트 로그온
	PACKET_HEADER	ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	char name[MAX_COMPUTERNAME_LENGTH+1];
	gethostname(name, sizeof name);
	
	hostent *hent = gethostbyname(name);
	
	strcpy(theApp.m_szAppVersion, "FaceServer");
	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_CLIENTLOGON;
	ph.Param1 = 0;
	ph.Param3[0] = 0x02;		//UNIS_FaceServer 로그인
	ph.Param3[2] = MAJOR_PROTOCOL_VER;
	ph.Param3[3] = MINOR_PROTOCOL_VER;
	memcpy(&ph.Param2, *hent->h_addr_list, 4);
	ph.ExtraDataLen = strlen(theApp.m_szAppVersion);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)theApp.m_szAppVersion, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, theApp.m_szAppVersion);
}

DWORD CMainFrame::GetOsVersion()
{
	//+----------	+------------+-------+-------+-------------------------------------------------------+
	//| Version		| PlatformId | Major | Minor | other
	//+----------	+------------+-------+-------+-------------------------------------------------------+
	//| Win95		|      1     |   4   |   0   | 
	//| Win98		|      1     |   4   |  10   |
	//| WinME		|      1     |   4   |  90   |
	//| WinNT351	|      2     |   3   |  51   |
	//| WinNT4		|      2     |   4   |   0   |
	//| WinXP		|      2     |   5   |   1   |
	//| WinCE		|      3     |   ?   |   ?   |
	//| WinLH		|      2     |   6   |   0   |
	//|	Win7		|      2     |   6   |   1   |  OSVERSIONINFOEX.wProductType == VER_NT_WORKSTATION
	//|	Win2008 R2	|      2     |   6   |   1   |  OSVERSIONINFOEX.wProductType != VER_NT_WORKSTATION    
	//|	Win2008		|      2     |   6   |   0   |  OSVERSIONINFOEX.wProductType != VER_NT_WORKSTATION    
	//| WinVISTA	|      2     |   6   |   0   |  OSVERSIONINFOEX.wProductType == VER_NT_WORKSTATION    
	//| Win2003 R2  |      2     |   5   |   2   |	GetSystemMetrics(SM_SERVERR@) != 0	
	//| Win2003     |      2     |   5   |   2   |	GetSystemMetrics(SM_SERVERR@) == 0	
	//| Win2000     |      2     |   5   |   0   |
	//+----------	+------------+-------+-------+-------------------------------------------------------+
	OSVERSIONINFOEX osvi = {0};
	osvi.dwOSVersionInfoSize = sizeof(OSVERSIONINFOEX);
	GetVersionEx((OSVERSIONINFO*)&osvi);	
	
	
	return osvi.dwPlatformId;
}

LRESULT CMainFrame::OnSocketClose(WPARAM wParam, LPARAM lParam)
{
	message_output("OnSocketClose!!!");
	theApp.pSocket->Close();
	theApp.m_bConnect = FALSE;
	theApp.m_bLogon = FALSE;
//	m_pTerminalPool->Clear();

	return 0;
}


LRESULT CMainFrame::OnSocketReceive(WPARAM wParam, LPARAM lParam)
{
	BYTE *rcvBuf;
	long rcvLen;

	rcvBuf = (BYTE*)wParam;
	rcvLen = (long)lParam;

	if(rcvLen < LEN_HEADER) return 0L;

	BYTE recvData[SOCKET_BUFFSIZE];
	int recvLen;

	recvLen = rcvLen;
	memcpy(recvData, (void*)rcvBuf, rcvLen);

	PACKET_HEADER ph;
	memcpy(&ph, (BYTE*)rcvBuf, LEN_HEADER);
	
	switch(ph.Command)
	{
	case CMD_BROADCAST_SYNCH_DATA:
		{
			switch(ph.Param1)
			{
			case JOB_CLASS_EMPLOYE:
				{
					CHANGED_USERDATA_PROPERTY_1 up1;
					memcpy(&up1, &ph.Param3[4], 1);
					long TargetID = 0;
					memcpy(&TargetID, (BYTE*)ph.Param3, sizeof(LONG));
					ChangeUserInfo(ph.Param2, TargetID, &up1, NULL);					
				}
				break;
// 			case JOB_CLASS_CONFIG:
// 				{
// 					DBGetServerConfig();
// 				}
// 				break;
			}
		}
		break;
	case CMD_TEST_COMMAND:		//Polling check
		{
			theApp.m_nPollingCount = 0;
		}
		break;
	case CMD_REQUEST_CLIENTLOGON:
		{
			if(ph.ErrorCode[0] == '0')	//No Error
			{
				message_output("Logon Succes!!!");
				theApp.m_bLogon = TRUE;

				theApp.m_cid = ph.ClientID;
			}
		}	
		break;
	case CMD_REQUEST_AUTH_FACE:
		{
			// 얼굴인증 시 라이센스 확인 예외처리 추가 191108 otk
			MATCH_INFO * mi;
			mi = (MATCH_INFO*)malloc(sizeof(MATCH_INFO));
			memset(mi, 0, sizeof(MATCH_INFO));
			memcpy(mi, &rcvBuf[LEN_HEADER], sizeof(MATCH_INFO));

			if (m_bLicense)
			{
				g_AuthList.AddTail(mi);
				SetEvent(m_hAuthEvent);
			}
			else // 라이센스 없을 경우 인증 실패 예외처리 추가 191108 otk
			{
				PACKET_HEADER ph;
				memset(&ph, 0x00, sizeof(PACKET_HEADER));

				mi->MatchedResult.UserID = -1;
				mi->MatchedResult.Result = RESULT_MATCHING_FAIL;

				ph.Start = START_MARK;
				ph.Command = CMD_REQUEST_AUTH_FACE;
				ph.Param1 = mi->MatchedResult.UserID;
				ph.ExtraDataLen = sizeof(MATCH_INFO);
				ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
				ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)mi, ph.ExtraDataLen);
				theApp.pSocket->SendPacket(ph, mi);
			}
			if (theApp.m_bDebugMessage) message_output("<--Receive request packet");

			// 원본소스
			//if (m_bLicense)
			//{
			//	MATCH_INFO * mi;
			//	mi = (MATCH_INFO*)malloc(sizeof(MATCH_INFO));
			//	memset(mi, 0, sizeof(MATCH_INFO));
			//	memcpy(mi, &rcvBuf[LEN_HEADER], sizeof(MATCH_INFO));

			//	g_AuthList.AddTail(mi);
			//	SetEvent(m_hAuthEvent);
			//}
			//if (theApp.m_bDebugMessage) message_output("<--Receive request packet");
			
		}
		break;
	case  CMD_REQUEST_DUPLICATE_FACE: // 중복된 얼굴 검사
		if (m_bLicense)
		{
			MATCH_INFO * mi;
			mi = (MATCH_INFO*)malloc(sizeof(MATCH_INFO));
			memset(mi, 0, sizeof(MATCH_INFO));
			memcpy(mi, &rcvBuf[LEN_HEADER], sizeof(MATCH_INFO));

			g_AuthList.AddTail(mi);
			SetEvent(m_hAuthEvent);
		}
				
		if(theApp.m_bDebugMessage) message_output("<--Receive request duplication packet");

		break;
	default:
		break;
	}

	return 0L;
}

BOOL CMainFrame::InitializeServer()
{
	if(m_fInitializeServer)	return TRUE;
	
	message_output("Start Initialize Server!!!");
	
// 	if(GetServerConfig() == FALSE)
// 	{
// 		message_output("Get SErver Config Failed!");
// 		return false;
// 	}

	// 	// 메모리 DB 구성
 	m_pUser = new CUser(*this);
	
	m_fInitializeServer = true;
	
	message_output("Finish Initialize Server.!!!");
	return true;	
}

BOOL CMainFrame::OnCopyData(CWnd* pWnd, COPYDATASTRUCT* pCopyDataStruct) 
{
	// TODO: Add your message handler code here and/or call default
	
	switch(pCopyDataStruct->dwData)
	{
	case WM_CLOSE:
		DestoryObjects();
		OnClose();
		break;
	}

	return CFrameWnd::OnCopyData(pWnd, pCopyDataStruct);
}

void CMainFrame::DestoryObjects()
{
	bStopProcess = true;
	
	message_output("Stop processing FaceServer !!!");
	
	WatchDog_Enable(false);
	
	//Timer 종료
	KillTimer(TIMER_ID_WATCH_DOG);
	
	// 실행 중인 쓰레드 종료
	if(g_pCheckThread)
	{
		g_pCheckThread->m_br = FALSE;
		SAFE_DELETE(g_pCheckThread);
	}

	SAFE_DELETE(m_pAuthThread);
	
	CloseHandle(m_hNTServiceEvent);
	CloseHandle(m_hAuthEvent);
	
	DeleteGCS(GCS_AUTH);
	DeleteGCS(GCS_LOGREQ);
	DeleteGCS(GCS_PICTURE);
	
	DeleteGCS(GCS_TCMDDOWN); // pack #1.
	
	SAFE_DELETE(m_pUser);
//	SAFE_DELETE(m_pTerminal);
//	SAFE_DELETE(m_pTerminalPool);
	
	
	//DB 연결 해지
	DBDisconnect_Main();
	
	
	g_pMsgOutThread->m_br = FALSE;
	g_pMsgOutThread->WaitForTermination(5000);
	
	while(g_lstMsgOut.GetCount())
	{
		free(g_lstMsgOut.GetTail());
		g_lstMsgOut.RemoveTail();
	}
	
	DeleteGCS(GCS_MSGOUT);
	SAFE_DELETE(g_pMsgOutThread);
	CloseHandle(g_hEventMsgOut);
}

DWORD CMainFrame::AllocUserData()
{
	NCoreOnStart();  //필요한지 확인
	ClearTemplate();
	m_pUser->Clear();
	
	message_output("AllocUserData - Begin");

	long d_id;					long l_id;
	long d_1toN;				long l_1toN;
	BYTE d_face[SIZE_FACE];		long l_face;

	CString strQ;
	strQ.Format("where a.L_ID = b.L_UID");
	BYTE retVal = theApp.udbMain.dbFetchRead("tUser a, iUserFace b", 3, strQ,
		"a.L_ID", COL_LONG, &d_id, sizeof(d_id), &l_id,
		"a.L_FaceIdentify", COL_LONG, &d_1toN, sizeof(d_1toN), &l_1toN,
		"b.B_Face", COL_LVBINARY, d_face, sizeof(d_face), &l_face);

	while(retVal == RSP_OK)
	{
		memset(&d_face, 0x00, sizeof(d_face));

		retVal = theApp.udbMain.dbFetchGet();

		if(retVal == RSP_OK)
		{
// 			if(m_bTerminate)
// 			{
// 				//message_output("AllocUserData -  m_bTerminal is true");
// 				theApp.udbMain.dbFetchEnd();
// 				return RSP_ERROR;
// 			}
			
			FACE_DATA fd;	memset(&fd, 0x00, sizeof(fd));
			memcpy(&fd, d_face, sizeof(fd));
			if(fd.FaceNumber > 0)
			{
				USER_TEMPLATE * UserTemplate = new USER_TEMPLATE;
				UserTemplate->uid = d_id;
				UserTemplate->faceCount = fd.FaceNumber;
				UserTemplate->OnetoN = d_1toN;
				UserTemplate->faceIdx = new FACE_TEMPLATE[fd.FaceNumber];

				int nLen = 0;
				int nTemplateHeaderSize = 4;
				long pos = sizeof(fd.Length) + sizeof(fd.FaceType) + sizeof(fd.FaceNumber);
				memcpy(&nLen, &d_face[pos + nLen], 4);

				NBiometricTask enrollTask = biometricClient.CreateTask(nboEnroll, NULL);		// Neurotechnology SDK 10

				for(int i = 0; i < fd.FaceNumber; i++)
				{
					//각 템플릿과 사이즈를 계산하여 얻어옴.					
					UserTemplate->faceIdx[i].faceLen = nLen - nTemplateHeaderSize; 
					UserTemplate->faceIdx[i].face = new BYTE[UserTemplate->faceIdx[i].faceLen];					
					memcpy(UserTemplate->faceIdx[i].face, &d_face[8 + pos + nTemplateHeaderSize], UserTemplate->faceIdx[i].faceLen);

					pos += 8 + nLen;
					memcpy(&nLen, &d_face[pos], 4);

					// Neurotechnology SDK 10
					NBuffer *nbuffer = new NBuffer(UserTemplate->faceIdx[i].face, UserTemplate->faceIdx[i].faceLen);
					NSubject nsubject;
					nsubject.SetTemplateBuffer(*nbuffer);

					CString strid;
					strid.Format("%d", (d_id * 10) + i);
					NStringWrapper strwrapper(strid);
					nsubject.SetId(strwrapper);

					enrollTask.GetSubjects().Add(nsubject);
				}
				m_pUser->Add(d_id, UserTemplate);
				biometricClient.PerformTask(enrollTask);
			}
		}
	}
	theApp.udbMain.dbFetchEnd();

	if(retVal != RSP_ERROR)
	{
		message_output("AllocUserData - End");
	}

	theApp.m_bUserLoad = TRUE;
	return 0;
}

void CMainFrame::OnClose() 
{
	// TODO: Add your message handler code here and/or call default
	
	message_write("CMainFrame::OnClose()");

	CFrameWnd::OnClose();
}

MATCH_INFO * CMainFrame::GetNextVerifyObject()
{
	MATCH_INFO *	pMatchInfo = NULL;
	POSITION	pos1 = NULL, pos2 = NULL; 
	
	EnterGCS(GCS_AUTH);
	
	for(pos1 = g_AuthList.GetHeadPosition(); pos1 != NULL && !g_AuthList.IsEmpty();)
	{
		pMatchInfo = (MATCH_INFO *)g_AuthList.GetAt(pos1);
		
		if(pMatchInfo)
		{
			switch(pMatchInfo->bProgress)
			{
			case PROCESS_WAIT:
				pMatchInfo->bProgress = PROCESS_READY; // 상태변경 : 처리준비
				LeaveGCS(GCS_AUTH);
				return pMatchInfo;
			case PROCESS_FINISHED:
			case PROCESS_CANCEL:
				pos2 = pos1;
				g_AuthList.GetNext(pos2);
				g_AuthList.RemoveAt(pos1);
				free(pMatchInfo);
				pMatchInfo = NULL;
				pos1 = pos2;
				continue;
			}
		}
		
		g_AuthList.GetNext(pos1);
	}
	
	LeaveGCS(GCS_AUTH);
	return NULL;
}

void CMainFrame::AllDeleteVerifyObject()
{
	EnterGCS(GCS_AUTH);
	
	for(POSITION pos = g_AuthList.GetHeadPosition(); pos != NULL && !g_AuthList.IsEmpty();)
	{
		MATCH_INFO * pMatchInfo = (MATCH_INFO*)g_AuthList.GetAt(pos);
		free(pMatchInfo);
		pMatchInfo = NULL;
		g_AuthList.GetNext(pos);
	}
	
	g_AuthList.RemoveAll();
	
	LeaveGCS(GCS_AUTH);
}

BOOL CMainFrame::ChangeUserInfo(DWORD dwJob, long UserID, CHANGED_USERDATA_PROPERTY_1 *up1, CHANGED_USERDATA_PROPERTY_2 *up2)
{
	BOOL bResult = TRUE;	
	CString strQ;

	long d_id;				long l_id;
	byte d_face[SIZE_FACE];	long l_face;
	long d_1toN;				long l_1toN;

	if(dwJob == JOB_PROC_INSERT || dwJob == JOB_PROC_MODIFY)
	{
		strQ.Format("where a.L_ID = b.L_UID and a.L_ID = %d", UserID);
		byte retVal = theApp.udbMain.dbRecordRead("tUser a, iUserFace b", 3, strQ,
				"L_UID", COL_LONG, &d_id, sizeof(d_id), &l_id,
				"a.L_FaceIdentify", COL_LONG, &d_1toN, sizeof(d_1toN), &l_1toN,
				"B_Face", COL_LVBINARY, d_face, sizeof(d_face), &l_face);
		if(retVal == RSP_OK)
		{
			FACE_DATA fd;	memset(&fd, 0x00, sizeof(fd));
			memcpy(&fd, d_face, sizeof(fd));
			if(fd.FaceNumber > 0)
			{
				USER_TEMPLATE * UserTemplate = new USER_TEMPLATE;
				UserTemplate->uid = d_id;
				UserTemplate->faceCount = fd.FaceNumber;
				UserTemplate->OnetoN = d_1toN;
				UserTemplate->faceIdx = new FACE_TEMPLATE[fd.FaceNumber];
				
				int nLen = 0;
				int nTemplateHeaderSize = 4;	//템플릿에서 앞에 헤더4 바이트를 제외하고 처리함.
				long pos = sizeof(fd.Length) + sizeof(fd.FaceType) + sizeof(fd.FaceNumber);
				memcpy(&nLen, &d_face[pos + nLen], 4);

				DeleteTemplate(UserID);	// Neurotechnology SDK 10
				NBiometricTask enrollTask = biometricClient.CreateTask(nboEnroll, NULL);		
				
				for(int i = 0; i < fd.FaceNumber; i++)
				{
					//각 템플릿과 사이즈를 계산하여 얻어옴.					
					UserTemplate->faceIdx[i].faceLen = nLen - nTemplateHeaderSize; 
					UserTemplate->faceIdx[i].face = new BYTE[UserTemplate->faceIdx[i].faceLen];					
					memcpy(UserTemplate->faceIdx[i].face, &d_face[8 + pos + nTemplateHeaderSize], UserTemplate->faceIdx[i].faceLen);
					
					pos += 8 + nLen;
					memcpy(&nLen, &d_face[pos], 4);

					// Neurotechnology SDK 10
					NBuffer *nbuffer = new NBuffer(UserTemplate->faceIdx[i].face, UserTemplate->faceIdx[i].faceLen);
					NSubject nsubject;
					nsubject.SetTemplateBuffer(*nbuffer);

					CString strid;
					strid.Format("%d", (d_id * 10) + i);
					NStringWrapper strwrapper(strid);
					nsubject.SetId(strwrapper);

					enrollTask.GetSubjects().Add(nsubject);
				}
				
				m_pUser->Delete(UserID);	//기존꺼를 지우고 추가여부 처리를 한다.
				m_pUser->Add(d_id, UserTemplate);
				biometricClient.PerformTask(enrollTask); // Neurotechnology SDK 10
			}
			else
			{
				m_pUser->Delete(UserID);
				DeleteTemplate(UserID);
			}
		}
		else if(retVal == RSP_NODATA)
		{
			m_pUser->Delete(UserID);
			DeleteTemplate(UserID);
		}
	}

	return bResult;
}

void CMainFrame::DeleteTemplate(long uid)
{
	NBiometricStatus status;

	for (int i = 0; i<10; i++) 
	{
		CString strid;
		strid.Format("%d", (uid * 10) + i);
		NStringWrapper strwrapper(strid);
		status = biometricClient.Delete(strwrapper);
	}
}

void CMainFrame::ClearTemplate()
{
	NBiometricStatus status;
	NBiometricTask enrollTask = biometricClient.CreateTask(nboClear, NULL);
	biometricClient.PerformTask(enrollTask); // Neurotechnology SDK 10
	
}

// 얼굴 중복 처리
void CMainFrame::SendProcDuplFaceResult(PACKET_HEADER ph, MATCH_INFO *pMatchInfo)
{
// 	if(pMatchInfo)
// 	{
// 		NResult result = N_OK;
// 		HNMatcher matcher = NULL;
// 		HNMatchingDetails hMatchingDetails = NULL;
// 		NInt score;					
// 
// 		const NChar * components = { N_T("Biometrics.FaceMatching") };
//  		NBool available = NFalse;
// 		result = NLicenseObtainComponents(N_T("/local"), N_T("5000"), components, &available);			
// 
// 		list<long> lstMatchedUser;
// 		list<long>::iterator lstIter;
// 
// 		pMatchInfo->bProgress = PROCESS_WORKING;
// 
// 		USER_DATA* pUserData = NULL;
// 
// 		long nUid = -1;
// 		long nBestUID = -1;
// 		long nBestScore = 0;
// 		pMatchInfo->MatchedResult.UserID = -1;
// 		pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
// 
// 
// 		CString strMsg;
// 		strMsg.Format("CAuthThread::Run  Face License available is:[%d]", available);
// 		if(theApp.m_bDebugMessage) message_output(strMsg);
// 		
// 			
// 		result = NMCreate(&matcher);
// 		if(result != N_OK)
// 		{
// 			message_output("NMCreate matcher failed!");
// 		}
// 		else
// 		{
// 			if(pMatchInfo->bMatchingType == MATCHING_TYPE_FACE_1_TO_N)
// 			{							
// 				result = NMIdentifyStartEx(matcher, &pMatchInfo->AuthData[0], pMatchInfo->AuthDataLength , &hMatchingDetails);
// 				if(NFailed(result))
// 				{			
// 					pMatchInfo->MatchedResult.Result = RESULT_NO_LICENSE;
// 					message_output("NMIdentifyStartEx failed!");
// 				}
// 				else
// 				{
// 					m_pUser->m_mapUserIter = m_pUser->m_mapUser.begin();
// 					for(; m_pUser->m_mapUserIter != m_pUser->m_mapUser.end(); )
// 					{
// 						nUid = m_pUser->m_mapUserIter->first;
// 						USER_TEMPLATE *pUserTemplate = m_pUser->m_mapUserIter->second;
// 						if(pUserTemplate != NULL && pUserTemplate->OnetoN)
// 						{
// 							for(int i = 0; i < pUserTemplate->faceCount; i++)
// 							{
// 								result = NMIdentifyNextEx(matcher, pUserTemplate->faceIdx[i].face, pUserTemplate->faceIdx[i].faceLen, hMatchingDetails, &score);
// 								if(NFailed(result))
// 								{
// 									if(theApp.m_bDebugMessage)	message_output("NMidentifyNextEx Failed!");
// 									//	break;
// 								}												
// 								
// 								if(score > 85)	//85점 이상의 것들을 따로 리스트에 추가함.
// 								{
// 									CString strMsg;
// 									strMsg.Format("UID:[%d] , Score:[%d] ", pUserTemplate->uid, score);
// 									if(theApp.m_bDebugMessage) message_output(strMsg);
// 
// 									lstMatchedUser.push_back(pUserTemplate->uid);
// 									
// 									if(score > nBestScore)
// 									{
// 										nBestScore = score;	//최고점을 저장
// 										nUid = nBestUID = pUserTemplate->uid;
// 									}
// 								}
// 							}
// 						}
// 						m_pUser->m_mapUserIter++;	
// 					}
// 					
// 					result = NMIdentifyEnd(matcher);
// 					if(NFailed(result))
// 					{
// 						message_output("NMIdentifyEnd Failed!");
// 					}								
// 					
// 					int nMatchedCount = 0;
// 										
// 					if(nBestScore < 120)	//최고점이 기준스코어보다 적다면 //112, 120, 132, 144
// 					{
// 						nUid = -1;	// 해당 유저 없음
// 					}
// 					else
// 					{
// 						for(lstIter = lstMatchedUser.begin(); lstIter != lstMatchedUser.end(); lstIter++)
// 						{
// 							long nID = *lstIter;
// 
// 
// 							CString strMsg;
// 							strMsg.Format("MatchingCount - UID:[%d]", nID);
// 							if(theApp.m_bDebugMessage) message_output(strMsg);
// 
// 							if(nID == nBestUID)
// 							{
// 								nMatchedCount++;
// 							}
// 						}
// 						
// 						if(nMatchedCount < 2)
// 						{
// 							pMatchInfo->MatchedResult.UserID = -1;										
// 							pMatchInfo->MatchedResult.Result = RESULT_MATCHING_FAIL;
// 						}
// 						else
// 						{
// 							pMatchInfo->MatchedResult.UserID = nBestUID;
// 							pMatchInfo->MatchedResult.Result = RESULT_AUTHORIZED;
// 						}
// 					}					
// 		
// 				}
// 
// 			}
// 		}
// 	}

	ph.Param1 = 1;
	ph.Param2 = pMatchInfo->MatchedResult.UserID;
	ph.ExtraDataLen = sizeof(MATCH_INFO);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)pMatchInfo, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, pMatchInfo);
}


LRESULT CMainFrame::OnThreadMessage(WPARAM wParam, LPARAM lParam)
{
	switch(lParam)
	{
	case TM_TERMINATE_PROCESS:
		DestoryObjects();	//NT Service 종료
		break;
	default:
		break;
	}
	
	return 0;
}

void CMainFrame::OnTimer(UINT nIDEvent) 
{
	// TODO: Add your message handler code here and/or call default
	
	if(nIDEvent == TIMER_ID_WATCH_DOG)
	{
		KillTimer(nIDEvent);
		if(bCheckThread)
		{
			WatchDog_Check();
			bCheckThread = false;
		}
	
		SetTimer(TIMER_ID_WATCH_DOG, TIME_WATCH_DOG_SEC*1000, NULL);
	}

	CFrameWnd::OnTimer(nIDEvent);
}

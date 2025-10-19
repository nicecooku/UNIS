// AceAccess.cpp : Defines the class behaviors for the application.
//
// 03/28 : 사용자, 방문자 정보변경시 지문 삭제 기능추가


#include "stdafx.h"
#include APP_HEADER_FILE
#include "AppVersion.h"
#include "../Common/UCSocketClient/UCSocketClient.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "MainFrm.h"
#include "AceAccessDoc.h"
#include "AceAccessView.h"
#include "AboutDlg.h"
#include "SetLocalDlg.h"
#include "SetAlarmDlg.h"
#include "SetServerdlg.h"
#include "SetElseConfigDlg.h"
#include "SetPasswordDlg.h"
#include "ConnectServerDlg.h"
#include "LogonDlg.h"
#include "ConnectDatabaseDlg.h"
#include "SetNecessityFieldDlg.h"
#include "OutLookView.h"
#include "SetDatabaseConfigDlg.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

///////////////////// 메가락 함수 선언부 시작



// Global Values
HENV	hEnv;
HDBC	g_hdbc;

// Config Values
System_Config	sc;
stPasswordConfig pc;
UCBioAPI_INIT_INFO_0	g_InitInfo0;
static HINSTANCE		g_hResInst = NULL;
CString 				g_strOut;	// message_output bugger
/////////////////////////////////////////////////////////////////////////////
// CAceAccessApp

BEGIN_MESSAGE_MAP(CAceAccessApp, CWinApp)
	//{{AFX_MSG_MAP(CAceAccessApp)
	ON_COMMAND(IDM_ABOUT, OnAbout)
	//}}AFX_MSG_MAP
	// Standard file based document commands
	// Standard print setup command
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CAceAccessApp construction

CAceAccessApp::CAceAccessApp()
{
	sc.cid = 0;
	sc.idxProcess = 1; // index 초기화
	sc.logon.masterType = 0; // 마스타는 모두 일반 마스타

	for(int i = 0; i < VIEW_COUNT; i++) pChildView[i] = NULL;
	sc.initFastSearch = false;

	BYTE pbUserKey[32] ={0xcc, 0x16, 0x9a, 0x29, 0xc0, 0x5f, 0xb8, 0xd4, 0x93, 0x19, 0x9c, 0x47, 0xfe, 0xbf, 0x9e, 0x84,
						 0xee, 0x12, 0xbe, 0x91, 0xc4, 0xea, 0xFD, 0x8A, 0x07, 0xA9, 0xB1, 0x1C, 0xaf, 0x1f, 0x8B, 0x59};
	SeedRoundKey(pdwRoundKey, pbUserKey);

	m_pIntroDlg = NULL;

}

/////////////////////////////////////////////////////////////////////////////
// The one and only CAceAccessApp object

CAceAccessApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CAceAccessApp initialization
BOOL CAceAccessApp::InitInstance()
{
	//AfxSetAllocStop(2817);
	// Program Version Setting
	strncpy(m_szAppVersion, DEF_APP_VERSION, SIZE_APP_VERSION);
#ifdef _CRYPTO
	strcat(m_szAppVersion, "(Crypto)");
#endif
	AfxEnableControlContainer();

	if(!AfxOleInit())  // Your addition starts here
	{
	    AfxMessageBox("Could not initialize COM dll");
	    return FALSE;
	}   

	// IPV6 사용을 위해 winsock library 2.x를 로드한다. winsock 2.x를 사용하기 위해서는 ws2_32.lib 를 로드해야한다.
	WSADATA          wsd;
	if (WSAStartup(MAKEWORD(2,2), &wsd) != 0)
	{
		AfxMessageBox("Could not initialize Socket");
		return FALSE;
	}

	dlgBkBrush = CreateSolidBrush(BACKCOLOR);

#ifdef _AFXDLL
	Enable3dControls();			// Call this when using MFC in a shared DLL
#else
	Enable3dControlsStatic();	// Call this when linking to MFC statically
#endif

	// Change the registry key under which our settings are stored.
	// TODO: You should modify this string to be something appropriate
	// such as the name of your company or organization.
	SetRegistryKey(_T("UnionCommunity"));

	LoadStdProfileSettings();  // Load standard INI file options (including MRU)

	// Register the application's document templates.  Document templates
	//  serve as the connection between documents, frame windows and views.
	if(GetProgramDirectory(m_szProgramDir) == FALSE)
		sprintf(m_szProgramDir, ".\\");

	// 기본적으로는 락없이 사용불가함.
	sc.bUnisWork = false;
	sc.bUnisMeal = false;
//	sc.bUnisNvr = false;

	//DVR : 기본적으로 DVR 1대는 무료 사용이 가능함.
	sc.nUnisMaxDVR = 1;
	//~DVR


	// 근태 / 식수 락 체크함
	/*
	if(!sc.bUnisWork) sc.bUnisWork = GetUSBLockOption("u_w");
	if(!sc.bUnisMeal) sc.bUnisMeal = GetUSBLockOption("u_m");
	if(!sc.bUnisNvr) sc.bUnisNvr = GetUSBLockOption("u_n");
	*/
	CString strLock;
	if(GetUSBLockString(strLock))
	{
		if(!sc.bUnisWork) sc.bUnisWork = CompareUSBLockKey(strLock, "u_w");
		if(!sc.bUnisMeal) sc.bUnisMeal = CompareUSBLockKey(strLock, "u_m");

		//DVR(20150522) 
		//ex) d005 인경우 DVR ID를  1 ~ 5까지 사용이 가능함.
		int nIdx = CompareUSBLockKey2(strLock, "d");
		if(nIdx >= 0)
		{
			sc.nUnisMaxDVR = atol(strLock.Mid(nIdx + 1, 3));
		}
		//~DVR
		if(!sc.NvrLicense.LicenseFlag.UsbLock) sc.NvrLicense.LicenseFlag.UsbLock = CompareUSBLockKey(strLock, "u_n");
	}

//	sc.bUnisNvr = TRUE;
//#ifdef _DEBUG
//		sc.bUnisNvr = TRUE;
//#endif


	// INI 경로 설정
	sprintf(m_szINIPath, "%sUNIS.INI", m_szProgramDir);
	CString strLogPath;
	strLogPath.Format("%sLog", m_szProgramDir);
	CreateDirectory(strLogPath, NULL);
	
	// OS 언어별 리소를 사용한다.
	SetResourceOfLangID();

	multiLang = new CUCMultiLang();
	customLang = new CUCMultiLang();

	char szPath[MAX_PATH+1]={0,};


#ifdef _DEBUG
	sprintf(szPath, "..\\Common\\MultiLanguage\\language.xls");  
	//sprintf(szPath, "%sLanguage.xls", m_szProgramDir);
	sprintf(m_szMapFold, "%s\\MapImage", m_szProgramDir);
#else	
	sprintf(szPath, "%sLanguage.xls", m_szProgramDir);
	sprintf(m_szMapFold, "%s\\MapImage", m_szProgramDir);
#endif
//	sprintf(szPath, "%sLanguage.xls", m_szProgramDir);
//	sprintf(m_szMapFold, "%s\\MapImage", m_szProgramDir);
	FILE   * pf = fopen (szPath, "rb");
	if(pf == NULL)
	{
		AfxMessageBox("Failed to initialize the language file");
		return FALSE;
	}
	else fclose(pf);

	int nLanguage = GetPrivateProfileInt("Client Config", "Language", 0, theApp.m_szINIPath);

	multiLang->Load(szPath, nLanguage);

	// 커스트마이징 랭귀지 종류는 ini에서 지정함(Section="Customize Config", Key="Custom_Language")
	char szCustomLangIndex[MAX_PATH+1]={0,};
	nLanguage = GetPrivateProfileInt("Customize Config", "Custom_Language", 0, m_szINIPath);

	sprintf(szPath, "%sCustomLang.xls", m_szProgramDir);
	pf = fopen(szPath, "rb");
	if(pf)
	{
		customLang->Load(szPath, nLanguage);
		fclose(pf);
	}
	// Get Client Config : From AceAccess.INI file
	GetClientConfig(); // Local 환경 설정

	GetDatabaseInfo();

	// 기본 Database 연결
	if(theApp.udb.svrConnect(sc.udbServerIP, sc.udbServerPort, theApp.m_szUDBVersion) != RSP_OK)
	{
		theApp.udb.ErrorMessage("[C:UDB] Fail to connect UDB_Server");

		CConnectDatabaseDlg dlg;

		if(dlg.DoModal() == IDOK)
		{
			AfxMessageBox(theApp.multiLang->GetTextItem(TDS_MSG_RESTART));
		}

		return FALSE;
	}

	if(theApp.udb.dbGetSource(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		theApp.udb.ErrorMessage("[C:UDB] Fail to get UNIS_Database Source.");
		theApp.udb.svrDisconnect();
		return FALSE;
	}


	if(theApp.udb.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) != RSP_OK)
	{
		theApp.udb.ErrorMessage("[C:UDB] Fail to connect UNIS_Database");
		theApp.udb.svrDisconnect();
		return FALSE;
	}

	if(!DBChangeDatabaseLayout())
	{
		AfxMessageBox("Fail to Function DBChangeDatabaseLayout().!!!");
		return FALSE;
	}

	if(!DBCheckConnectServer())
	{
//		return FALSE;
//	서버 옵션에서 제거 가능하게 변경함(by kks)
	}

	GetAlarmConfig();  // Alarm 옵션 설정
	
	if(!DBGetServerConfig()) // From Database
	{
		AfxMessageBox("Get Server Config Fail !!!");
		return FALSE;
	}

	if(!DBGetPasswordConfig()) // From Database
	{
		AfxMessageBox("Get Password Config Fail !!!");
		return FALSE;
	}

	if(sc.bUnisWork)
	{
		if(!DBGetWorkConfig()) // From Database
		{
			AfxMessageBox("Get Work Config Fail !!!");
			return FALSE;
		}
	}


	DBGetNecessityField();  // 필수 입력 항목 읽기

	// 인증 서버 접속
	SvrConnect();

	//DVR
	GetDVRInfo();
	//~DVR


	CSingleDocTemplate* pDocTemplate;
	pDocTemplate = new CSingleDocTemplate(
		IDR_MAINFRAME,
		RUNTIME_CLASS(CAceAccessDoc),
		RUNTIME_CLASS(CMainFrame),       // main SDI frame window
		RUNTIME_CLASS(CAceAccessView));
	AddDocTemplate(pDocTemplate);

	// Parse command line for standard shell commands, DDE, file open
	CCommandLineInfo cmdInfo;
	ParseCommandLine(cmdInfo);

#ifdef _DEBUG // programming by jwlee. 2013.1.24
//	m_pIntroDlg = new CPopupIntroDlg(this);
//	m_pIntroDlg->Create(CPopupIntroDlg::IDD, GetDesktopWindow());
//	m_pIntroDlg->DoModal();
#endif

	// 로그온 거침
	sc.logon.uid = -1; // 신규 로그온
	if(!((CMainFrame*)m_pMainWnd)->ExcuteLogonProcess()) return FALSE;


	// Dispatch commands specified on the command line
	if (!ProcessShellCommand(cmdInfo)) return FALSE;

	// The one and only window has been initialized, so show and update it.
	m_pMainWnd->ShowWindow(m_nCmdShow);
	m_pMainWnd->UpdateWindow();

	// 필요한 정보 미리 생성(순서에 민감함으로 수정시 주의 바람)
	// Code Name List 생성 ==> 차후 모든 코드/이름에 사용
	if(!CreateAllCodeNameList()) return FALSE;

	// Load UCBioSDK Library.
	sc.hUCBioAPI = UCBioAPI_INVALID_HANDLE;
	UCBioAPI_RETURN err = UCBioAPI_Init(&sc.hUCBioAPI);
	if (err != UCBioAPIERROR_NONE) 
	{
		BSPErrorMsg(_T("Failed to initialize UCBioBSP!"), err);
		return FALSE;
	} 
	else 
	{
		memset(&sc.verSDK, 0, sizeof(UCBioAPI_VERSION));
		UCBioAPI_GetVersion(sc.hUCBioAPI, &sc.verSDK);
		SetBioBSPInfo();
		CString strSkinPath;
		//strSkinPath.Format("%sUCBioBSPEngNo_HQ.dll", m_szProgramDir);
		strSkinPath.Format("%sUCBioBSPSkin.dll", m_szProgramDir);
		UCBioAPI_SetSkinResource(strSkinPath);
		UCBioAPI_SetTemplateFormat(sc.hUCBioAPI, sc.TemplateFormat);
		
		UCBioAPI_SetCaptureQuality(sc.hUCBioAPI, 0, sc.CaptureQulity, 0, 0);
	}
	sc.nDeviceID = UCBioAPI_DEVICE_ID_NONE;

	InitializeFastSearchEngine();

	// 지문 정보 UserInfo 등록 ==> 유사지문 체크 -> 쓰레드로 변경 by cider 2012.05.16
	AfxBeginThread((AFX_THREADPROC)CreateFingerDataList, this, THREAD_PRIORITY_BELOW_NORMAL);
	//if(!CreateFingerDataList()) return FALSE;

	// 뷰 생성하기(생성시 UserInfo 생성)
	((CMainFrame*)m_pMainWnd)->CreateChildView();
	((CMainFrame*)m_pMainWnd)->ShowInitView(VIEW_INITMENU);

	// 클라이언트 로그온
	PACKET_HEADER	ph;
	memset(&ph, 0x00, sizeof PACKET_HEADER);
	char name[MAX_COMPUTERNAME_LENGTH+1];
	gethostname(name, sizeof name);

	hostent *hent = gethostbyname(name);

	ph.Start = START_MARK;
	ph.Command = CMD_REQUEST_CLIENTLOGON;
	ph.Param1 = sc.logon.uid;
	ph.Param3[2] = MAJOR_PROTOCOL_VER;
	ph.Param3[3] = MINOR_PROTOCOL_VER;
	memcpy(&ph.Param2, *hent->h_addr_list, 4);
	ph.ExtraDataLen = strlen(theApp.m_szAppVersion);
	ph.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&ph);
	ph.ExtraCheckSum = GetExtraCheckSum((BYTE*)theApp.m_szAppVersion, ph.ExtraDataLen);
	theApp.pSocket->SendPacket(ph, theApp.m_szAppVersion);
	

	return TRUE;
}

int CAceAccessApp::ExitInstance() 
{
	RemoveFingerDataList();
	RemoveAllCodeNameList();

	// Terminate FastSearch Engine
	if(sc.initFastSearch)
	{
		UCBioAPI_TerminateFastSearchEngine(sc.hUCBioAPI);
		sc.initFastSearch = false;
	}
	
	// Free UCBioBSP Lib
	if (sc.nDeviceID != UCBioAPI_DEVICE_ID_NONE) UCBioAPI_CloseDevice(sc.hUCBioAPI, sc.nDeviceID);
	UCBioAPI_Terminate(sc.hUCBioAPI);

	theApp.udb.dbDisconnect();
	theApp.udb.svrDisconnect();

	SAFE_DELETE(multiLang);
	SAFE_DELETE(customLang);
	SAFE_DELETE(m_pIntroDlg);
	
	//DVR
	FreeDVRInfo();
	//~DVR

	WSACleanup();

	if(dlgBkBrush) DeleteObject(dlgBkBrush);

	if(g_hResInst) ::FreeLibrary(g_hResInst);

	return CWinApp::ExitInstance();
}

bool CAceAccessApp::InitializeFastSearchEngine()
{
	// 지문 체크 레벨 지정
	sc.levelSameFp = 5;

	// 유사지문 등록여부
	if(sc.regSameFp == false || sc.blacklist) // 허용안함 ==> Fast Search 사용 ==> 없으면 생성, 블랙리스트 사용시 동일지문 체크위해 사용함.
	{
		if(sc.initFastSearch == false)
		{
			UCBioAPI_RETURN err = UCBioAPI_InitFastSearchEngine(sc.hUCBioAPI);
			if (err == UCBioAPIERROR_NONE) 
			{
				sc.initFastSearch = true;
			}
			else
			{
				BSPErrorMsg(_T("Failed to initialize FastSearch Engine!"), err);
				sc.initFastSearch = false;
			}
		}
	}
	else // 유사지문 허용 ==> Fast Search 필요없음 ==> 있으면 해지
	{
		if(sc.initFastSearch == true)
		{
			UCBioAPI_TerminateFastSearchEngine(sc.hUCBioAPI);
			sc.initFastSearch = false;
		}
	}
	return true;
}

bool CAceAccessApp::GetUSBLockOption(LPCSTR strKey)
{
	unsigned int prtPort;
	prtPort=::lock_init_ex(0x3ff);// 예전버전에서 사용	// 초기화 및 USB 포트에서만 메가락 찾기,  USB용에서는 0x3ff로 초기화
	//prtPort=::lock_init_usb(0x3ff);	// 초기화 및 USB 포트에서만 메가락 찾기,  USB용에서는 0x3ff로 초기화
	if(!prtPort) return false; // 미장착
	if(::lock_auto(0) != 0) return false; // 다른장치
	// Key Read
	char	usbKey[17] = {0,};

	for(int i = 0; i < 16; i++) 
	{
        usbKey[i] = ::lock_read(i, 0xff);
	}

	// Key Check
	CString str;
	str = usbKey;
	str.MakeLower();
	// 근태 체크
	if(str.Find(strKey) < 0) return false;
	else return true;
}

bool CAceAccessApp::CheckUSBLock()
{
	if(::lock_auto(0) != 0) return FALSE; // 다른장치

	return TRUE;
}

bool CAceAccessApp::CompareUSBLockKey(CString strLock, CString strKey)
{
	strLock.MakeLower();
	// 근태 체크
	if(strLock.Find(strKey) < 0) return false;
	else return true;
}

int CAceAccessApp::CompareUSBLockKey2(CString strLock, CString strKey)
{
	strLock.MakeLower();
	// 근태 체크
	return strLock.Find(strKey);
}

bool CAceAccessApp::GetUSBLockString(CString& strLock)
{
	unsigned int prtPort;
	//prtPort=::lock_init_ex(0x3ff);	// 초기화 및 USB 포트에서만 메가락 찾기,  USB용에서는 0x3ff로 초기화
	prtPort=::lock_init_usb(8);	// 초기화 및 USB 포트에서만 메가락 찾기,  USB용에서는 8로 초기화
	if(!prtPort) 
	{
		return false; // 미장착
	}
	if(::lock_auto(0) != 0) 
	{
		return false; // 다른장치
	}

	// Key Read
	char	usbKey[17] = {0,};

	for(int i = 0; i < 16; i++) 
	{
        usbKey[i] = ::lock_read(i, 0xff);
	}

	strLock = usbKey;
	return true;
}
/////////////////////////////////////////////////////////////////////////////
// CAceAccessApp message handlers
void CAceAccessApp::OnAbout() 
{
	CAboutDlg aboutDlg;
	aboutDlg.DoModal();
}


void CAceAccessApp::SvrConnect()
{
	if(sc.cid != 0)
	{
		return;
	}

	if(theApp.pSocket == NULL)
	{
		theApp.pSocket = new CUCSocketClient();
	}

	//theApp.m_pServer->Create();
/*
	
	char name[MAX_COMPUTERNAME_LENGTH+1];
	sprintf(name, "jwlee.goanygate.com");
	hostent *hent = gethostbyname(name);
	BYTE ip[4]; memcpy(ip, *hent->h_addr_list, 4);
	sprintf(sc.unisServerIP, "%d.%d.%d.%d", ip[0],ip[1],ip[2],ip[3]);
	
*/
	if(!theApp.pSocket->ConnectServer(sc.unisServerIP, sc.unisServerPort))
	{
		CConnectServerDlg dlg;
		dlg.m_ipStr = sc.unisServerIP;
		if(dlg.DoModal() == IDCANCEL)
		{
			theApp.pSocket->Close();
			return;
		}
	}
	return;
}


void CAceAccessApp::SetResourceOfLangID(void)
{
	// 인도 : LANG_BENGALI			뱅골어 (8% 사용)
	// 인도 : LANG_HINDI			힌디어 (80.5% 사용)
	// 브라질 : LANG_PORTUGUESE	
	
	LANGID LangID = GetSystemDefaultLangID(); // 언어 ID는 WinNT.h 참조(LANG_JAPANESE)
	sc.LangID = LangID;
	CString strLangID;
	strLangID.Format("%d", LangID);
	WritePrivateProfileString("System Info", "LangID", strLangID, m_szINIPath);
	g_strOut.Format("LangID=%04x, %d", LangID, LangID); message_output(g_strOut);

	char szResPath[MAX_PATH+1];
	long nCount = GetPrivateProfileInt("Resource Info", "Count", 0, m_szINIPath);
	
	for(int i = 0; i < nCount; i ++)
	{
		char szResName[MAX_PATH+1]={0,};
		CString strAppName;
		strAppName.Format("Resource %d", i+1);
		LANGID ResourceID = (LANGID)GetPrivateProfileInt(strAppName, "ResourceID", 0, m_szINIPath);
		GetPrivateProfileString(strAppName, "ResourceName", "", szResName, sizeof(szResName), m_szINIPath);
		
		if(PRIMARYLANGID(LangID) == PRIMARYLANGID(ResourceID))
		{
			// 해당 언어 리소스를 로드한다.
			sprintf(szResPath, "%s%s", m_szProgramDir, szResName);
			g_hResInst = LoadLibrary(szResPath);

			/* For Example
			switch(LangID)
			{
				case 0x0429: // 1065 : 이란 - 페르시아어 (Farsi)
					break;
			}
			*/
		}

		if(g_hResInst)
		{
			g_strOut.Format("%s loaded", szResPath); message_output(g_strOut);
			AfxSetResourceHandle(g_hResInst);
		}
		else 
			AfxSetResourceHandle(AfxGetInstanceHandle());

	}
}

//DVR
void CAceAccessApp::FreeDVRInfo()
{
	//DVRInfo
	theApp.m_DVRInfoIter = m_mapDVRInfo.begin();
	for( ; theApp.m_DVRInfoIter != m_mapDVRInfo.end(); )
	{
		DVRINFO *pDVRInfo = theApp.m_DVRInfoIter->second;
		if(pDVRInfo)
		{
			delete pDVRInfo;
		}
		theApp.m_mapDVRInfo.erase(theApp.m_DVRInfoIter++);
	}

	//TerminalDVRInfo
	theApp.m_TerminalDVRIter = m_mapTerminalDVRInfo.begin();
	for( ; theApp.m_TerminalDVRIter != m_mapTerminalDVRInfo.end(); )
	{
		TERMINAL_DVR_INFO *pTerminalDVRInfo = theApp.m_TerminalDVRIter->second;
		if(pTerminalDVRInfo)
		{
			delete pTerminalDVRInfo;
		}
		theApp.m_mapTerminalDVRInfo.erase(theApp.m_TerminalDVRIter++);
	}
}

void CAceAccessApp::GetDVRInfo()
{
	long d_dvrID;					long l_dvrID;
	char d_dvrIP[100 + 1];			long l_dvrIP;
	long d_dvrPort;					long l_dvrPort;
	char d_dvrLoginID[100 + 1];		long l_dvrLoginID;
	char d_dvrLoginPW[100 + 1];		long l_dvrLoginPW;
	long d_prevTime;				long l_prevTime;

	BYTE retVal = theApp.udb.dbFetchRead("iDVRInfo", 6, "",
		"L_DVRID", COL_LONG, &d_dvrID, sizeof(d_dvrID), &l_dvrID,
		"C_DVRIP", COL_VCHAR, d_dvrIP, sizeof(d_dvrIP), &l_dvrIP,
		"L_DVRPort", COL_LONG, &d_dvrPort, sizeof(d_dvrPort), &l_dvrPort,
		"C_DVRLoginID", COL_VCHAR, d_dvrLoginID, sizeof(d_dvrLoginID), &l_dvrLoginID,
		"C_DVRLoginPW", COL_VCHAR, d_dvrLoginPW, sizeof(d_dvrLoginPW), &l_dvrLoginPW,
		"L_PrevTime", COL_LONG, &d_prevTime, sizeof(d_prevTime), &l_prevTime);

	while(retVal == RSP_OK)
	{
		memset(&d_dvrIP, 0x00, sizeof(d_dvrIP));
		memset(&d_dvrLoginID, 0x00, sizeof(d_dvrLoginID));
		memset(&d_dvrLoginPW, 0x00, sizeof(d_dvrLoginPW));

		retVal = theApp.udb.dbFetchGet();
		if(retVal == RSP_OK)
		{
			DVRINFO *pInfo = new DVRINFO;
			pInfo->dvrID = d_dvrID;
			strcpy(pInfo->dvrIP, d_dvrIP);
			pInfo->dvrPort = d_dvrPort;
			strcpy(pInfo->dvrLoginID, d_dvrLoginID);
			strcpy(pInfo->dvrLoginPW, d_dvrLoginPW);			
			pInfo->prevTime = d_prevTime;
			m_mapDVRInfo[d_dvrID] = pInfo;
		}
	}
	theApp.udb.dbFetchEnd();
}
//~DVR
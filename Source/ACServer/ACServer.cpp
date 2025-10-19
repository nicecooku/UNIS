// ACServer.cpp : Defines the class behaviors for the application.
// Copyright 2002. 08. 10


#include "stdafx.h"
#include "ACServer.h"
#include "AppVersion.h"
#include "PreDefine.h"
#include "MainFrame.h"
#include "../Common/UCMultiLang/UCMultiLang.h"
#include "../Common/UCMultiLang/UCMultiLangDef.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CACServerApp
extern void	display_status( char *str, int len );

/*
#ifdef __cplusplus						
	extern "C" {
#endif	
	unsigned int  lock_init_ex(unsigned int op1);
    unsigned char lock_auto(unsigned char op1);    
    unsigned char lock_read(unsigned char op1, unsigned char op2); 
#ifdef __cplusplus
	}
#endif
*/

BEGIN_MESSAGE_MAP(CACServerApp, CWinApp)
	//{{AFX_MSG_MAP(CACServerApp)
	//}}AFX_MSG
	ON_COMMAND(ID_HELP, CWinApp::OnHelp)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CACServerApp construction

CACServerApp::CACServerApp()
{
	idxProc = 1;
	m_nNvrCheck = 0;
	//memset(&m_ExportDbInfo, 0, sizeof(EXPORT_DATABASE_INFO));
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CACServerApp object

CACServerApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CACServerApp initialization
#include "util.h"

BOOL CACServerApp::InitInstance()
{
	AfxEnableControlContainer();

	BOOL bFound = FALSE;
    HANDLE hMutexOneInstance = CreateMutex(NULL,TRUE,_T("UNIS_ServerMutex"));
    if(GetLastError() == ERROR_ALREADY_EXISTS)
        bFound = TRUE;
    if(hMutexOneInstance) 
        ReleaseMutex(hMutexOneInstance);
    if(bFound == TRUE) 
	{
		return FALSE;
	}

	BYTE pbUserKey[32] ={0xcc, 0x16, 0x9a, 0x29, 0xc0, 0x5f, 0xb8, 0xd4, 0x93, 0x19, 0x9c, 0x47, 0xfe, 0xbf, 0x9e, 0x84,
						 0xee, 0x12, 0xbe, 0x91, 0xc4, 0xea, 0xFD, 0x8A, 0x07, 0xA9, 0xB1, 0x1C, 0xaf, 0x1f, 0x8B, 0x59};
	SeedRoundKey(pdwRoundKey, pbUserKey);

	// Database 선점용 Critical Section 지정
	InitializeCriticalSection(&cs_db);

	memset(m_szAppVersion, 0x00, sizeof(m_szAppVersion));
	strncpy(m_szAppVersion, DEF_APP_VERSION, SIZE_APP_VERSION);
#ifdef _CRYPTO
	strcat(m_szAppVersion, "(Crypto)");
#endif

	SetRegistryKey(_T("UnionCommunity"));
	LoadStdProfileSettings();  // Load standard INI file options (including MRU)

	// Standard initialization
	

	// IPV6 사용을 위해 winsock library 2.x를 로드한다. winsock 2.x를 사용하기 위해서는 ws2_32.lib 를 로드해야한다.
	WSADATA          wsd;
	if (WSAStartup(MAKEWORD(2,2), &wsd) != 0)
	{
		message_write("Fail to WSAStartup.!!!");
		return FALSE;
	}

	// 기본 폴더 얻기
	GetProgramDirectory(m_szInstallDir);

	sprintf(m_szINIPath, "%sUNIS.INI", m_szInstallDir);

	CString strPath;
	strPath.Format("%sLog", m_szInstallDir);
	CreateDirectory(strPath, NULL);

	// 시스템 정보 얻기
	gethostname(systemName, sizeof systemName);
	hostent *hent = gethostbyname(systemName);
	if(hent != NULL)
	{
		BYTE ipaddr[4];
		memcpy(ipaddr, *hent->h_addr_list, 4);
		sprintf(systemAddr, "%d.%d.%d.%d", ipaddr[0], ipaddr[1], ipaddr[2], ipaddr[3]);
	}
	else
	{
		sprintf(systemAddr, "127.0.0.1");
	}

	// 맥주소 얻기
#ifdef _DDNS
	PIP_ADAPTER_INFO pAdapterInfo;
	PIP_ADAPTER_INFO pAdapter = NULL;

	ULONG ulOutBufLen = sizeof(IP_ADAPTER_INFO);
	DWORD	dwRetVal;
	pAdapterInfo = (PIP_ADAPTER_INFO)malloc(sizeof(IP_ADAPTER_INFO));
	if((dwRetVal=GetAdaptersInfo(pAdapterInfo, &ulOutBufLen)) == ERROR_BUFFER_OVERFLOW)
	{
		free(pAdapterInfo);
		pAdapterInfo = (IP_ADAPTER_INFO *) malloc (ulOutBufLen); 
	}

	if ((dwRetVal = GetAdaptersInfo( pAdapterInfo, &ulOutBufLen)) == NO_ERROR) 
	{
		pAdapter = pAdapterInfo;
		while (pAdapter) 
		{
			sprintf(systemMacStr, "%02x%02x%02x%02x%02x%02x", pAdapter->Address[0],pAdapter->Address[1],pAdapter->Address[2],pAdapter->Address[3],pAdapter->Address[4],pAdapter->Address[5]);
			memcpy(systemMac, pAdapter->Address, 6);
			pAdapter = pAdapter->Next;
		}
	}
	free(pAdapterInfo);
#endif
	


	// 필요 텍스트 읽기(메일 내용 생성위해 필요함 ==> 실패시 그냥 진행)
	m_pMultiLang = new CUCMultiLang();
#ifndef _UNIS4	//hwang: 20151022
	#ifdef _DEBUG
		strPath.Format("..\\Common\\MultiLanguage\\language.xls");
	#else
		strPath.Format("%sLanguage.xls", m_szInstallDir);
	#endif
#else
	strPath.Format("%sConfig\\Language.xls", m_szInstallDir);
#endif //_UNIS4

//	strPath.Format("%sLanguage.xls", m_szInstallDir);

	FILE *pf = fopen (strPath, "rb");
	if(pf == NULL)
	{
		message_write("Failed to initialize the language file");
	}
	else fclose(pf);
	int nLanguage = GetPrivateProfileInt("Client Config", "Language", 0, m_szINIPath);
	
	m_pMultiLang->Load(strPath, nLanguage); // Libxl Library

	GetString((void*)m_pMultiLang);
#ifndef _UNIS4	//hwang: 20151022
	SAFE_DELETE(m_pMultiLang);
#endif
	
	m_pMainWnd = (CMainFrame*) new CMainFrame();
	
	WNDCLASS wc;
	memset(&wc, 0, sizeof(wc));

	wc.style          = CS_HREDRAW | CS_VREDRAW;
	wc.lpfnWndProc    = (WNDPROC)DefWindowProc;
	wc.cbClsExtra     = 0;
	wc.cbWndExtra     = 0;
	wc.hInstance      = m_hInstance;
	wc.hIcon          = NULL;
	wc.hCursor        = NULL;
	wc.hbrBackground  = NULL;
	wc.lpszMenuName   = NULL;
	wc.lpszClassName  = "UNIS_ServerClass";

	if (!AfxRegisterClass(&wc))
		AfxThrowResourceException();

	if(!m_pMainWnd->CreateEx(0, 
						     _T("UNIS_ServerClass"),//AfxRegisterWndClass(0),
							 _T("UNIS_Server"),
							 WS_OVERLAPPED, 
							 0, 
							 0, 
							 0, 
							 0, 
							 NULL, 
							 NULL))
	{
		return FALSE;
	}


	return TRUE;
}

int CACServerApp::ExitInstance() 
{
	// TODO: Add your specialized code here and/or call the base class
	WSACleanup();
#ifdef _UNIS4
	SAFE_DELETE(m_pMultiLang);
#endif
	// Database 선정용 Critical Section 삭제
	DeleteCriticalSection(&cs_db);	

	return CWinApp::ExitInstance();
}

bool CACServerApp::GetString(void *pAddr)
{
	CUCMultiLang *pLang = (CUCMultiLang *)pAddr;
	
#ifdef _UNIS4
	strNoneDefined = pLang->GetTextItem("TDC_NONE_DEFINE");
	strTestSubject = pLang->GetTextItem("TDC_MAIL_TEST_SUBJECT");
	strTerminal = pLang->GetTextItem("TDS_TERMINAL");
	strUser = pLang->GetTextItem("TDS_USER");
	strOccurTime = pLang->GetTextItem("TDC_OCCUR_TIME");
	strTransTime = pLang->GetTextItem("TDC_TRANS_TIME");
	strMatchingFail = pLang->GetTextItem("TDC_MATCHING_FAIL");
	
	strDetail11 = pLang->GetTextItem("TDC_TLOG_DETAIL11");
	strDetail15 = pLang->GetTextItem("TDC_TLOG_DETAIL15");
	strDetail25 = pLang->GetTextItem("TDC_TLOG_DETAIL25");
	strDetail26 = pLang->GetTextItem("TDC_TLOG_DETAIL26");
	strDetail28 = pLang->GetTextItem("TDC_TLOG_DETAIL28");
	strDetail39 = pLang->GetTextItem("TDC_BLACKLIST_ATTEMPT");
	strDetail41 = pLang->GetTextItem("TDC_TLOG_DETAIL41");
	strDetail42 = pLang->GetTextItem("TDC_TLOG_DETAIL42");
	strDetail43 = pLang->GetTextItem("TDC_TLOG_DETAIL43");
	strDetail44 = pLang->GetTextItem("TDC_TLOG_DETAIL44");
	strDetail45 = pLang->GetTextItem("TDC_TLOG_DETAIL45");
	strDetail46 = pLang->GetTextItem("TDC_TLOG_DETAIL46");
	strDetail49 = pLang->GetTextItem("TDS_DURESS_FINGER");
	strDetail51 = pLang->GetTextItem("TDC_TLOG_DETAIL51");
	strDetail52 = pLang->GetTextItem("TDC_TLOG_DETAIL52");
	strDetail53 = pLang->GetTextItem("TDC_TLOG_DETAIL53");
	strDetail54 = pLang->GetTextItem("TDC_TLOG_DETAIL54");
	strDetail55 = pLang->GetTextItem("TDC_TLOG_DETAIL55");
	strDetail56 = pLang->GetTextItem("TDC_TLOG_DETAIL56");
	strDetail57 = pLang->GetTextItem("TDC_TLOG_DETAIL57");
	strDetail58 = pLang->GetTextItem("TDC_TLOG_DETAIL58");
	strDetail70 = pLang->GetTextItem("TDS_COUNTER_ERROR");
	strDetail71 = pLang->GetTextItem("TDS_COUNTER_RECOVERY");
	strNoPermission = pLang->GetTextItem("TDS_IMKEY_MSG508");

#else
	strNoneDefined = pLang->GetTextItem(TDC_NONE_DEFINE);
	strTestSubject = pLang->GetTextItem(TDC_MAIL_TEST_SUBJECT);
	strTerminal = pLang->GetTextItem(TDS_TERMINAL);
	strUser = pLang->GetTextItem(TDS_USER);
	strOccurTime = pLang->GetTextItem(TDC_OCCUR_TIME);
	strTransTime = pLang->GetTextItem(TDC_TRANS_TIME);
	strMatchingFail = pLang->GetTextItem(TDC_MATCHING_FAIL);

	strDetail11 = pLang->GetTextItem(TDC_TLOG_DETAIL11);
	strDetail15 = pLang->GetTextItem(TDC_TLOG_DETAIL15);
	strDetail25 = pLang->GetTextItem(TDC_TLOG_DETAIL25);
	strDetail26 = pLang->GetTextItem(TDC_TLOG_DETAIL26);
	strDetail28 = pLang->GetTextItem(TDC_TLOG_DETAIL28);
	strDetail39 = pLang->GetTextItem(TDC_BLACKLIST_ATTEMPT);
	strDetail41 = pLang->GetTextItem(TDC_TLOG_DETAIL41);
	strDetail42 = pLang->GetTextItem(TDC_TLOG_DETAIL42);
	strDetail43 = pLang->GetTextItem(TDC_TLOG_DETAIL43);
	strDetail44 = pLang->GetTextItem(TDC_TLOG_DETAIL44);
	strDetail45 = pLang->GetTextItem(TDC_TLOG_DETAIL45);
	strDetail46 = pLang->GetTextItem(TDC_TLOG_DETAIL46);
	strDetail49 = pLang->GetTextItem(TDS_DURESS_FINGER);
	strDetail51 = pLang->GetTextItem(TDC_TLOG_DETAIL51);
	strDetail52 = pLang->GetTextItem(TDC_TLOG_DETAIL52);
	strDetail53 = pLang->GetTextItem(TDC_TLOG_DETAIL53);
	strDetail54 = pLang->GetTextItem(TDC_TLOG_DETAIL54);
	strDetail55 = pLang->GetTextItem(TDC_TLOG_DETAIL55);
	strDetail56 = pLang->GetTextItem(TDC_TLOG_DETAIL56);
	strDetail57 = pLang->GetTextItem(TDC_TLOG_DETAIL57);
	strDetail58 = pLang->GetTextItem(TDC_TLOG_DETAIL58);
	strDetail70 = pLang->GetTextItem(TDS_COUNTER_ERROR);
	strDetail71 = pLang->GetTextItem(TDS_COUNTER_RECOVERY);
#endif

	return true;
}

bool CACServerApp::GetUSBLockString(CString& strLock)
{
	unsigned int prtPort;
	//prtPort=::lock_init_ex(0x3ff);	// 초기화 및 USB 포트에서만 메가락 찾기,  USB용에서는 0x3ff로 초기화
	prtPort=::lock_init_usb(8);	// 초기화 및 USB 포트에서만 메가락 찾기,  USB용에서는 0x3ff로 초기화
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

bool CACServerApp::CompareUSBLockKey(CString strLock, CString strKey)
{
	strLock.MakeLower();
	// 근태 체크
	if(strLock.Find(strKey) < 0) 
		return false;
	else return true;
}


bool CACServerApp::CheckUSBLock()
{
	BOOL bRet = TRUE;
	unsigned int prtPort;

#if 1	//hwang: 전면부 체크가 제대로 안되서 임시 주석품
	prtPort=::lock_init_usb(8);
	if(!prtPort) return FALSE;
#endif


	if(::lock_auto(0) != 0) 
	{
		return FALSE;
	}

	return TRUE;
}

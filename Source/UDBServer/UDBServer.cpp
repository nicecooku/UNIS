// UDBServer.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "UDBServer.h"
#include "AppVersion.h"
#include "MainFrm.h"

#include "ClientSocket.h"
#include "Util.h"


#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

HENV		henv;
CPtrList	listSocket;
CPtrList	mdbList;

/////////////////////////////////////////////////////////////////////////////
// CUDBServerApp
BEGIN_MESSAGE_MAP(CUDBServerApp, CWinApp)
	//{{AFX_MSG_MAP(CUDBServerApp)
	//}}AFX_MSG_MAP
	// Standard file based document commands
	ON_COMMAND(ID_FILE_NEW, CWinApp::OnFileNew)
	ON_COMMAND(ID_FILE_OPEN, CWinApp::OnFileOpen)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CUDBServerApp construction
BOOL Get_UNIS_Directory(char * pszDir)
{
	HKEY	hKey;
	DWORD   dwType;
	DWORD   dwSize  = MAX_PATH;
	char	szPath[MAX_PATH+1]; ZeroMemory(szPath, sizeof szPath);

	if(RegOpenKey(HKEY_LOCAL_MACHINE, _T("SOFTWARE\\UNIS"), &hKey) == ERROR_SUCCESS)
	{
		RegQueryValueEx(hKey, "PATH", NULL, &dwType, (LPBYTE)szPath, &dwSize);
		RegCloseKey(hKey);
		CopyMemory(pszDir, szPath, MAX_PATH);
		//sprintf(g_szInstallPath, "%s", szPath);
		return TRUE;
	}
	return FALSE;
}

CUDBServerApp::CUDBServerApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CUDBServerApp object

CUDBServerApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CUDBServerApp initialization
BOOL CUDBServerApp::InitInstance()
{
	//프로그램을 하나의 인스턴스로 제한
	BOOL bFound = FALSE;
    HANDLE hMutexOneInstance = CreateMutex(NULL,TRUE,_T("UDBServer_Mutex"));
    if(GetLastError() == ERROR_ALREADY_EXISTS)
        bFound = TRUE;
    if(hMutexOneInstance) 
        ReleaseMutex(hMutexOneInstance);
    if(bFound == TRUE)
	{
		return FALSE;
	}

	strncpy(m_szAppVersion, DEF_APP_VERSION, SIZE_APP_VERSION);

	SetRegistryKey(_T("UnionCommunity"));
	LoadStdProfileSettings();  // Load standard INI file options (including MRU)

	// INI 정보 읽기
	if(Get_UNIS_Directory(szInstallDir))
	{
		sprintf(szINIPath, "%sUNIS.INI",szInstallDir);
		nPortNumber = GetPrivateProfileInt("Server Config", "UDBServerPort", 9872, szINIPath);
		CString	strLogFold;
		strLogFold.Format("%sLog", szInstallDir);
		CreateDirectory(strLogFold, NULL);
	}
	else
	{
		// 루트폴더에서 처리
		strcpy(szInstallDir, "C:\\");
		sprintf(szINIPath, "%sUDBServer.ini",szInstallDir);
		nPortNumber = GetPrivateProfileInt("Server Config", "UDBServerPort", 9872, szINIPath);
	}

	// ini 정보 얻기
	char sTemp[129];
	GetPrivateProfileString("UDB Server", "Debug_Socket", "N", sTemp, sizeof(sTemp), szINIPath);
	if(sTemp[0] == 'Y' || sTemp[0] == 'y') bDebugSocket = true;
	else bDebugSocket = false;
	GetPrivateProfileString("UDB Server", "Debug_Database", "N", sTemp, sizeof(sTemp), szINIPath);
	if(sTemp[0] == 'Y' || sTemp[0] == 'y') bDebugDatabase = true;
	else bDebugDatabase = false;

	nSocketCount = 0;

	// IPV6 사용을 위해 winsock library 2.x를 로드한다. winsock 2.x를 사용하기 위해서는 ws2_32.lib 를 로드해야한다.
	WSADATA          wsd;
	if (WSAStartup(MAKEWORD(2,2), &wsd) != 0)
	{
		message_output("Fail to WSAStartup.!!!");
		return FALSE;
	}

	SQLAllocEnv(&henv);
	if(henv == NULL)
	{
		message_output("Fail to SQLAllocEnv.!!!");
		return FALSE;
	}

	message_output("Start UDBServer.!!!");
	
	m_pMainWnd = (CMainFrame*) new CMainFrame();
	
	WNDCLASS wc;
	ZeroMemory(&wc, sizeof(wc));

	wc.style          = CS_HREDRAW | CS_VREDRAW;
	wc.lpfnWndProc    = (WNDPROC)DefWindowProc;
	wc.cbClsExtra     = 0;
	wc.cbWndExtra     = 0;
	wc.hInstance      = m_hInstance;
	wc.hIcon          = NULL;
	wc.hCursor        = NULL;
	wc.hbrBackground  = NULL;
	wc.lpszMenuName   = NULL;
	wc.lpszClassName  = "UDBServerClasss";

	if(!AfxRegisterClass(&wc)) AfxThrowResourceException();

	if(!m_pMainWnd->CreateEx(0, 
						     _T("UDBServerClasss"),
							 _T("UDBServerService"),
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

	pMainFrm = (CMainFrame*)m_pMainWnd;

	pListenSocket = new CListenSocket;
	if(!pListenSocket->CreateServer(nPortNumber, SOCK_STREAM, IPPROTO_TCP))
	{
		message_output("Fail to Create Listen Socket.!!!!");
		return FALSE;
	}

	if(pListenSocket)
	{
		if(pListenSocket->Listen())
		{
			pListenSocket->fListenSocket = true;
		}
		else
		{
			message_output("Fail to Listen().!!!");
			pListenSocket->fListenSocket = false;
		}
	}

	return TRUE;
}


/////////////////////////////////////////////////////////////////////////////
// CUDBServerApp message handlers
int CUDBServerApp::ExitInstance() 
{
	message_output("Exit UDBServer.!!!");

	// Delete Listen Socket
	if(pListenSocket)
	{
		pListenSocket->Close();
		delete pListenSocket;
	}
	
	// Free Socket List 
	while(!listSocket.IsEmpty())
	{
		CMySocket *pSock = (CClientSocket*)listSocket.GetTail();
		pSock->Close();
		delete pSock; // 내부에서 listSocket제거함
	}

	// Free MDB List
	while(!mdbList.IsEmpty())
	{
		mdbItem *pItem = (mdbItem *)mdbList.GetTail();
		if(pItem)
		{
			if(pItem->hDbc)
			{
				DeleteCriticalSection(&pItem->cs);
				SQLDisconnect(pItem->hDbc);
				SQLFreeConnect(pItem->hDbc);
				pItem->hDbc = NULL;
			}
			free(pItem);
		}
		mdbList.RemoveTail();
	}

	if(henv)
	{
		SQLFreeEnv(henv);
		henv = NULL;
	}

	WSACleanup();
	
	message_output("=== bye bye ===");

	return CWinApp::ExitInstance();
}

int CUDBServerApp::CloseClientSocket(CClientSocket *pSock) 
{
	pSock->Close();
	delete pSock;
	return 0;
}


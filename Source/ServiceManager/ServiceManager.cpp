// ServiceManager.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "ServiceManager.h"

#include "MainFrame.h"
#include "Util.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif


//전역변수
char				g_szInstallPath[MAX_PATH+1];

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerApp

BEGIN_MESSAGE_MAP(CServiceManagerApp, CWinApp)
	//{{AFX_MSG_MAP(CServiceManagerApp)
	ON_COMMAND(ID_APP_ABOUT, OnAppAbout)
		// NOTE - the ClassWizard will add and remove mapping macros here.
		//    DO NOT EDIT what you see in these blocks of generated code!
	//}}AFX_MSG_MAP
	// Standard file based document commands
	ON_COMMAND(ID_FILE_NEW, CWinApp::OnFileNew)
	ON_COMMAND(ID_FILE_OPEN, CWinApp::OnFileOpen)
	// Standard print setup command
	ON_COMMAND(ID_FILE_PRINT_SETUP, CWinApp::OnFilePrintSetup)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerApp construction

CServiceManagerApp::CServiceManagerApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
	m_bAllServiceRestart = FALSE;

	statusServiceUNIS = SERVICE_STOPPED; // Error
	statusServiceUDB = SERVICE_STOPPED; // Error
	statusServiceCMD = SERVICE_STOPPED;	// Error
	statusServiceWORK = SERVICE_STOPPED;	// Error
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CServiceManagerApp object

CServiceManagerApp theApp;
CPtrList	listSocket;
/////////////////////////////////////////////////////////////////////////////
// CServiceManagerApp initialization

BOOL CServiceManagerApp::InitInstance()
{
	AfxEnableControlContainer();

	// Standard initialization
	// If you are not using these features and wish to reduce the size
	//  of your final executable, you should remove from the following
	//  the specific initialization routines you do not need.

#ifdef _AFXDLL
	Enable3dControls();			// Call this when using MFC in a shared DLL
#else
	Enable3dControlsStatic();	// Call this when linking to MFC statically
#endif

	BOOL bFound = FALSE;
	HANDLE hMutexOneInstance = CreateMutex(NULL, TRUE, _T("UNIS_ServiceManagerMutex"));
	if(GetLastError() == ERROR_ALREADY_EXISTS)
	{
		bFound = TRUE;
	}
	if(hMutexOneInstance)
	{
		ReleaseMutex(hMutexOneInstance);
	}
	if(bFound == TRUE)
	{
		return FALSE;
	}

	WSADATA			wsd;
	if( WSAStartup(MAKEWORD(2,2), &wsd) != 0)
	{
		message_output("Fail to WSAStartup.!!!");
		return FALSE;
	}	
	
// 	BYTE pbUserKey[32] ={0xcc, 0x16, 0x9a, 0x29, 0xc0, 0x5f, 0xb8, 0xd4, 0x93, 0x19, 0x9c, 0x47, 0xfe, 0xbf, 0x9e, 0x84,
// 		0xee, 0x12, 0xbe, 0x91, 0xc4, 0xea, 0xFD, 0x8A, 0x07, 0xA9, 0xB1, 0x1C, 0xaf, 0x1f, 0x8B, 0x59};
// 	SeedRoundKey(pdwRoundKey, pbUserKey);
	
	
	GetProgramDirectory(m_szInstallDir);	

	// INI 경로 설정
	sprintf(m_szINIPath, "%sUNIS.INI", m_szInstallDir);
	CString strPath;
	strPath.Format("%sLog", m_szInstallDir);
	CreateDirectory(strPath, NULL);

	SetRegistryKey(_T("UnionCommunity"));



#if 1	

	m_pMainWnd = (CMainFrame *) new CMainFrame();
	
	WNDCLASS wc;
	ZeroMemory(&wc, sizeof(wc));
	
	wc.style				= CS_HREDRAW | CS_VREDRAW;
	wc.lpfnWndProc			= (WNDPROC)DefWindowProc;
	wc.cbClsExtra			= 0;
	wc.cbWndExtra			= 0;
	wc.hInstance			= m_hInstance;
	wc.hIcon				= NULL;
	wc.hCursor				= NULL;	
	wc.hbrBackground		= NULL;
	wc.lpszMenuName			= NULL;
	wc.lpszClassName		= "UNIS_ServiceManagerClass";
	
	if(!AfxRegisterClass(&wc))
		AfxThrowResourceException();
	
	if(!m_pMainWnd->CreateEx(0, 
		_T("UNIS_ServiceManagerClass"),
		_T("UNIS_ServiceManager"),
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

	
#else
	// Register the application's document templates.  Document templates
	//  serve as the connection between documents, frame windows and views.

	CSingleDocTemplate* pDocTemplate;
	pDocTemplate = new CSingleDocTemplate(
		IDR_MAINFRAME,
		RUNTIME_CLASS(CServiceManagerDoc),
		RUNTIME_CLASS(CMainFrame),       // main SDI frame window
		RUNTIME_CLASS(CServiceManagerView));
	AddDocTemplate(pDocTemplate);

	// Parse command line for standard shell commands, DDE, file open
	CCommandLineInfo cmdInfo;
	ParseCommandLine(cmdInfo);

	// Dispatch commands specified on the command line
	if (!ProcessShellCommand(cmdInfo))
		return FALSE;

	// The one and only window has been initialized, so show and update it.
	m_pMainWnd->ShowWindow(SW_SHOW);
	m_pMainWnd->UpdateWindow();
#endif

	// Daemon 생성
	m_pListenSocket = NULL;

	// Listen Port 정보
	m_ListenPort = GetPrivateProfileInt(WATCHDOG_INI, "UNIS_ServiceManagerPort", 9874, theApp.m_szINIPath);

	m_nSocketCount = 0;
	
	m_pListenSocket = new CListenSocket;
	if(!m_pListenSocket->CreateServer(m_ListenPort, SOCK_STREAM, IPPROTO_TCP))
	{
		message_output("Fail to Create Listen Socket.!!!!");
		return FALSE;
	}
	
	if(m_pListenSocket)
	{
		if(m_pListenSocket->Listen())
		{
			m_pListenSocket->fListenSocket = true;
		}
		else
		{
			message_output("Fail to Listen().!!!");
			m_pListenSocket->fListenSocket = false;
		}
	}

	return TRUE;
}


/////////////////////////////////////////////////////////////////////////////
// CAboutDlg dialog used for App About

class CAboutDlg : public CDialog
{
public:
	CAboutDlg();

// Dialog Data
	//{{AFX_DATA(CAboutDlg)
	enum { IDD = IDD_ABOUTBOX };
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAboutDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	//{{AFX_MSG(CAboutDlg)
		// No message handlers
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

CAboutDlg::CAboutDlg() : CDialog(CAboutDlg::IDD)
{
	//{{AFX_DATA_INIT(CAboutDlg)
	//}}AFX_DATA_INIT
}

void CAboutDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAboutDlg)
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CAboutDlg, CDialog)
	//{{AFX_MSG_MAP(CAboutDlg)
		// No message handlers
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

// App command to run the dialog
void CServiceManagerApp::OnAppAbout()
{
	CAboutDlg aboutDlg;
	aboutDlg.DoModal();
}

/////////////////////////////////////////////////////////////////////////////
// CServiceManagerApp message handlers


BOOL CServiceManagerApp::GetProgramDirectory(char *pszDir)
{
	HKEY	hKey;
	DWORD   dwType;
	DWORD   dwSize  = MAX_PATH;
	char	szPath[MAX_PATH+1]; ZeroMemory(szPath, sizeof szPath);
	
	if(RegOpenKey(HKEY_LOCAL_MACHINE, _T("SOFTWARE\\UNIS"), &hKey) == ERROR_SUCCESS)
	{
		RegQueryValueEx(hKey, "PATH", NULL, &dwType, (LPBYTE)szPath, &dwSize);
		RegCloseKey(hKey);
		if(szPath[strlen(szPath)-1] != '\\') strcat(szPath, "\\"); // v.1.4.4 이상에서 수정됨
		CopyMemory(pszDir, szPath, MAX_PATH);
		sprintf(g_szInstallPath, "%s", szPath);
		return TRUE;
	}

	return FALSE;
}


int CServiceManagerApp::ExitInstance() 
{
	// TODO: Add your specialized code here and/or call the base class
	if(m_pListenSocket)
	{
		m_pListenSocket->Close();
		delete m_pListenSocket;
	}	

	while(!listSocket.IsEmpty())
	{
		CMySocket *pSock = (CClientSocket *)listSocket.GetTail();
		pSock->Close();
		delete pSock;	
	}	
	WSACleanup( );

	message_output("=== Exit Instance ===");
	
	return CWinApp::ExitInstance();
}

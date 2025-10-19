// CmdProcess.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "CmdProcess.h"

#include "Predefine.h"
#include "MainFrame.h"
#include "Util.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

CPtrList	listSocket;

/////////////////////////////////////////////////////////////////////////////
// CCmdProcessApp

BEGIN_MESSAGE_MAP(CCmdProcessApp, CWinApp)
	//{{AFX_MSG_MAP(CCmdProcessApp)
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
// CCmdProcessApp construction

CCmdProcessApp::CCmdProcessApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
	oRijndael.MakeKey("nf2q0398r5u2jfke", CRijndael::sm_chain0, 16, 16);
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CCmdProcessApp object

CCmdProcessApp theApp;
extern char				g_szInstallPath[MAX_PATH+1];

/////////////////////////////////////////////////////////////////////////////
// CCmdProcessApp initialization

BOOL CCmdProcessApp::InitInstance()
{
// 	if (!AfxSocketInit())
// 	{
// 		AfxMessageBox(IDP_SOCKETS_INIT_FAILED);
// 		return FALSE;
// 	}

	m_bConnect = FALSE;
	m_bLogon = FALSE;
	m_nPollingCount = 0;
	nAlterMax = 0;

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
	HANDLE hMutexOneInstance = CreateMutex(NULL, TRUE, _T("CmdProcessMutex"));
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
		message_write("Fail to WSAStartup.!!!");
		WSACleanup( );
		return FALSE;
	}


	BYTE pbUserKey[32] ={0xcc, 0x16, 0x9a, 0x29, 0xc0, 0x5f, 0xb8, 0xd4, 0x93, 0x19, 0x9c, 0x47, 0xfe, 0xbf, 0x9e, 0x84,
		0xee, 0x12, 0xbe, 0x91, 0xc4, 0xea, 0xFD, 0x8A, 0x07, 0xA9, 0xB1, 0x1C, 0xaf, 0x1f, 0x8B, 0x59};
	SeedRoundKey(pdwRoundKey, pbUserKey);

	
	GetProgramDirectory(m_szInstallDir);

	// INI 경로 설정
	sprintf(m_szINIPath, "%sUNIS.INI", m_szInstallDir);
	CString strPath;
	strPath.Format("%sLog", m_szInstallDir);
	CreateDirectory(strPath, NULL);

	LoadStdProfileSettings();

	GetDatabaseInfo();


	SetRegistryKey(_T("UnionCommunity"));

	// 인증 서버 접속
	SvrConnect();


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
	wc.lpszClassName		= "UNIS_CmdProcessClass";
	
	if(!AfxRegisterClass(&wc))
		AfxThrowResourceException();
	
	if(!m_pMainWnd->CreateEx(0, 
		_T("UNIS_CmdProcessClass"),
		_T("UNIS_CmdProcess"),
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
	CSingleDocTemplate* pDocTemplate;
	pDocTemplate = new CSingleDocTemplate(
		IDR_MAINFRAME,
		RUNTIME_CLASS(CCmdProcessDoc),
		RUNTIME_CLASS(CMainFrame),       // main SDI frame window
		RUNTIME_CLASS(CCmdProcessView));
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

#ifdef _LISTEN_SOCKET
	m_pListenSocket = NULL;

	// Daemon 생성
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
#endif

	return TRUE;
}


int CCmdProcessApp::ExitInstance() 
{
	// TODO: Add your specialized code here and/or call the base class
	// Delete Listen Socket
#ifdef _LISTEN_SOCKET
	if(m_pListenSocket)
	{
		m_pListenSocket->Close();
		delete m_pListenSocket;
	}	
#endif
	WSACleanup( );

	return CWinApp::ExitInstance();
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
void CCmdProcessApp::OnAppAbout()
{
	CAboutDlg aboutDlg;
	aboutDlg.DoModal();
}

/////////////////////////////////////////////////////////////////////////////
// CCmdProcessApp message handlers


BOOL CCmdProcessApp::GetProgramDirectory(char *pszDir)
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

void CCmdProcessApp::SvrConnect()
{
	if(theApp.pSocket == NULL)
	{
		theApp.pSocket = new CUCSocketClient();
	}
	
	if(theApp.m_bConnect == FALSE)
	{
		if(theApp.pSocket->ConnectServer(theApp.m_szUNISServerIP, atoi(theApp.m_UNISServerPort)) )
		{			
			theApp.m_bConnect = TRUE;
		}
		else
		{			
			theApp.pSocket->Close();
			theApp.m_bConnect = FALSE;
		}
	}
}

BOOL CCmdProcessApp::GetDatabaseInfo()
{
	//기본 Database 연결	
	char szTemp[2048];
	GetPrivateProfileString("Server Config", "UDBServerIP", "127.0.0.1", m_szUDBServerIP, sizeof m_szUDBServerIP, theApp.m_szINIPath);
	GetPrivateProfileString("Server Config", "UDBServerPort", "9872", m_UDBServerPort, sizeof m_UDBServerPort, theApp.m_szINIPath);
	
	GetPrivateProfileString("Server Config", "UNIS_ServerIP", "127.0.0.1", m_szUNISServerIP, sizeof m_szUNISServerIP, theApp.m_szINIPath);
	GetPrivateProfileString("Server Config", "UNIS_ServerPort", "9872", m_UNISServerPort, sizeof m_UNISServerPort, theApp.m_szINIPath);

	GetPrivateProfileString("CMDProcess", "DEBUG_MESSAGE", "N", szTemp, sizeof szTemp, theApp.m_szINIPath);
	if(szTemp[0] == 'Y' || szTemp[0] == 'y') theApp.m_bDebugMessage = true;
	else theApp.m_bDebugMessage = false;

	theApp.nMaxCmdDown = GetPrivateProfileInt("UNIS Server", "MaxCommandDown", 0, theApp.m_szINIPath);

	// 사용자/단말기 DB와 Memory상 비교 및 DB 정리 작업 수행 시간(1일1회 기본 03:00)
	GetPrivateProfileString("UNIS Server", "SynchDatabaseTime", "03:00", szTemp, sizeof szTemp, theApp.m_szINIPath);
	theApp.dbSynchTime = StrToVal((BYTE*)&szTemp[0], 2, 10) * 60 + StrToVal((BYTE*)&szTemp[3], 2, 10);

	// Listen Port 정보
	m_ListenPort = GetPrivateProfileInt("Cmd Process", "UNIS_CmdProcessPort", 9875, theApp.m_szINIPath);

	bool bResult = true;
	// Get Main Databse Info
	GetPrivateProfileString("Main Database Info", "ODBCName", "UNIS", theApp.dbMainInfo.OdbcName, sizeof(theApp.dbMainInfo.OdbcName), theApp.m_szINIPath);
	GetPrivateProfileString("Main Database Info", "IsEncrypt", "N", szTemp, sizeof(szTemp), theApp.m_szINIPath);
	if(szTemp[0] == 'y' || szTemp[0] == 'Y') theApp.dbMainInfo.IsEncrypt = TRUE;
	else theApp.dbMainInfo.IsEncrypt = FALSE;
	if(theApp.dbMainInfo.IsEncrypt == FALSE) 
	{
		// 평문은 그대로 저장함
		GetPrivateProfileString("Main Database Info", "LogonID", "unisuser", theApp.dbMainInfo.LogonID, sizeof(theApp.dbMainInfo.LogonID), theApp.m_szINIPath);
		GetPrivateProfileString("Main Database Info", "LogonPW", "unisamho", theApp.dbMainInfo.LogonPW, sizeof(theApp.dbMainInfo.LogonPW), theApp.m_szINIPath);
	}
	else
	{
		// 암호문은 평문으로 전환하여 저장함
		GetPrivateProfileString("Main Database Info", "LogonID", "", szTemp, sizeof(szTemp), theApp.m_szINIPath);
		DecrytoString(theApp.dbMainInfo.LogonID, szTemp);
		GetPrivateProfileString("Main Database Info", "LogonPW", "", szTemp, sizeof(szTemp), theApp.m_szINIPath);
		DecrytoString(theApp.dbMainInfo.LogonPW, szTemp);
	}
	
	return bResult;
}


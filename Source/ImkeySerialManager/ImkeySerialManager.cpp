// ImkeySerialManager.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "ImkeySerialManager.h"

#include "Predefine.h"
#include "MainFrame.h"
#include "Util.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CImkeySerialManagerApp

BEGIN_MESSAGE_MAP(CImkeySerialManagerApp, CWinApp)
	//{{AFX_MSG_MAP(CImkeySerialManagerApp)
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
// CImkeySerialManagerApp construction

CImkeySerialManagerApp::CImkeySerialManagerApp()
{
	// TODO: add construction code here,
	// Place all significant initialization in InitInstance
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CImkeySerialManagerApp object

CImkeySerialManagerApp theApp;
extern char				g_szInstallPath[MAX_PATH+1];

/////////////////////////////////////////////////////////////////////////////
// CImkeySerialManagerApp initialization

BOOL CImkeySerialManagerApp::InitInstance()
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
	HANDLE hMutexOneInstance = CreateMutex(NULL, TRUE, _T("ImkeySerialManagerMutex"));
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

	
	// Change the registry key under which our settings are stored.
	// TODO: You should modify this string to be something appropriate
	// such as the name of your company or organization.
	SetRegistryKey(_T("UnionCommunity"));

	LoadStdProfileSettings();  // Load standard INI file options (including MRU)

	// Register the application's document templates.  Document templates
	//  serve as the connection between documents, frame windows and views.
	
	GetProgramDirectory();
	sprintf(m_szINIPath, "%s\\ImkeySerialManager.INI", m_sModulePath);
	sprintf(g_szInstallPath, "%s\\", m_sModulePath);

	CString strLogPath;
	strLogPath.Format("%sLog", g_szInstallPath);
	CreateDirectory(strLogPath, NULL);

	GetDatabaseInfo();

	
	if(!ExportDBConnect())
	{
		message_write("Export DB Connect Fail!");
		return FALSE;
	}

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
	wc.lpszClassName		= "ImkeySerialManagerClass";
	
	if(!AfxRegisterClass(&wc))
		AfxThrowResourceException();
	
	if(!m_pMainWnd->CreateEx(0, 
		_T("ImkeySerialManagerClass"),
		_T("ImkeySerialManager"),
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
void CImkeySerialManagerApp::OnAppAbout()
{
	CAboutDlg aboutDlg;
	aboutDlg.DoModal();
}

/////////////////////////////////////////////////////////////////////////////
// CImkeySerialManagerApp message handlers


void CImkeySerialManagerApp::GetDatabaseInfo()
{		
	//UDB 서버
	GetPrivateProfileString("Server Config", "UDBServerIP", "127.0.0.1", m_szUDBServerIP, sizeof m_szUDBServerIP, theApp.m_szINIPath);
	GetPrivateProfileString("Server Config", "UDBServerPort", "9872", m_UDBServerPort, sizeof m_UDBServerPort, theApp.m_szINIPath);

	//바코드 시스템 DB
	GetPrivateProfileString("Main Database Info", "BARCODE", "BARCODE", theApp.dbMainInfo.OdbcName, sizeof(theApp.dbMainInfo.OdbcName), theApp.m_szINIPath);
	GetPrivateProfileString("Main Database Info", "BARCODE", "BARCODE", theApp.dbMainInfo.LogonID, sizeof(theApp.dbMainInfo.LogonID), theApp.m_szINIPath);
	GetPrivateProfileString("Main Database Info", "BARCODE", "BARCODE", theApp.dbMainInfo.LogonPW, sizeof(theApp.dbMainInfo.LogonPW), theApp.m_szINIPath);	
	
	//출고기록 업로드 싱크
	GetPrivateProfileString("Upload Synch Info", "UploadSynchTime", "0100", theApp.m_szUploadSynchTime, sizeof(theApp.m_szUploadSynchTime), theApp.m_szINIPath);

	//파트너사 리스트 업로드 싱크
	GetPrivateProfileString("Partner Synch Info", "PartnerSynchTime", "0300", theApp.m_szPartnerSynchTime, sizeof(theApp.m_szPartnerSynchTime), theApp.m_szINIPath);

	//모바일키 서버 주소
	GetPrivateProfileString("MobileKey", "DNS", "www.mobilekeyservice.com", theApp.szServerDNS, sizeof(theApp.szServerDNS), theApp.m_szINIPath);	
	GetPrivateProfileString("MobileKey", "URL", "/v1", theApp.szMobileKeyUrl, sizeof(theApp.szMobileKeyUrl), theApp.m_szINIPath);	


	//Export DB (ERP)
	theApp.m_ExportDbInfo.ExportNum = GetPrivateProfileInt("Export Database Info", "ExportNum", 0, theApp.m_szINIPath);
	for(int i = 0; i < theApp.m_ExportDbInfo.ExportNum; i++)
	{
		CString strAppName;
		strAppName.Format("Export Database %d", i+1);
		theApp.m_ExportDbInfo.info[i].IsUsed = GetPrivateProfileInt(strAppName, "IsUsed", 0, theApp.m_szINIPath);
		GetPrivateProfileString(strAppName, "OdbcName", "", theApp.m_ExportDbInfo.info[i].OdbcName, sizeof(theApp.m_ExportDbInfo.info[i].OdbcName), theApp.m_szINIPath);
		GetPrivateProfileString(strAppName, "LogonID", "", theApp.m_ExportDbInfo.info[i].LogonID, sizeof(theApp.m_ExportDbInfo.info[i].LogonID), theApp.m_szINIPath);
		GetPrivateProfileString(strAppName, "LogonPW", "", theApp.m_ExportDbInfo.info[i].LogonPW, sizeof(theApp.m_ExportDbInfo.info[i].LogonPW), theApp.m_szINIPath);
		GetPrivateProfileString(strAppName, "DBMS", "", theApp.m_ExportDbInfo.info[i].DBMS, sizeof(theApp.m_ExportDbInfo.info[i].DBMS), theApp.m_szINIPath);
		GetPrivateProfileString(strAppName, "SiteName", "", theApp.m_ExportDbInfo.info[i].SiteName, sizeof(theApp.m_ExportDbInfo.info[i].SiteName), theApp.m_szINIPath);
		theApp.m_ExportDbInfo.info[i].SiteCode = GetPrivateProfileInt(strAppName, "SiteCode", 0, theApp.m_szINIPath);
		GetPrivateProfileString(strAppName, "QueryForCheck", "", theApp.m_ExportDbInfo.info[i].QueryForCheck, sizeof(theApp.m_ExportDbInfo.info[i].QueryForCheck), theApp.m_szINIPath);	
	}
}

void CImkeySerialManagerApp::GetProgramDirectory()
{
	CString sPath;
	GetModuleFileName(AfxGetApp()->m_hInstance, sPath.GetBuffer(1024), 1024);
	sPath.ReleaseBuffer();
	
	int nPos = sPath.ReverseFind(_T('\\'));
	if(nPos >= 0)
	{
		m_sModulePath = sPath.Left(nPos);
	}
}

int CImkeySerialManagerApp::ExitInstance() 
{
	// TODO: Add your specialized code here and/or call the base class

	theApp.udbMain.dbDisconnect();
	theApp.udbMain.svrDisconnect();

	m_ExportDbInfo.udb[0].dbDisconnect();
	m_ExportDbInfo.udb[0].svrDisconnect();

	WSACleanup( );

	return CWinApp::ExitInstance();
}

BOOL CImkeySerialManagerApp::ExportDBConnect()
{
	DWORD ret= 0;
	
	ret = theApp.m_ExportDbInfo.udb[0].svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
	if(ret == RSP_OK)
	{
		ret = theApp.m_ExportDbInfo.udb[0].dbConnectOption(1);
		ret = theApp.m_ExportDbInfo.udb[0].dbConnect(ODBCERP_NAME, ODBCERP_ID, ODBCERP_PW);
		
		if(ret == RSP_OK)
			return TRUE;
	}
	return FALSE;
}

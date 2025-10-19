// UWorkServer.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "UWorkServer.h"

#include "MainFrm.h"
#include "Util.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

System_Config	sc;
char URL_GPKI_ROOT_CERT[2048];
long nSaeAllPortNum;
char WORK_DIR[2048];

/////////////////////////////////////////////////////////////////////////////
// CUWorkServerApp

BEGIN_MESSAGE_MAP(CUWorkServerApp, CWinApp)
	//{{AFX_MSG_MAP(CUWorkServerApp)
	//}}AFX_MSG_MAP
	// Standard file based document commands
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CUWorkServerApp construction

CUWorkServerApp::CUWorkServerApp()
{
	BYTE pbUserKey[32] ={0xcc, 0x16, 0x9a, 0x29, 0xc0, 0x5f, 0xb8, 0xd4, 0x93, 0x19, 0x9c, 0x47, 0xfe, 0xbf, 0x9e, 0x84,
						 0xee, 0x12, 0xbe, 0x91, 0xc4, 0xea, 0xFD, 0x8A, 0x07, 0xA9, 0xB1, 0x1C, 0xaf, 0x1f, 0x8B, 0x59};
	SeedRoundKey(pdwRoundKey, pbUserKey);
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CUWorkServerApp object

CUWorkServerApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CUWorkServerApp initialization

BOOL CUWorkServerApp::InitInstance()
{
	// 설치 폴더 위치 가져오기
	GetProgramDirectory(m_szInstallDir);

	// 로그 Path 지정
	CString strLogPath;
	strLogPath.Format("%sLog", m_szInstallDir);
	CreateDirectory(strLogPath, NULL);
	sprintf(m_szLogPath, "%sLog\\UWorkLog.txt", m_szInstallDir);

	//프로그램을 하나의 인스턴스로 제한
	BOOL bFound = FALSE;
    HANDLE hMutexOneInstance = CreateMutex(NULL,TRUE,_T("UWorkServer_Mutex"));
    if(GetLastError() == ERROR_ALREADY_EXISTS) bFound = TRUE;
    if(hMutexOneInstance) ReleaseMutex(hMutexOneInstance);
    if(bFound == TRUE)
	{
		message_write("Start server already.!!!");
		return FALSE;
	}

	SetRegistryKey(_T("UnionCommunity"));

	WSADATA          wsd;
	if (WSAStartup(MAKEWORD(2,2), &wsd) != 0)
	{
		message_write("Fail to initialize of WSAStartup().!!!");
		return FALSE;
	}

	sprintf(m_szINIPath, "%sUNIS.ini",m_szInstallDir);

	// UDB서버 접속정보 얻기
	GetPrivateProfileString("Server Config", "UDBServerIP", "127.0.0.1", sc.udbServerIP, sizeof(sc.udbServerIP) - 1, m_szINIPath);
	sc.udbServerPort = GetPrivateProfileInt("Server Config", "UDBServerPort", 9872, m_szINIPath);

	// Main Database 접속 정보 얻기
	char	szTemp[256];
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

	// 새올 연동 정보
	ZeroMemory(URL_GPKI_ROOT_CERT, sizeof(URL_GPKI_ROOT_CERT));
	ZeroMemory(WORK_DIR, sizeof(WORK_DIR));
	GetPrivateProfileString("SaeAll", "URL_GPKI_ROOT_CERT", "", URL_GPKI_ROOT_CERT, sizeof(URL_GPKI_ROOT_CERT) - 1, m_szINIPath);
	GetPrivateProfileString("SaeAll", "WORK_DIR", ".", WORK_DIR, sizeof(WORK_DIR) - 1, m_szINIPath);
	nSaeAllPortNum = GetPrivateProfileInt("SaeAll", "ServerPort", 2205, m_szINIPath);

	if(theApp.udb.svrConnect(sc.udbServerIP, sc.udbServerPort) == RSP_OK)
	{
		if(theApp.udb.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW) == RSP_OK)
		{
			udbConnect = true;
		}
		else
		{
			message_write(theApp.udb.ErrorString("[C:UNIS] Fail to connect UNIS_Database"));
			udbConnect = false;
		}
	}
	else
	{
		message_write(theApp.udb.ErrorString("Fail to connect UDBServer.!!!"));
		udbConnect = false;
	}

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
	wc.lpszClassName  = "UWorkServerClass";

	if(!AfxRegisterClass(&wc)) AfxThrowResourceException();

	if(!m_pMainWnd->CreateEx(0, 
						     _T("UWorkServerClass"),
							 _T("UWorkServer"),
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
// CUWorkServerApp message handlers


int CUWorkServerApp::ExitInstance() 
{
	// TODO: Add your specialized code here and/or call the base class
	return CWinApp::ExitInstance();
}

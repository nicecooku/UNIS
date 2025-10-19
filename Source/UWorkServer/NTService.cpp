// NTService.cpp
//
// Implementation of CNTService

#include "stdafx.h"
#include "NTService.h"
#include "sqlext.h"

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// 전역 변수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
BYTE		_bIsRunning;
BYTE        _bIsStop;
EVENT       evt;
///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// 전역 함수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// External 변수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
extern int  dataType[2][7];
extern int  dbType;
extern char	_comName[MAX_COMPUTERNAME_LENGTH+1];
///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// External 함수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////

///////////////////////////////////////////////////////////////////////////////////////////////////////
//
// External 함수 선언부
//
///////////////////////////////////////////////////////////////////////////////////////////////////////
extern void	display_status( char *str, int len );

// static variables
CNTService* CNTService::m_pInst = 0;


CNTService::CNTService(LPTSTR pName, LPTHREAD_START_ROUTINE pThreadFunc, LPVOID pParams)
{
	m_hServiceStatus = NULL;
	m_srvName = pName;
	m_dwCurrState = SERVICE_STOPPED;
	m_hThread = NULL;
	m_hEvent = NULL;
	m_pThreadFn = pThreadFunc; 
    m_iMajorVersion = 2;
    m_iMinorVersion = 1;

}

CNTService::~CNTService()
{
}


CNTService * CNTService::Create(LPTSTR pName, LPTHREAD_START_ROUTINE pThreadFunc, LPVOID pParams)
{
	if(m_pInst == 0)
		m_pInst = new CNTService(pName, pThreadFunc, pParams);

	return m_pInst;
}
////////////////////////////////////////////////////////////////////////////////////////
// Default command line argument parsing

// Returns TRUE if it found an arg it recognised, FALSE if not
// Note: processing some arguments causes output to stdout to be generated.
BOOL CNTService::ParseStandardArgs(int argc, char* argv[])
{
    if (argc <= 1) 
	{
		return FALSE;
	}

    if (_stricmp(argv[1], "-v") == 0) 
	{
        printf("%s Version %d.%d\n", m_srvName, m_iMajorVersion, m_iMinorVersion);
        printf("The service is %s installed\n", IsInstalled() ? "currently" : "not");
        return TRUE; 
    } 
	else if(_stricmp(argv[1], "-i") == 0) 
	{

        if(IsInstalled()) 
		{
            printf("%s is already installed\n", m_srvName);
            if (ReInstall()) 
			{
                printf("%s installed\n", m_srvName);
            } 
			else 
			{
                printf("%s failed to install. Error %d\n", m_srvName, GetLastError());
            }

        } 
		else 
		{
            if(Install()) 
			{
                printf("%s installed\n", m_srvName);
            } 
			else 
			{
                printf("%s failed to install. Error %d\n", m_srvName, GetLastError());
            }
        }

        return TRUE; // say we processed the argument

    } 
	else if (_stricmp(argv[1], "-u") == 0) 
	{

        if (!IsInstalled()) 
		{
            printf("%s is not installed\n", m_srvName);
        } 
		else 
		{
            if (Uninstall()) 
			{
                char szFilePath[MAX_PATH];
                ::GetModuleFileName(NULL, szFilePath, sizeof(szFilePath));
                printf("%s removed. (You must delete the file (%s) yourself.)\n",
                       m_srvName, szFilePath);
            } 
			else 
			{
                printf("Could not remove %s. Error %d\n", m_srvName, GetLastError());
            }
        }
        return TRUE;
    
    }
         
    return FALSE;
}

////////////////////////////////////////////////////////////////////////////////////////
// Install/uninstall routines

// Test if the service is currently installed
BOOL CNTService::IsInstalled()
{
    BOOL bResult = FALSE;

    // Open the Service Control Manager
    SC_HANDLE hSCM = ::OpenSCManager(NULL,						// local machine
                                     NULL,						// ServicesActive database
                                     SC_MANAGER_ALL_ACCESS);	// full access

    if (hSCM) 
	{

        // Try to open the service
        SC_HANDLE hService = ::OpenService(hSCM,
                                           m_srvName,
                                           SERVICE_QUERY_CONFIG);
        if (hService) 
		{
            bResult = TRUE;
            ::CloseServiceHandle(hService);
			::DeleteService(hService);
        }

        ::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);
    }
    
    return bResult;
}


BOOL CNTService::Install()
{

    SC_HANDLE hSCM = ::OpenSCManager(NULL,						// local machine
                                     NULL,						// ServicesActive database
                                     SC_MANAGER_ALL_ACCESS);	// full access

    if (!hSCM) return FALSE;

    char szFilePath[MAX_PATH];
    ::GetModuleFileName(NULL, szFilePath, sizeof(szFilePath));

    // Create the service
    SC_HANDLE hService = ::CreateService(hSCM,
                                         m_srvName,
                                         m_srvName,
                                         SERVICE_ALL_ACCESS,
                                         SERVICE_WIN32_OWN_PROCESS,
                                         SERVICE_AUTO_START,        // start condition
                                         SERVICE_ERROR_NORMAL,
                                         szFilePath,
                                         NULL,
                                         NULL,
                                         NULL,
                                         NULL,
                                         NULL);


 
    if (!hService) 
	{
        ::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);
        return FALSE;
    }


    char szKey[256];
    HKEY hKey = NULL;

    strcpy(szKey, "SYSTEM\\CurrentControlSet\\Services\\EventLog\\Application\\");
    strcat(szKey, m_srvName);

    if (::RegCreateKey(HKEY_LOCAL_MACHINE, szKey, &hKey) != ERROR_SUCCESS) 
	{
        ::CloseServiceHandle(hService);
        ::CloseServiceHandle(hSCM);
        return FALSE;
    }


    ::RegSetValueEx(hKey,
                    "EventMessageFile",
                    0,
                    REG_EXPAND_SZ, 
                    (CONST BYTE*)szFilePath,
                    strlen(szFilePath) + 1);     


    DWORD dwData = EVENTLOG_ERROR_TYPE | EVENTLOG_WARNING_TYPE | EVENTLOG_INFORMATION_TYPE;

    ::RegSetValueEx(hKey,
                    "TypesSupported",
                    0,
                    REG_DWORD,
                    (CONST BYTE*)&dwData,
                     sizeof(DWORD));

    ::RegCloseKey(hKey);



    LogEvent(_EVENTLOG_INFORMATION_TYPE, _SERVER, 0, "000000", "Service is installed");


    ::CloseServiceHandle(hService);
    ::CloseServiceHandle(hSCM);

    return TRUE;
}



BOOL CNTService::ReInstall()
{

    SC_HANDLE hSCM = ::OpenSCManager(NULL,						// local machine
                                     NULL,						// ServicesActive database
                                     SC_MANAGER_ALL_ACCESS);	// full access

    if (!hSCM) return FALSE;

     SC_HANDLE hService = ::OpenService(hSCM,
                                        m_srvName,
                                        SERVICE_ALL_ACCESS );
    if (!hService) 
	{
        ::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);

		return FALSE;
    }

    char szFilePath[MAX_PATH];
    ::GetModuleFileName(NULL, szFilePath, sizeof(szFilePath));

    // Create the service
 	BOOL bResult = ChangeServiceConfig(hService,	// handle to service
						SERVICE_WIN32_OWN_PROCESS,  // type of service
						SERVICE_AUTO_START,			// when to start service
						SERVICE_ERROR_NORMAL,		// severity if service fails to start
						szFilePath,					// pointer to service binary file name
						NULL,						// pointer to load ordering group name
						NULL,						// pointer to variable to get tag identifier
						NULL,						// pointer to array of dependency names
						NULL,						// pointer to account name of service
						NULL,						// pointer to password for service account
						m_srvName					// pointer to display name
						);
 
    if (!bResult) 
	{
		::CloseServiceHandle(hService);
        ::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);
        return FALSE;
    }


    char szKey[256];
    HKEY hKey = NULL;

    strcpy(szKey, "SYSTEM\\CurrentControlSet\\Services\\EventLog\\Application\\");
    strcat(szKey, m_srvName);

    if (::RegCreateKey(HKEY_LOCAL_MACHINE, szKey, &hKey) != ERROR_SUCCESS) 
	{
		::CloseServiceHandle(hService);
        ::CloseServiceHandle(hSCM);
        return FALSE;
    }


    ::RegSetValueEx(hKey,
                    "EventMessageFile",
                    0,
                    REG_EXPAND_SZ, 
                    (CONST BYTE*)szFilePath,
                    strlen(szFilePath) + 1);     


    DWORD dwData = EVENTLOG_ERROR_TYPE | EVENTLOG_WARNING_TYPE | EVENTLOG_INFORMATION_TYPE;

    ::RegSetValueEx(hKey,
                    "TypesSupported",
                    0,
                    REG_DWORD,
                    (CONST BYTE*)&dwData,
                     sizeof(DWORD));

    ::RegCloseKey(hKey);



    LogEvent(_EVENTLOG_INFORMATION_TYPE, _SERVER, 0, "000000", "Service is installed");

	::CloseServiceHandle(hService);
    ::CloseServiceHandle(hSCM);

    return TRUE;
}


BOOL CNTService::Uninstall()
{
    SC_HANDLE hSCM = ::OpenSCManager(NULL,						// local machine
                                     NULL,						// ServicesActive database
                                     SC_MANAGER_ALL_ACCESS);	// full access

    if (!hSCM) return FALSE;

    BOOL bResult = FALSE;

    SC_HANDLE hService = ::OpenService(hSCM,
                                       m_srvName,
                                       DELETE);
    if (hService) 
	{
        if (::DeleteService(hService)) 
		{
			LogEvent(_EVENTLOG_INFORMATION_TYPE, _SERVER, 0, "000000", "Service is removed");
            bResult = TRUE;
        } 
		else 
		{
			LogEvent(_EVENTLOG_ERROR_TYPE, _SERVER, 0, "000000", "Service is not removed");
        }

        ::CloseServiceHandle(hService);
		::DeleteService(hService);
    }
    
    ::CloseServiceHandle(hSCM);
	::DeleteService(hSCM);

    return bResult;
}


//////////////////////////////////////////////////////////////////////////////////////////////
// Service startup and registration
BOOL CNTService::StartService()
{
    SERVICE_TABLE_ENTRY st[] = 
	{
        {m_srvName, ServiceMain}, {NULL, NULL}
    };

    BOOL b = ::StartServiceCtrlDispatcher(st);

	if(b==0)
	{
		LPTSTR lpszTemp = NULL;
		::FormatMessage(FORMAT_MESSAGE_ALLOCATE_BUFFER | FORMAT_MESSAGE_FROM_SYSTEM |FORMAT_MESSAGE_ARGUMENT_ARRAY,
						   NULL,
						   GetLastError(),
						   LANG_NEUTRAL,
						   (LPTSTR)&lpszTemp,
						   0,
						   NULL);

	    //DebugMsg(lpszTemp);
	}

    return b;
}



void CALLBACK CNTService::ServiceMain(DWORD dwArgc, LPTSTR* lpszArgv)
{
	if(m_pInst == NULL)
		return;
    SERVICE_STATUS_HANDLE hService = RegisterServiceCtrlHandler(m_pInst->m_srvName, reinterpret_cast<LPHANDLER_FUNCTION>(Handler));

	if(hService == 0)
	{
		LogEvent(_EVENTLOG_ERROR_TYPE, _SERVER, 0, "000000", "Control handler is not installed");
		return;
	}
	else
		m_pInst->m_hServiceStatus = hService;

	m_pInst->TellSCM(SERVICE_START_PENDING, 0, 1);
	m_pInst->TellSCM(SERVICE_RUNNING, 0, 0);

	//LogEvent(_EVENTLOG_INFORMATION_TYPE, _SERVER, 0, "000000", "Service is started");

	m_pInst->m_hEvent = CreateEvent(NULL, FALSE, FALSE, NULL);

	m_pInst->Run();

	SetEvent(m_pInst->m_hEvent);

	CloseHandle(m_pInst->m_hEvent);

}


///////////////////////////////////////////////////////////////////////////////////////////
// status functions
BOOL CNTService::TellSCM(DWORD dwState, DWORD dwExitCode, DWORD dwProgress)
{
	SERVICE_STATUS srvStatus;

	//자체적인 프로세스에서 서비스를 실행중이다.
	srvStatus.dwServiceType = SERVICE_WIN32_OWN_PROCESS;

	// 인수로부터 서비스의 상태를 설정하고, 나중의 사용을 위해 저장한다.
	srvStatus.dwCurrentState = m_pInst->m_dwCurrState = dwState;

	// SCM으로부터 어떤 명령을 받아들일 것인가? 모드 공통적인 명령을 받아들인다.
	srvStatus.dwControlsAccepted = SERVICE_ACCEPT_STOP|
								   SERVICE_ACCEPT_SHUTDOWN|
								   SERVICE_ACCEPT_PAUSE_CONTINUE;

	// 서비스의 Win32 종료 코드를 설정한다.
	srvStatus.dwWin32ExitCode = dwExitCode;

	// 서비스 전용 종료 코드를 설정한다.
	srvStatus.dwServiceSpecificExitCode = dwExitCode;

	// 체크 포인트값을 설정한다.
	srvStatus.dwCheckPoint = dwProgress;

	// 3초의 대기시간 경과값
	srvStatus.dwWaitHint = 3000;

	// SCM에 구조체를 전달한다.

	CopyMemory(&m_Status, &srvStatus, sizeof SERVICE_STATUS);

	return ::SetServiceStatus(m_hServiceStatus, &m_Status);
}

///////////////////////////////////////////////////////////////////////////////////////////
// Service initialization

BOOL CNTService::Initialize()
{
	// Listen 소켓생성과 데이터베이스 컨넥션을 한다.
    return TRUE;
}




///////////////////////////////////////////////////////////////////////////////////////////////
// main function to do the real work of the service

// This function performs the main work of the service. 
// When this function returns the service has stopped.
void CNTService::Run()
{
	MSG msg;

	_bIsRunning = 1;

	while (_bIsRunning == 1) 
	{
		//if(PeekMessage(&msg,0,(UINT)NULL,(UINT)NULL,PM_REMOVE)) 
		if(GetMessage(&msg,NULL,(UINT)NULL,PM_REMOVE)) 
		{
			TranslateMessage(&msg);
			DispatchMessage(&msg);
		}
	}

}


//////////////////////////////////////////////////////////////////////////////////////
// Control request handlers

// static member function (callback) to handle commands from the
// service control manager

void CNTService::Handler(DWORD dwOpcode)
{
  
    switch (dwOpcode) 
	{
    case SERVICE_CONTROL_STOP: // 1
        m_pInst->TellSCM(SERVICE_STOP_PENDING, 0, 1);
		m_pInst->OnStop();
		m_pInst->TellSCM(SERVICE_STOPPED, 0, 0);
		//LogEvent(_EVENTLOG_INFORMATION_TYPE, _SERVER, 0, "000000", "Service is stopped");
        break;

    case SERVICE_CONTROL_PAUSE: // 2
        m_pInst->OnPause();
        break;

    case SERVICE_CONTROL_CONTINUE: // 3
        m_pInst->OnContinue();
        break;

    case SERVICE_CONTROL_INTERROGATE: // 4
        m_pInst->OnInterrogate();
        break;

    case SERVICE_CONTROL_SHUTDOWN: // 5
        m_pInst->OnShutdown();
        break;

    default:
        if (dwOpcode >= SERVICE_CONTROL_USER) 
		{
            if (!m_pInst->OnUserControl(dwOpcode)) 
			{
				LogEvent(_EVENTLOG_ERROR_TYPE, _SERVER, 0, "000000", "Service is received bad request");
            }
        }
		else 
		{
			LogEvent(_EVENTLOG_ERROR_TYPE, _SERVER, 0, "000000", "Service is received bad request");
        }
        break;
    }


    //::SetServiceStatus(m_pInst->m_hServiceStatus, &m_pInst->m_Status);
}
        
// Called when the service is first initialized
BOOL CNTService::OnInit()
{
	return TRUE;
}

// Called when the service control manager wants to stop the service
void CNTService::OnStop()
{
	_bIsRunning = 0;
	WaitForSingleObject(m_pInst->m_hEvent, 3000);
}

// called when the service is interrogated
void CNTService::OnInterrogate()
{
}

// called when the service is paused
void CNTService::OnPause()
{
}

// called when the service is continued
void CNTService::OnContinue()
{
}

// called when the service is shut down
void CNTService::OnShutdown()
{
	_bIsRunning = 0;
	WaitForSingleObject(m_pInst->m_hEvent, 3000);
	::SendMessage(m_hMainWnd, WM_CLOSE, NULL, NULL);
}

// called when the service gets a user control message
BOOL CNTService::OnUserControl(DWORD dwOpcode)
{
    return FALSE; 
}


////////////////////////////////////////////////////////////////////////////////////////////
// Debugging support

/*
void CNTService::DebugMsg(const char* pszFormat, ...)
{
    char buf[1024];
    sprintf(buf, "[%s](%lu): ", m_srvName, GetCurrentThreadId());
	va_list arglist;
	va_start(arglist, pszFormat);
    vsprintf(&buf[strlen(buf)], pszFormat, arglist);
	va_end(arglist);
    strcat(buf, "\n");
    OutputDebugString(buf);
}
*/





void CNTService::GetInitializeValue()
{

}

BOOL LogEvent(char bType, char bSrc, long srcId, char * event, char * content)
{
/*
	SYSTEMTIME	stime;
	RETCODE retCode;

	GetLocalTime(&stime);
	char date[9], time[7], type[2], src[2];

	wsprintf(date, "%04d%02d%02d", stime.wYear, stime.wMonth, stime.wDay);
	wsprintf(time, "%02d%02d%02d", stime.wHour, stime.wMinute, stime.wSecond);
    wsprintf(type, "%c", bType);
	wsprintf(src, "%c", bSrc);

	long nameLen=30, idnoLen=30, dateLen=8, timeLen=6, longLen=sizeof(long), shortLen=sizeof(short), eventLen=6, byteLen=1, comLen=MAX_COMPUTERNAME_LENGTH, cntLen=1024; 

	dateLen  = strlen(date);
	timeLen  = strlen(time);
	comLen   = strlen(_comName);
	eventLen = strlen(event);
	cntLen   = strlen(content);
	
	retCode = DBInsertRecordWithFieldData_Temp("TEVENT", 8, "E_DATE",	 SQL_C_CHAR,  _dataType[0][T_CHAR],		  date,		 &dateLen,
															"E_TIME",	 SQL_C_CHAR,  _dataType[0][T_CHAR],		  time,		 &timeLen,
															"E_TYPE",	 SQL_C_CHAR,  _dataType[0][T_CHAR],		  type,		 &byteLen,
															"E_SOURCE",	 SQL_C_CHAR,  _dataType[0][T_CHAR],		  src,		 &byteLen,
															"E_SOURCEID",SQL_C_LONG,  _dataType[0][T_INT],		  &srcId,	 &longLen,
															"E_COMPUTER",SQL_C_CHAR,  _dataType[0][T_VARCHAR],	  _comName,  &comLen,
															"E_EVENT",	 SQL_C_CHAR,  _dataType[0][T_VARCHAR],	  event,     &eventLen,
															"E_CONTENT", SQL_C_CHAR,  _dataType[0][T_LONGVARCHAR], content,  &cntLen);

*/	return TRUE;
}


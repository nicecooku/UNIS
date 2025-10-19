// Util.cpp : implementation file
//

#include "stdafx.h"
#include "ServiceManager.h"
#include "Util.h"
#include <winsvc.h>


extern char myComputerName[MAX_COMPUTERNAME_LENGTH + 1];

//extern char myComputerName[MAX_COMPUTERNAME_LENGTH + 1];

#ifndef WIN95_ENUM_H_INLCUDED
#define WIN95_ENUM_H_INLCUDED

#include <tlhelp32.h>   // Toolhelp 32
#define WIN32_LEAN_AND_MEAN

// Win95 functions
typedef BOOL (WINAPI *PROCESSWALK)(
    HANDLE hSnapshot,    
    LPPROCESSENTRY32 lppe
);
 
typedef HANDLE (WINAPI *CREATESNAPSHOT)(
    DWORD dwFlags, 
    DWORD th32ProcessID
); 
#endif

// bool GetWatchDogEnableUNIS(BOOL bSetServiceLogon)
// {
// 	bool bRet = false;
// 
// 	HKEY	hKey;
// 	DWORD   dwType;
// 	char	szValue[128]; ZeroMemory(szValue, sizeof szValue);
// 	DWORD   dwSize  = sizeof(szValue);
// 
// 	long nRet;
// 	if(bSetServiceLogon) nRet = RegOpenKey(HKEY_CURRENT_USER, _T("SOFTWARE\\UnionCommunity\\UNIS_Server\\UNIS_WATCHDOG"), &hKey);
// 	else  nRet = RegOpenKey(HKEY_USERS, _T(".DEFAULT\\SOFTWARE\\UnionCommunity\\UNIS_Server\\UNIS_WATCHDOG"), &hKey);
// 
// 	if(nRet == ERROR_SUCCESS)
// 	{
// 		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szValue, &dwSize);
// 		RegCloseKey(hKey);
// 		if(szValue[0] == 'T') bRet = true;
// 		else bRet = false;
// 	}
// 	return bRet;
// }

// bool GetWatchDogEnableUDB(BOOL bSetServiceLogon)
// {
// 	bool bRet = false;
// 
// 	HKEY	hKey;
// 	DWORD   dwType;
// 	char	szValue[128]; ZeroMemory(szValue, sizeof szValue);
// 	DWORD   dwSize  = sizeof(szValue);
// 
// 	long nRet;
// 	if(bSetServiceLogon) nRet = RegOpenKey(HKEY_CURRENT_USER, _T("SOFTWARE\\UnionCommunity\\UDBServer\\UDB_WATCHDOG"), &hKey);
// 	else  nRet = RegOpenKey(HKEY_USERS, _T(".DEFAULT\\SOFTWARE\\UnionCommunity\\UDBServer\\UDB_WATCHDOG"), &hKey);
// 
// 	if(nRet == ERROR_SUCCESS)
// 	{
// 		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szValue, &dwSize);
// 		RegCloseKey(hKey);
// 		if(szValue[0] == 'T') bRet = true;
// 		else bRet = false;
// 	}
// 	return bRet;
// }

bool GetWatchDogValueUNIS(char *pStrTime)
{
	bool bRet = false;
	CString strRet; strRet = "";

	HKEY	hKey;
	DWORD   dwType;
	DWORD   dwSize  = MAX_PATH;
	char	szEnable1[128]; ZeroMemory(szEnable1, sizeof szEnable1);
	char	szEnable2[128]; ZeroMemory(szEnable2, sizeof szEnable2);
	char	szTime1[128]; ZeroMemory(szTime1, sizeof szTime1);
	char	szTime2[128]; ZeroMemory(szTime2, sizeof szTime2);

	long nRet;
// 	nRet = RegOpenKey(HKEY_CURRENT_USER, _T("SOFTWARE\\UnionCommunity\\UNIS_Server\\UNIS_WATCHDOG"), &hKey);
// 	
// 	if(nRet == ERROR_SUCCESS)
// 	{		
// 		RegQueryValueEx(hKey, "WatchDog_MainFrame", NULL, &dwType, (LPBYTE)szTime1, &dwSize);
// 		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szEnable1, &dwSize);
// 		RegCloseKey(hKey);		
// 	}
    nRet = RegOpenKey(HKEY_USERS, _T(".DEFAULT\\SOFTWARE\\UnionCommunity\\UNIS_Server\\UNIS_WATCHDOG"), &hKey);
	if(nRet == ERROR_SUCCESS)
	{		
		RegQueryValueEx(hKey, "WatchDog_MainFrame", NULL, &dwType, (LPBYTE)szTime2, &dwSize);
		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szEnable2, &dwSize);
		RegCloseKey(hKey);		
	}
	
	CString strVal1, strVal2;
	strVal1 = szTime1;
	strVal2 = szTime2;

	strVal1.Replace("-", "");
	strVal1.Replace(":", "");
	strVal1.Replace(" ", "");
	strVal2.Replace("-", "");
	strVal2.Replace(":", "");
	strVal2.Replace(" ", "");

	if( strcmp(strVal1, strVal2) > 0 )
	{
		strcpy(pStrTime , szTime1);
		if(szEnable1[0] == 'T') bRet = true;
	}
	else
	{
		strcpy(pStrTime , szTime2);
		if(szEnable2[0] == 'T') bRet = true;
	}

	return bRet;
}

bool GetWatchDogValueUDB(char *pStrTime)
{
	bool bRet = false;
	CString strRet; strRet = "";

	HKEY	hKey;
	DWORD   dwType;
	DWORD   dwSize  = MAX_PATH;
	char	szEnable1[128]; ZeroMemory(szEnable1, sizeof szEnable1);
	char	szEnable2[128]; ZeroMemory(szEnable2, sizeof szEnable2);
	char	szTime1[128]; ZeroMemory(szTime1, sizeof szTime1);
	char	szTime2[128]; ZeroMemory(szTime2, sizeof szTime2);

	long nRet;
// 	nRet = RegOpenKey(HKEY_CURRENT_USER, _T("SOFTWARE\\UnionCommunity\\UDBServer\\UDB_WATCHDOG"), &hKey);
// 	if(nRet == ERROR_SUCCESS)
// 	{
// 		RegQueryValueEx(hKey, "WatchDog_MainFrame", NULL, &dwType, (LPBYTE)szTime1, &dwSize);
// 		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szEnable1, &dwSize);
// 		RegCloseKey(hKey);
// 	}
	
	nRet = RegOpenKey(HKEY_USERS, _T(".DEFAULT\\SOFTWARE\\UnionCommunity\\UDBServer\\UDB_WATCHDOG"), &hKey);
	if(nRet == ERROR_SUCCESS)
	{
		RegQueryValueEx(hKey, "WatchDog_MainFrame", NULL, &dwType, (LPBYTE)szTime2, &dwSize);
		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szEnable2, &dwSize);
		RegCloseKey(hKey);
	}

	
	CString strVal1, strVal2;
	strVal1 = szTime1;
	strVal2 = szTime2;
	
	strVal1.Replace("-", "");
	strVal1.Replace(":", "");
	strVal1.Replace(" ", "");
	strVal2.Replace("-", "");
	strVal2.Replace(":", "");
	strVal2.Replace(" ", "");
	
	if( strcmp(strVal1, strVal2) > 0 )
	{
		strcpy(pStrTime , szTime1);
		if(szEnable1[0] == 'T') bRet = true;
	}
	else
	{
		strcpy(pStrTime , szTime2);
		if(szEnable2[0] == 'T') bRet = true;
	}
	
	return bRet;
}

void message_output(LPCSTR msg, int value)
{
	CString str;
	str.Format("%s (%d)", msg, value);
	message_output(str);
}

void message_output(int value, LPCSTR msg)
{
	CString str;
	str.Format("[%d] %s", value, msg);
	message_output(str);
}

void message_output(int value1, LPCSTR msg, int value2)
{
	CString str;
	str.Format("[%d] %s (%d)", value1, msg, value2);
	message_output(str);
}

void message_output(LPCSTR msg)
{
	SYSTEMTIME st;
	GetLocalTime(&st);

	char		sline[1024];
	FILE *		fplog;

	COleDateTime tm = COleDateTime::GetCurrentTime();

	CString strLogFilePath;
	strLogFilePath.Format("%sLog\\UNIS_ServiceManager_%04d-%02d-%02d.txt", theApp.m_szInstallDir, tm.GetYear(), tm.GetMonth(), tm.GetDay());

	if((fplog = fopen(strLogFilePath, "a+b")) == NULL ) return;
	sprintf(sline, "%04d/%02d/%02d %02d:%02d:%02d %s\r\n", tm.GetYear(), tm.GetMonth(), tm.GetDay(), tm.GetHour(), tm.GetMinute(), tm.GetSecond(), msg);

	fwrite(sline, strlen(sline), 1, fplog);
	fclose( fplog );
}

CString GetStatusString(BYTE type, long tmCount)
{
	CString	str = _T("");

	switch(type)
	{
	case 1:
		str.Format("Not installed !!![%d]", tmCount);
		break;
	case 2:
		str.Format("Process running !!![%d]", tmCount);
		break;
	case 3:
		str.Format("Service running !!![%d]", tmCount);
		break;
	case 4:
		str.Format("Service stopped !!![%d]", tmCount);
		break;
	case 5:
		str.Format("Service paused !!![%d]", tmCount);
		break;
	case 11:
		str.Format("Service starting ...[%d]", tmCount);
		break;
	case 12:
		str.Format("Service stopping ...[%d]", tmCount);
		break;
	case 13:
		str.Format("Service pausing ...[%d]", tmCount);
		break;
	case 14:
		str.Format("Service continuing ...[%d]", tmCount);
		break;
	default:
		str.Format("Error ...............[%d]", tmCount);
		break;
	}
	return str;
}

BOOL InitW32(void)
{
	BYTE	VERSION_MINOR = 0x00; 
	BYTE	VERSION_MAJOR = 0x04;

    int           Error;				// catches return value of WSAStartup     
	WORD          VersionRequested;		// passed to WSAStartup     
	WSADATA       WsaData;				// receives data from WSAStartup     
	BOOL          ReturnValue = TRUE;	// return value      

	// Start WinSock 2.  If it fails, we don't need to call     
	// WSACleanup().     

	VersionRequested = MAKEWORD(VERSION_MAJOR, VERSION_MINOR);     
	Error = WSAStartup(VersionRequested, &WsaData);     

	if (Error) 
	{         
		//Could not find high enough version of WinSock         
		ReturnValue = FALSE;     
	} 
	else 
	{          
		// Now confirm that the WinSock 2 DLL supports the exact version         
		// we want. If not, make sure to call WSACleanup().         
		if (LOBYTE(WsaData.wVersion) != VERSION_MAJOR || HIBYTE(WsaData.wVersion) != VERSION_MINOR) 
		{             
			//Could not find the correct version of WinSock             
			WSACleanup();
			VersionRequested = MAKEWORD(LOBYTE(WsaData.wVersion), HIBYTE(WsaData.wVersion));     

			Error = WSAStartup(VersionRequested, &WsaData);

			if(Error)
			{
				ReturnValue = FALSE;
			}
			else
			{
				ReturnValue = TRUE;
			}
			
		}     
	}     

	return(ReturnValue); 
}

// Find Process in Task Manager
BOOL FindBackgroundProcess(LPCSTR strProcName)
{
	BOOL			bRet = FALSE;
	CREATESNAPSHOT	CreateToolhelp32Snapshot; 
	PROCESSWALK		Process32First; 
	PROCESSWALK		Process32Next; 
	HANDLE kernel = NULL;
	HANDLE snapshot = NULL;
	PROCESSENTRY32 proc;

	kernel = GetModuleHandle("KERNEL32.DLL");
	if(kernel == NULL) return FALSE;

	CreateToolhelp32Snapshot = (CREATESNAPSHOT)GetProcAddress((HINSTANCE)kernel, "CreateToolhelp32Snapshot"); 
	Process32First = (PROCESSWALK)GetProcAddress((HINSTANCE)kernel, "Process32First"); 
	Process32Next  = (PROCESSWALK)GetProcAddress((HINSTANCE)kernel, "Process32Next"); 

	if (NULL == CreateToolhelp32Snapshot || NULL == Process32First || NULL == Process32Next)
	{
		//message_output(TXT_MSG_LOADFAIL);
		return bRet;
	}

	proc.dwSize = sizeof(proc);

	snapshot = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);

	Process32First(snapshot, &proc);
	char	exeFileName[MAX_PATH+1];
	sprintf(exeFileName, "%s.exe", strProcName);
	do
	{
		if(!stricmp(proc.szExeFile, exeFileName))
		{
			bRet = TRUE;
			break;
		}

	} while (Process32Next(snapshot, &proc) == TRUE);

	CloseHandle(snapshot);
	return bRet;
}

bool RemoveProcess(HWND hWnd, LPCSTR strProcClass)
{
	COPYDATASTRUCT cds;
	cds.cbData = NULL;
	cds.lpData = NULL;
	cds.dwData = WM_CLOSE;

	HWND hWndTemp = ::FindWindow(strProcClass, NULL);

	if(::IsWindow(hWndTemp))
	{
		::SendMessage(hWndTemp, WM_COPYDATA, (WPARAM)hWnd, (LPARAM)&cds);
		return true;
	}
	else 
		return false;
}

BYTE GetServiceStatus(LPCSTR serviceName)
{
	EnterGCS(GCS_SERVICE_STATUS, "");

	CString	str;
	BYTE	retService = 0; // Error
	SERVICE_STATUS ss;

	// Service Check
	SC_HANDLE hSCM = ::OpenSCManager(myComputerName,					// local machine
									 NULL,						// ServicesActive database
									 SC_MANAGER_ALL_ACCESS);	// full access
	if(!hSCM)
	{
		str.Format("[%s] Service manager open fail !!!", serviceName); 
		message_output(str);
		LeaveGCS(GCS_SERVICE_STATUS);
		return retService;
	}

	// Try to open the service
	SC_HANDLE hService = ::OpenService(hSCM, serviceName,
									   SERVICE_START|SERVICE_QUERY_STATUS);
	if(!hService) 
	{
		::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);
		// Backgroud Process Check
		if(FindBackgroundProcess(serviceName))
			retService = 2; // Background Process
		else 
			retService = 1; // Uninstall
	}
	else
	{
		BOOL bRet = QueryServiceStatus(hService, &ss);
		if(!bRet)
		{
			str.Format("[%s] Fail to query for service status !!!", serviceName); 
			message_output(str);
			retService = 0; // Error
		}
		else
		{
	
			retService = ss.dwCurrentState;
// 			switch(ss.dwCurrentState)
// 			{
// 				case SERVICE_RUNNING:
// 					retService = 3; // Service Runing
// 					break;
// 				case SERVICE_STOPPED:
// 					retService = 4; // Service Stopped
// 					break;
// 				case SERVICE_PAUSED:
// 					retService = 5; // Service Paused
// 					break;
// 				case SERVICE_START_PENDING:
// 					retService = 11; // Start Pending
// 					break;
// 				case SERVICE_STOP_PENDING:
// 					retService = 12; // Stop Pending
// 					break;
// 				case SERVICE_PAUSE_PENDING:
// 					retService = 13; // Pause Pending
// 					break;
// 				case SERVICE_CONTINUE_PENDING:
// 					retService = 14; // Continue Pending
// 					break;
// 				default:
// 					retService = 0; // Error
// 					break;
// 			}
		}
		::CloseServiceHandle(hService);
		::DeleteService(hService);
		::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);
	}
	LeaveGCS(GCS_SERVICE_STATUS);
	return retService;
}


bool ServiceInstall(LPCSTR exeFile)
{
	bool	bRet = true;
	CString	exeCommand;
//	exeCommand.Format("%s -b", exeFile); // Background Process
	exeCommand.Format("%s -i", exeFile); // Service Install

	int i = WinExec(exeCommand, 0);
	switch(i)
	{
		case 0:
			//message_output(TXT_MSG_OUTMEMORY);
			bRet = false;
			break;
		case ERROR_BAD_FORMAT:
		//	message_output(TXT_MSG_INVALID);
			bRet = false;
			break;
		case ERROR_FILE_NOT_FOUND:
		//	message_output(TXT_MSG_FILENOT);
			bRet = false;
			break;
		case ERROR_PATH_NOT_FOUND:
		//	message_output(TXT_MSG_PATHNOT);
			bRet = false;
			break;
	}
	return bRet;
}

bool ServiceRemove(LPCSTR exeFile)
{
	bool	bRet = true;
	CString	exeCommand;
	exeCommand.Format("%s -u", exeFile);

	int i = WinExec(exeCommand, 0);
	switch(i)
	{
		case 0:
		//	message_output(TXT_MSG_OUTMEMORY);
			bRet = false;
			break;
		case ERROR_BAD_FORMAT:
		//	message_output(TXT_MSG_INVALID);
			bRet = false;
			break;
		case ERROR_FILE_NOT_FOUND:
		//	message_output(TXT_MSG_FILENOT);
			bRet = false;
			break;
		case ERROR_PATH_NOT_FOUND:
		//	message_output(TXT_MSG_PATHNOT);
			bRet = false;
			break;
	}
	return bRet;
}


BOOL ServiceStart(LPCSTR serviceName)
{
	CString	str;
	BOOL  bResult = FALSE;
	DWORD dwOldCheck = 0;
	SERVICE_STATUS ss;

	SC_HANDLE hSCM = ::OpenSCManager(myComputerName,		// local machine
									 NULL,					// ServicesActive database
									 SC_MANAGER_ALL_ACCESS);// full access

	if(!hSCM)
	{
		str.Format("[%s] Service manager open fail !!!", serviceName); 
		message_output(str);
		return FALSE;
	}
	// Try to open the service
	SC_HANDLE hService = ::OpenService(hSCM, serviceName,
									   SERVICE_START|SERVICE_QUERY_STATUS);
	if(!hService) 
	{
		::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);

		str.Format("[%s] Service not Installed !!!", serviceName); 
		message_output(str);
		return FALSE;
	}
	else
	{
		bResult = QueryServiceStatus(hService, &ss);
		if(!bResult)
		{
			str.Format("[%s] Fail to query for service status !!!", serviceName); 
			message_output(str);
		}
		else
		{
			if(ss.dwCurrentState != SERVICE_RUNNING && ss.dwCurrentState != SERVICE_START_PENDING)
			{
				bResult = StartService(hService, 0, NULL);
				if(!bResult)
				{
					str.Format("[%s] Fail to start service !!!", serviceName); 
					message_output(str);
				}
			}
		}
		::CloseServiceHandle(hService);
		::DeleteService(hService);
		::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);
		return bResult;
	}
}

BOOL ServiceStop(LPCSTR serviceName)
{
	CString	str;
	BOOL  bResult = FALSE;
	DWORD dwOldCheck = 0;
	SERVICE_STATUS ss;

	SC_HANDLE hSCM = ::OpenSCManager(myComputerName,		// local machine
									 NULL,					// ServicesActive database
									 SC_MANAGER_ALL_ACCESS);// full access

	if(!hSCM)
	{
		str.Format("[%s] Service manager open fail !!!", serviceName); 
		message_output(str);
		return FALSE;
	}
	// Try to open the service
	SC_HANDLE hService = ::OpenService(hSCM, serviceName,
									   SERVICE_STOP|SERVICE_QUERY_STATUS);
	if (!hService) 
	{
		::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);
		return TRUE;
	}
	else
	{
		bResult = QueryServiceStatus(hService, &ss);
		if(!bResult)
		{
			str.Format("[%s] Fail to query for service status !!!", serviceName); 
			message_output(str);
		}
		else
		{
			if(ss.dwCurrentState == SERVICE_RUNNING)
			{
				bResult = ControlService(hService, SERVICE_CONTROL_STOP, &ss);
				if(!bResult)
				{
					str.Format("[%s] Fail to stop service !!!", serviceName); 
					message_output(str);
				}
			}
		}
		::CloseServiceHandle(hService);
		::DeleteService(hService);
		::CloseServiceHandle(hSCM);
		::DeleteService(hSCM);
		return bResult;
	}
}

// bool GetWatchDogEnableCMD(BOOL bSetServiceLogon)
// {
// 	bool bRet = false;
// 	
// 	HKEY	hKey;
// 	DWORD   dwType;
// 	char	szValue[128]; ZeroMemory(szValue, sizeof szValue);
// 	DWORD   dwSize  = sizeof(szValue);
// 	
// 	long nRet;
// 	if(bSetServiceLogon) nRet = RegOpenKey(HKEY_CURRENT_USER, _T("SOFTWARE\\UnionCommunity\\CMDProcess\\CMD_WATCHDOG"), &hKey);
// 	else  nRet = RegOpenKey(HKEY_USERS, _T(".DEFAULT\\SOFTWARE\\UnionCommunity\\CMDProcess\\CMD_WATCHDOG"), &hKey);
// 	
// 	if(nRet == ERROR_SUCCESS)
// 	{
// 		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szValue, &dwSize);
// 		RegCloseKey(hKey);
// 		if(szValue[0] == 'T') bRet = true;
// 		else bRet = false;
// 	}
// 	return bRet;
// }

bool GetWatchDogValueCMD(char *pStrTime)
{
	bool bRet = false;
	CString strRet; strRet = "";
	
	HKEY	hKey;
	DWORD   dwType;
	DWORD   dwSize  = MAX_PATH;
	char	szEnable1[128]; ZeroMemory(szEnable1, sizeof szEnable1);
	char	szEnable2[128]; ZeroMemory(szEnable2, sizeof szEnable2);
	char	szTime1[128]; ZeroMemory(szTime1, sizeof szTime1);
	char	szTime2[128]; ZeroMemory(szTime2, sizeof szTime2);
	
	long nRet;
	
// 	nRet = RegOpenKey(HKEY_CURRENT_USER, _T("SOFTWARE\\UnionCommunity\\CMDProcesss\\CMD_WATCHDOG"), &hKey);
// 	if(nRet == ERROR_SUCCESS)
// 	{		
// 		RegQueryValueEx(hKey, "WatchDog_MainFrame", NULL, &dwType, (LPBYTE)szTime1, &dwSize);
// 		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szEnable1, &dwSize);
// 		RegCloseKey(hKey);		
// 	}	

	nRet = RegOpenKey(HKEY_USERS, _T(".DEFAULT\\SOFTWARE\\UnionCommunity\\CmdProcess\\CMD_WATCHDOG"), &hKey);
	if(nRet == ERROR_SUCCESS)
	{		
		RegQueryValueEx(hKey, "WatchDog_MainFrame", NULL, &dwType, (LPBYTE)szTime2, &dwSize);
		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szEnable2, &dwSize);
		RegCloseKey(hKey);		
	}
	
	CString strVal1, strVal2;
	strVal1 = szTime1;
	strVal2 = szTime2;
	
	strVal1.Replace("-", "");
	strVal1.Replace(":", "");
	strVal1.Replace(" ", "");
	strVal2.Replace("-", "");
	strVal2.Replace(":", "");
	strVal2.Replace(" ", "");
	
	if( strcmp(strVal1, strVal2) > 0 )
	{
		strcpy(pStrTime , szTime1);
		if(szEnable1[0] == 'T') bRet = true;
	}
	else
	{
		strcpy(pStrTime , szTime2);
		if(szEnable2[0] == 'T') bRet = true;
	}
	
	return bRet;
}

bool GetWatchDogValueWORK(char *pStrTime)
{
	bool bRet = false;
	CString strRet; strRet = "";
	
	HKEY	hKey;
	DWORD   dwType;
	DWORD   dwSize  = MAX_PATH;
	char	szEnable1[128]; ZeroMemory(szEnable1, sizeof szEnable1);
	char	szEnable2[128]; ZeroMemory(szEnable2, sizeof szEnable2);
	char	szTime1[128]; ZeroMemory(szTime1, sizeof szTime1);
	char	szTime2[128]; ZeroMemory(szTime2, sizeof szTime2);
	
	long nRet;
	
// 	nRet = RegOpenKey(HKEY_CURRENT_USER, _T("SOFTWARE\\UnionCommunity\\UWorkServer\\UWORK_WATCHDOG"), &hKey);
// 	if(nRet == ERROR_SUCCESS)
// 	{		
// 		RegQueryValueEx(hKey, "WatchDog_MainFrame", NULL, &dwType, (LPBYTE)szTime1, &dwSize);
// 		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szEnable1, &dwSize);
// 		RegCloseKey(hKey);		
// 	}	
	
	nRet = RegOpenKey(HKEY_USERS, _T(".DEFAULT\\SOFTWARE\\UnionCommunity\\UWorkServer\\UWORK_WATCHDOG"), &hKey);
	if(nRet == ERROR_SUCCESS)
	{		
		RegQueryValueEx(hKey, "WatchDog_MainFrame", NULL, &dwType, (LPBYTE)szTime2, &dwSize);
		RegQueryValueEx(hKey, "WatchDog_Enable", NULL, &dwType, (LPBYTE)szEnable2, &dwSize);
		RegCloseKey(hKey);		
	}
	
	CString strVal1, strVal2;
	strVal1 = szTime1;
	strVal2 = szTime2;
	
	strVal1.Replace("-", "");
	strVal1.Replace(":", "");
	strVal1.Replace(" ", "");
	strVal2.Replace("-", "");
	strVal2.Replace(":", "");
	strVal2.Replace(" ", "");
	
	if( strcmp(strVal1, strVal2) > 0 )
	{
		strcpy(pStrTime , szTime1);
		if(szEnable1[0] == 'T') bRet = true;
	}
	else
	{
		strcpy(pStrTime , szTime2);
		if(szEnable2[0] == 'T') bRet = true;
	}
	
	return bRet;
}

CString GetLastErrorCode()
{
	CString str;
	DWORD err = GetLastError();
	str.Format("%d", err);
	return str;
}

void ErrorProcess(BYTE type, LPCSTR code)
{
	CString	str;
	str.Format("(0x%02X) [%s]", type, code);
	message_output(str);
	return;
}


// 0:체크없음 기타:초단위 체크
void WatchDog_Enable(bool fEnable)
{
	if(fEnable) // 사용함
	{
		theApp.WriteProfileString("SCM_WATCHDOG", "WatchDog_Enable", "T");
	}
	else // 사용안함
	{
		theApp.WriteProfileString("SCM_WATCHDOG", "WatchDog_Enable", "F");
	}
}

void WatchDog_Check()
{
	SYSTEMTIME	st;
	GetLocalTime(&st);
	
	CString str;
	str.Format("%04d-%02d-%02d %02d:%02d:%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	
	theApp.WriteProfileString("SCM_WATCHDOG", "WatchDog_MainFrame", str);
}


BYTE GetHeaderCheckSum(BYTE* pHeader)
{
	BYTE CheckSum = 0;
	
	for(int i = 0; i < sizeof(PACKET_HEADER)-2; i ++)
		CheckSum += pHeader[i];
	
	return CheckSum;
}

BYTE GetExtraCheckSum(BYTE* pExtraData, int nLength)
{
	BYTE CheckSum = 0;
	
	for(int i = 0; i < nLength; i ++)
		CheckSum += pExtraData[i];
	
	return CheckSum;
}

void InitializeGCS(long idx, LPCSTR strName)
{
	InitializeCriticalSection(&theApp.m_cs);
}

void DeleteGCS(long idx)
{
	DeleteCriticalSection(&theApp.m_cs);	
}

void EnterGCS(long idx, LPCSTR strEnter)
{
	EnterCriticalSection(&theApp.m_cs);
}

void LeaveGCS(long idx)
{
	LeaveCriticalSection(&theApp.m_cs);
}

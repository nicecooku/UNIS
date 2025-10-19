///////////////////////////////////////////////////////////////////////////////
// Util.h
#ifndef _UTIL_H_
#define _UTIL_H_

CString GetStatusString(BYTE type, long tmCount);
bool GetWatchDogEnableUNIS(bool bSetServiceLogon);
CString GetWatchDogValueUNIS(bool bSetServiceLogon);
bool GetWatchDogEnableUDB(bool bSetServiceLogon);
CString GetWatchDogValueUDB(bool bSetServiceLogon);

void message_output(LPCSTR msg, int value);
void message_output(int value, LPCSTR msg);
void message_output(int value1, LPCSTR msg, int value2);
void message_output(LPCSTR msg);

BOOL InitW32(void);
BOOL FindBackgroundProcess(LPCSTR strProcName);
bool RemoveProcess(HWND hWnd, LPCSTR strProcClass);
bool ServerControlOn95(DWORD dwAction);
BYTE GetServiceStatus(LPCSTR serviceName);
bool ServiceInstall(LPCSTR exeFile);
bool ServiceRemove(LPCSTR exeFile);
BOOL ServiceStart(LPCSTR serviceName);
BOOL ServiceStop(LPCSTR serviceName);
#endif
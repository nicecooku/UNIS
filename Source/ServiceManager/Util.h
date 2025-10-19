///////////////////////////////////////////////////////////////////////////////
// Util.h
#ifndef _UTIL_H_
#define _UTIL_H_

CString GetStatusString(BYTE type, long tmCount);
//bool GetWatchDogEnableUNIS(BOOL bSetServiceLogon);
bool GetWatchDogValueUNIS(char *pStrTime);
//bool GetWatchDogEnableUDB(BOOL bSetServiceLogon);
bool GetWatchDogValueUDB(char *pStrTime);
//bool GetWatchDogEnableCMD(BOOL bSetServiceLogon);
bool GetWatchDogValueCMD(char *pStrTime);

bool GetWatchDogValueWORK(char *pStrTime);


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

CString GetLastErrorCode();
void ErrorProcess(BYTE type, LPCSTR code);
void WatchDog_Enable(bool fEnable);
void WatchDog_Check();

BYTE GetHeaderCheckSum(BYTE* pHeader);
BYTE GetExtraCheckSum(BYTE* pExtraData, int nLength);


void InitializeGCS(long idx, LPCSTR strName);
void DeleteGCS(long idx);
void EnterGCS(long idx, LPCSTR strEnter="");
void LeaveGCS(long idx);

#endif
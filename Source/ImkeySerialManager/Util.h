#ifndef UTIL_H_HEADER
#define UTIL_H_HEADER
 
#include "MainFrame.h"
#include "../../inc/CommonDefine.h"

// inline Function 구현
inline CString Val2Str(long val, BYTE cipher)
{
	char fmt[10];
	sprintf(fmt, "%%0%dd", cipher);
	CString str;
	str.Format(fmt, val);
	return str;
};

long EncrytoString(char* pDest, LPCSTR pSour);
long DecrytoString(char* pDest, LPCSTR pSour);

void display_status( char *str, int len );
void message_output(long tid, LPCSTR msg, long val);
void message_output(long tid, LPCSTR msg, long val1, long val2);
void message_output(long tid, LPCSTR msg);
void message_output(LPCSTR msg, long val);
void message_output(LPCSTR msg, long val1, LPCSTR str1);
void message_output(LPCSTR msg, long val1, LPCSTR str1, LPCSTR str2);
void message_output(LPCSTR msg, long val1, long val2);
void message_output(LPCSTR msg, long val1, long val2, long val3);
void message_output(LPCSTR msg, LPCSTR str);
void message_output(LPCSTR msg, LPCSTR str1, LPCSTR str2);
void message_output(LPCSTR msg, LPCSTR str1, LPCSTR str2, LPCSTR str3);
void message_output(LPCSTR msg, LPCSTR str1, long val1);
void message_output(LPCSTR msg, LPCSTR str1, long val1, long val2);
void message_output(LPCSTR msg, LPCSTR str1, LPCSTR str2, long val1, long val2);
void message_output(LPCSTR msg);
void message_thread(LPCSTR oneLine, long lenLine);
void message_write(LPCSTR msg);
void message_output_peoplecount(CString strLine);

inline CString Val2Str(long val, BYTE cipher);
void	SaveTroubleshootLog(int TerminalID, BYTE* pData, int nDataLen);
void	SaveDebuggingLog(char* pszTerminalID, BYTE* pExtraData, int nExtraDataLen, int nCurrentIndex, int nTotalBlock);
bool	GetTimeInByteData(BYTE *data, int length, int id, int idSize, BYTE* retTime);
bool	FindIdInByteData(BYTE *data, int length, int id, int idSize);
BYTE	CharToByte(BYTE chr);
DWORD	StrToVal(BYTE *str, BYTE length, BYTE base);
BOOL	GetProgramDirectory(char *pszPath);
BYTE	GetHeaderCheckSum(BYTE* pHeader);
BYTE	GetExtraCheckSum(BYTE* pExtraData, int nLength);
void	GetUserPropertyFromAuthType(long AuthType, USER_PROPERTY* UserProperty);
void	CreateDirectoryWithFullPath(CString strfullPath);
long	ChangeCodeErrorToResult(long Error);
long	ChangeCodeResultToError(long Result);
void	ChangeErrorCodeLongToChar(long ErrorCode, BYTE* pErrorCode);
UINT	GetDiffTerminalState(TERMINAL_STATE ts0, TERMINAL_STATE ts1);
UINT	GetDiffACUState(ACU_STATE as0, ACU_STATE as1);
void	MakeTimeInfo(BYTE * pBuf);
void	MakeTimeInfo(BYTE * pBuf, TIME_ZONE_INFORMATION* tzi);


//BYTE ConvertAuthTypePropertyToValue(USER_PROPERTY uf);



void GetExportDatabaseInfo(CString strIniPath);
int FindExportDatabaseIndexWithSiteName(CString strSiteName);
CUDBClient* FindExportDatabaseObjectWithSiteName(CString strSiteName);

void Conv1To2(BYTE ch, BYTE *Temp);
BOOL HexToStr(BYTE *target, BYTE *source, BYTE length);
WORD StrToHex(BYTE *sour, BYTE *dest, int sLen);
bool ValToHex(long val, BYTE *dest, BYTE len);

void ConvertDateLimit(BYTE* pDate, BYTE* pDateLimit);

bool IsErrorCode(BYTE* pErrorCode, long ErrorCode);
CString GetDiffDate(LPCSTR sDate, int diff);
void GetDiffDate(char *dDate, LPCSTR sDate, int diff);
double GetDiffSeconds(LPCSTR strTM2, LPCSTR strTM1); // tm2 - tm1 ==> Seconds

void WatchDog_Enable(bool fEnable);
void WatchDog_Check();

void InitializeGCS(long idx, LPCSTR strName);
void DeleteGCS(long idx);
void EnterGCS(long idx, LPCSTR strEnter="");
void LeaveGCS(long idx);
void CheckGCS(LPCSTR strThread);


CString GetLastErrorCode();
void ErrorProcess(BYTE type, LPCSTR code);


// 3일짜리 분값을 전날00:00기준으로 날짜시각처리(-00:00에서 +23:59까지)
CString ConvDHHMMfromMinute(long tm);
bool ConvDHHMMfromMinute(char *str, long tm);

__int64 GetFolderSize(CString strPath);	//ex) C:\\test\\*.*
BOOL SafeTerminateProcess(HANDLE hProcess, UINT uExitCode);

BOOL FindProcess(LPSTR pProcessName);



#endif
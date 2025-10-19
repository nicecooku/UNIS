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
void UploadData_write(PK_LOG_DATA_30 *plog);		//임시

#ifdef _PEOPLE_COUNT
void message_output_peoplecount(CString strLine);
#endif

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
BOOL IsPermission(MATCH_INFO * pmi, USER_DATA * pudi, BYTE btype);
BOOL IsValidAuthType(MATCH_INFO * pmi);
BOOL IsLastAuthentication(MATCH_INFO * pmi, bool bNotFace = true);
char ConvertPropertyToChar(USER_PROPERTY Property);

//BYTE ConvertAuthTypePropertyToValue(USER_PROPERTY uf);

// AuthType 변환 API
void ConvertAuthTypeToUserProperty(long AuthType, USER_PROPERTY* Property);
BYTE ConvertUserPropertyToAuthValue(USER_PROPERTY Property);
void GetUserPropertyFromAuthTypeEx(PK_USER_INFO* pUserInfo);
BYTE ConvertAuthPropertyToAuthValue(AUTH_PROPERTY Property);
void ConvertAuthTypeToAuthProperty(long AuthType, AUTH_PROPERTY* Property);


void GetExportDatabaseInfo(CString strIniPath);
int FindExportDatabaseIndexWithSiteName(CString strSiteName);
CUDBClient* FindExportDatabaseObjectWithSiteName(CString strSiteName);
void Conv1To2(BYTE ch, BYTE *Temp);
BOOL HexToStr(BYTE *target, BYTE *source, BYTE length);
WORD StrToHex(BYTE *sour, BYTE *dest, int sLen);
bool ValToHex(long val, BYTE *dest, BYTE len);

#ifdef _PEOPLE_COUNT
// People Count
long GetPeopleCountOfHourWithZone(CString strBranchCode, long ZoneID, char* pszDate, long Hour, long * pCount);
long GetPeopleCountOfToday(CString strBranchCode, char* pszDate, long OpenTime, long CloseTime);
void DBGetWorkingTime(CString strBranchCode, long DayOfWeek, long* OpenTime, long* CloseTime);
#endif

void ConvertDateLimit(BYTE* pDate, BYTE* pDateLimit);

// Shift Access Group releated
BOOL CheckAccessGroupShift(SYSTEMTIME* st, char* pBefore, char* pAfter);

// 사진 이미지 얻기
long GetPictureImage(BYTE *pBuff, LPCSTR sDate, LPCSTR sTime, long tid, long uid);

// AuthType의 Value 값을 구조체로 변경한다.
void ConvertAuthTypeValueToProperty(long AuthType, USER_PROPERTY* Property);
void GetUserPropertyFromAuthTypeEx(PK_USER_INFO* pUserInfo);


BOOL IsAdmin(long TerminalID, long UserID);
bool IsAdminUser(long tid, long uid, bool *pAdminFlag);
bool CheckValidAccess(long tid, long uid, LPCSTR accessGroup, long *pDownFlag);
bool MakeUserInfo(USER_DATA *pUserData, PK_USER_INFO* pUserInfo);
int MakeExtraData(CMainFrame& rMain, long UserID, BYTE* pExtraData);
int MakeFaceData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pExtraData);
bool CheckValidUser(long uid, LPCSTR accessGroup, long tid);
bool IsErrorCode(BYTE* pErrorCode, long ErrorCode);
CString GetDiffDate(LPCSTR sDate, int diff);
void GetDiffDate(char *dDate, LPCSTR sDate, int diff);
double GetDiffSeconds(LPCSTR strTM2, LPCSTR strTM1); // tm2 - tm1 ==> Seconds

void WatchDog_Enable(bool fEnable);
void WatchDog_Check();
void BroadcastClientModify(CMainFrame& rMain, long jobClass, long jobType, long id, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2, long ClientID=0);
void BroadcastClientModify(CMainFrame& rMain, long jobClass, long jobType, LPCSTR strCode, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2);
void BroadcastClientModify(CMainFrame& rMain, long jobClass, long jobType, long id, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2, BYTE* pExtraData, int ExtraLen);

void InitializeGCS(long idx, LPCSTR strName);
void DeleteGCS(long idx);
void EnterGCS(long idx, LPCSTR strEnter="");
void LeaveGCS(long idx);
void CheckGCS(LPCSTR strThread);
BOOL CheckACUMailAuthority(int logClass);

bool IsOverBlockingTime(long uid, TIME_INFO ti);



long GetUserCountAfterDate(LPCSTR strDate);
int ParsingACUAlarmString(LPCSTR pszEvent, ALARM_DATA* pData);
int GetACUAlarmLogClass(int EventCode);

// 3일짜리 분값을 전날00:00기준으로 날짜시각처리(-00:00에서 +23:59까지)
CString ConvDHHMMfromMinute(long tm);
bool ConvDHHMMfromMinute(char *str, long tm);

__int64 GetFolderSize(CString strPath);	//ex) C:\\test\\*.*
BOOL SafeTerminateProcess(HANDLE hProcess, UINT uExitCode);

BOOL FindProcess(LPSTR pProcessName);

DWORD AddFIRToFastSearchEngine(
                 UCBioAPI_HANDLE                    hHandle, 
                 const UCBioAPI_INPUT_FIR_PTR       pInputFIR,
                 UCBioAPI_UINT32                    nUserID,
                 UCBioAPI_FASTSEARCH_SAMPLE_INFO_PTR pSampleInfo);


#if 1	//인증방식 확장
	void ConvertTimeZoneAuthTypeExToAuthProperty(long nAuthValue, AUTH_PROPERTY *pAuthProperty);
	BYTE ConvertUserPropertyExToAuthValue(USER_PROPERTY_EX PropertyEx);
#endif //_~인증방식 확장

BOOL ProcessExtraData(BYTE* pExtraData, int ExtraDataLen, long nUid = -1, BYTE cmd = 0x2A);	//hwang: UID  추가

//황덕하 : 20160518  => 타임존의 마지막 인증수단 여부 체크
BOOL IsLastAuthenticationOfTimeZone(AUTH_PROPERTY *pAuthProperty, MATCH_INFO * pmi);

//황덕하 20160527: 단말기별 지원하는 인증수단
unsigned short GetTerminalAuth(char *pFirmware);

// 인증방식 변환 함수들
int GetAuthTypeExFromUserProperty(long nAuthValue);
int GetAuthTypeExFromUserProperty2(long nAuthValue);

void ConvertTimeInfo(char* pszTime, BYTE* pTarget);
void ConvertHoliday(char* pszDate, BYTE* pTarget);

#endif
#ifndef _UTIL_H_
#define _UTIL_H_

long EncrytoString(char* pDest, LPCSTR pSour);
long DecrytoString(char* pDest, LPCSTR pSour);

void message_display(LPCSTR msg, long val1);
void message_display(LPCSTR msg, long val1, long val2);
void message_display(LPCSTR msg);
void message_output(LPCSTR msg, long val);
void message_output(LPCSTR msg);
void SetMasterInfomation();
UCBioAPI_RETURN WINAPI MyEnrollCallbackFunction(UCBioAPI_ENROLL_CALLBACK_PARAM_PTR_0 pEnrollParam0, UCBioAPI_VOID_PTR pUserParam);
void CreateDirectoryWithFullPath(CString strfullPath);
bool SetBioBSPInfo();
void BSPErrorMsg(LPCTSTR szMsg, UCBioAPI_RETURN err);
CString GetFingerName(long fingerID);
bool IsRightId(LPCSTR sID);
bool IsRightCode(LPCSTR code, int len = 0);

bool GetIdNameToList(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh="", BYTE idCipher=0, bool bReset = true);
bool GetIdNameToCombo(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh, BYTE idCipher, bool bReset);
bool GetCodeNameToList(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh="", bool bReset = true);
bool GetCodeNameToCombo(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh="", bool bReset = true);
bool GetCodeNameToComboWithNoneDefine(CWnd *pWnd, CUDBClient &udb, LPCSTR tName, LPCSTR wh="", bool bReset = true);
BYTE GetHeaderCheckSum(BYTE* pHeader);
BYTE GetExtraCheckSum(BYTE* pExtraData, int nLength);
void ConvertDateLimit(BYTE* pszDate, BYTE* pTarget);
void ConvertTimeInfo(char* pszTime, BYTE* pTarget);
BOOL GetProgramDirectory(char * pszDir);


UINT GetDiffTerminalState(TERMINAL_STATE ts0, TERMINAL_STATE ts1);
long GetBlankValue(LPCSTR strTable, LPCSTR strField, long maxValue, long startValue);
void SetBitMaskValue(BYTE* pBitMask, long idx, bool bValue);
bool GetBitMaskValue(BYTE* pBitMask, long idx);
void message_processlog(char* msg);

bool BroadcastClientModify(long jobClass, long jobType, long jobDest, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2/*BOOL ChangeFinger, BOOL ChangeRFID*/);
bool BroadcastClientModify(long jobClass, long jobType, LPCSTR jobDest, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2/*BOOL ChangeFinger, BOOL ChangeRFID*/);
bool SavePrinterDevmode(short PaperSize, short Orientation, LPCSTR sKeyName);
bool LoadPrinterDevmode(short *pPaperSize, short *pOrientation, LPCSTR sKeyName);
bool SaveListColumnWidth(CListCtrl &m_lclist, LPCSTR sKeyName);
bool LoadListColumnWidth(CListCtrl &m_lclist, LPCSTR sKeyName);
bool IsValidPicture(BYTE* pPictureData, long PictureLen);


bool GetAreaTimes(BOOL fCheck, long& tm1, long &tm2, CWnd *pCtrl1, CWnd *pCtrl2, long tmMin, long tmMax, LPCSTR sTimeName);
bool GetClockTime(BOOL fCheck, long& tm, CWnd *pCtrl, long tmMin, long tmMax, LPCSTR sTimeName);

void SaveBMPFile(HBITMAP hBitmap, char* pszPath); //DDB2DIB
int GetCodeSize(LPCSTR sCodeName);

long ConvtoDHHMM(CString str);
long ConvtoDHHMM(char *str);
bool ConvfromDHHMM(CString& str, long tm);
bool ConvfromDHHMM(char *str, long tm);

// AuthType 변환 API
void ConvertAuthTypeToUserProperty(long AuthType, USER_PROPERTY* Property);
BYTE ConvertUserPropertyToAuthValue(USER_PROPERTY Property);
void GetUserPropertyFromAuthTypeEx(PK_USER_INFO* pUserInfo);

BYTE ConvertAuthPropertyToAuthValue(AUTH_PROPERTY Property);
void ConvertAuthTypeToAuthProperty(long AuthType, AUTH_PROPERTY* Property);

bool DeleteAutoDownCommand(UINT Target, long id);
bool InsertAutoDownList(UINT Target, UINT Process, long id, LPCSTR AccessGroup, LPCSTR OffceCode, bool bForce = false);

void GFSleep(DWORD dwWait);
char* GetToken(char *pSour, char *pSeps, char *pDest, long sizeDest);

bool InsertDownloadInfo(CUDBClient& udb, LPCSTR strCenter, LPCSTR strBranch, long jobClass, long jobProc, long uid);

long GetTimeUnitValueFromString(LPCSTR strTimeUnit);
CString GetTimeUnitStringFromValue(long valTimeUnit);

int ParsingACUAlarmString(LPCSTR pszData, ALARM_DATA* pData);

bool CheckStringLength(CWnd *pWnd, int pSize);
bool CheckCodeAndName(CWnd *pWndCode, int pCodeSize, CWnd *pWndName, int pNameSize);

bool ReadCardNumber(CString& strCardNumber);

void RemoveAllFolderNFile(CString strDir);

//인증방식 확장
int GetUserPropertyFromAuthTypeEx2(long nAuthValue);
void GetPropertyFromTimeZoneAuthValue(long nAuthValue, AUTH_PROPERTY *pAuthProperty);
int ConvertAuthValueToAuthTypeEx(long nAuthValue);

CString GetAuthTypeFromAuthValue(long nAuthValue);

//모바일키 에러코드
CString GetMkeyErrorCode(long err);

#endif // !defined(_UTIL_H_)
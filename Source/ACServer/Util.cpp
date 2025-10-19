#include "stdafx.h"
#include "ACServer.h"
#include "Predefine.h"
#include "Util.h"
#include "User.h"
#include "AccessCtrl.h"
#include "ClientSocketPool.h"

#include "../../Inc/PeopleCountDefine.h"
#include "../../inc/CommonDefine.h"
#include "../../Inc/WSEAPI.h"
#include "../Common/UCSocketClient/UCSocketClientType.h"

#include <tlhelp32.h>   // Toolhelp 32
// Win95 functions
typedef BOOL (WINAPI *PROCESSWALK)(
    HANDLE hSnapshot,    
    LPPROCESSENTRY32 lppe
);
 
typedef HANDLE (WINAPI *CREATESNAPSHOT)(
    DWORD dwFlags, 
    DWORD th32ProcessID
); 

extern char				g_szInstallPath[MAX_PATH+1];
extern CPtrList			g_lstMsgOut;
extern HANDLE			g_hEventMsgOut;
extern CMainFrame*		g_MainFrame;
//extern System_Config	sc;

long EncrytoString(char* pDest, LPCSTR pSour)
{
	char	sTemp[1024] = {0,};
	strcpy(sTemp, pSour);

	long len = strlen(pSour);
	long nBlock = len / 16; if(len % 16 > 0) nBlock ++;
	for(int i=0; i < nBlock; i++)
	{
		SeedEncrypt((BYTE*)&sTemp[i*16], theApp.pdwRoundKey);
	}
	len = nBlock * 16;

	HexToStr((BYTE*)pDest, (BYTE*)sTemp, len);
	len = len * 2;

	pDest[len] = 0x00; // ADD NTS
	
	return len;
}

long DecrytoString(char* pDest, LPCSTR pSour)
{
	BYTE sTemp[1024] = {0,};
	
	long len = StrToHex((BYTE*)pSour, (BYTE*)sTemp, strlen(pSour));

	long nBlock = len / 16; if(len % 16 > 0) nBlock ++;

	for(int i=0; i < nBlock; i++)
	{
		SeedDecrypt((BYTE*)&sTemp[i*16], theApp.pdwRoundKey);
	}
	
	strcpy(pDest, (char*)sTemp);
	len = strlen(pDest);
	return len;
}

void display_status( char *str, int len )
{
#ifdef _DEBUG
	HDC   hdc;
	static  int i=70;
	char  buffer[1024];
	
	memset( buffer, 0, sizeof(buffer) );
	
	wsprintf( buffer, "%s-%d", str, len );
	hdc = GetDC(NULL);
	
	TextOut(hdc, 20, i, buffer, strlen(buffer));
	
	i += 20;
	
	if (i > 800)
		i = 0;
	
	ReleaseDC(NULL, hdc);
#endif
	
}

void message_output(long tid, LPCSTR msg, long val)
{
	CString strLine;
	strLine.Format("[TID:%08d] %s (%d)", tid, msg, val);
	message_output(strLine);
}

void message_output(long tid, LPCSTR msg, long val1, long val2)
{
	CString strLine;
	strLine.Format("[TID:%08d] %s (%d, %d)", tid, msg, val1, val2);
	message_output(strLine);
}

void message_output(long tid, LPCSTR msg)
{
	CString strLine;
	strLine.Format("[TID:%08d] %s", tid, msg);
	message_output(strLine);
}

void message_output(LPCSTR msg, long val)
{
	CString strLine;
	strLine.Format("%s (%d)", msg, val);
	message_output(strLine);
}

void message_output(LPCSTR msg, long val1, LPCSTR str1)
{
	CString strLine;
	strLine.Format("%s (%d, %s)", msg, val1, str1);
	message_output(strLine);
}

void message_output(LPCSTR msg, long val1, LPCSTR str1, LPCSTR str2)
{
	CString strLine;
	strLine.Format("%s [%d](%s, %s)", msg, val1, str1, str2);
	message_output(strLine);
}

void message_output(LPCSTR msg, long val1, long val2)
{
	CString strLine;
	strLine.Format("%s (%d, %d)", msg, val1, val2);
	message_output(strLine);
}

void message_output(LPCSTR msg, long val1, long val2, long val3)
{
	CString strLine;
	strLine.Format("%s (%d, %d, %d)", msg, val1, val2, val3);
	message_output(strLine);
}

void message_output(LPCSTR msg, LPCSTR str)
{
	CString strLine;
	strLine.Format("%s (%s)", msg, str);
	message_output(strLine);
}

void message_output(LPCSTR msg, LPCSTR str1, LPCSTR str2)
{
	CString strLine;
	strLine.Format("%s (%s, %s)", msg, str1, str2);
	message_output(strLine);
}

void message_output(LPCSTR msg, LPCSTR str1, LPCSTR str2, LPCSTR str3)
{
	CString strLine;
	strLine.Format("%s (%s, %s, %s)", msg, str1, str2, str3);
	message_output(strLine);
}

void message_output(LPCSTR msg, LPCSTR str1, long val1)
{
	CString strLine;
	strLine.Format("%s (%s, %d)", msg, str1, val1);
	message_output(strLine);
}

void message_output(LPCSTR msg, LPCSTR str1, long val1, long val2)
{
	CString strLine;
	strLine.Format("%s (%s, %d, %d)", msg, str1, val1, val2);
	message_output(strLine);
}

void message_output(LPCSTR msg, LPCSTR str1, LPCSTR str2, long val1, long val2)
{
	CString strLine;
	strLine.Format("%s (%s, %s, %d, %d)", msg, str1, str2, val1, val2);
	message_output(strLine);
}

void message_output(LPCSTR msg)
{
	SYSTEMTIME st;
	GetLocalTime(&st);

	char oneLine[4096];
	long lenLine = sprintf(oneLine, "%04d-%02d-%02d %02d:%02d:%02d.%03d %.4000s\r\n", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, st.wMilliseconds, msg);
	message_thread(oneLine, lenLine);
}
// 일단 메세지 출력 List에 출력할 내용 등록함 ==> Thread에서 하나씩 출력하고 리스트에서 삭제함.
void message_thread(LPCSTR oneLine, long lenLine)
{
	char *pBuff = (char*)malloc(lenLine + 1);
	if(pBuff)
	{
		strcpy(pBuff, oneLine);
		
		EnterGCS(GCS_MSGOUT);
		g_lstMsgOut.AddTail(pBuff);
		LeaveGCS(GCS_MSGOUT);
		SetEvent(g_hEventMsgOut);
	}
	else
	{
		message_write("Fail Memory allocation for thread message.!!!");
	}
}

void UploadData_write(PK_LOG_DATA_30 *plog)
{
	CString strDir;
	strDir.Format("C:\\Terminal_Upload.txt");

	char sline[4096];
	long len = sprintf(sline, "%04d%02d%02d %02d%02d%02d %s\r\n", plog->TimeInfo.year, plog->TimeInfo.mon, plog->TimeInfo.day, plog->TimeInfo.hour, plog->TimeInfo.min, plog->TimeInfo.sec, plog->RFID);

	FILE *		fplog;
	if ((fplog = fopen(strDir, "a+b")) == NULL) return;
	fwrite(sline, len, 1, fplog);
	fclose(fplog);
}

// 직접 파일에 메지지 출력함.(Thead를 거치지 않고 직접 File에 Write함. 가능하면 message_output펑션 사용권함)
void message_write(LPCSTR msg)
{
	SYSTEMTIME st;
	GetLocalTime(&st);
	char		sline[4096];
	long len = sprintf(sline, "%04d-%02d-%02d %02d:%02d:%02d %s\r\n", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, msg);

	CString strDir;
	if(strlen(g_szInstallPath) > 0)
	{
		strDir.Format("%sLog\\UNIS_Server_Log_%.10s.txt", g_szInstallPath, sline);
	}
	else
	{
		strDir.Format("C:\\UNIS_Server_Log_%.10s.txt", sline);
	}

#ifdef _DEBUG
	OutputDebugString(sline);
#else
	FILE *		fplog;
	if((fplog = fopen( strDir, "a+b")) == NULL ) return;
	fwrite(sline, len, 1, fplog);
	fclose( fplog );
#endif
}

#ifdef _PEOPLE_COUNT
void message_output_peoplecount(CString strLine)
{
	CTime Date = CTime::GetCurrentTime();

	CString strDir;
	strDir.Format("%sLog\\PeopleCount_%04d-%02d.txt", g_szInstallPath, Date.GetYear(), Date.GetMonth());

	FILE *		fplog;
	if((fplog = fopen( strDir, "a+b")) == NULL )
	{
		return;
	}

	CString strTime;
	strTime.Format("%04d-%02d-%02d %02d:%02d:%02d ", Date.GetYear(), Date.GetMonth(), Date.GetDay(),
		Date.GetHour(), Date.GetMinute(), Date.GetSecond());

	fwrite(strTime, strTime.GetLength(), 1, fplog);
	fwrite(strLine, strLine.GetLength(), 1, fplog);
	fclose( fplog );
}
#endif

void message_write_ibox(long TerminalID, LPCSTR msg)
{
	SYSTEMTIME st;
	GetLocalTime(&st);
	char		sline[4096];
	long len = sprintf(sline, "%s\r\n", msg);

	CString strDir;
	if(strlen(g_szInstallPath) > 0)
	{
		strDir.Format("%sLog\\IBox_Log_%08d_%04d%02d%02d.txt", g_szInstallPath, TerminalID, st.wYear, st.wMonth, st.wDay);
	}
	else
	{
		strDir.Format("C:\\IBox_Log_%08d_%04d%02d%02d.txt", g_szInstallPath, TerminalID, st.wYear, st.wMonth, st.wDay);
	}

	FILE *		fplog;
	if((fplog = fopen( strDir, "a+b")) == NULL ) return;
	fwrite(sline, len, 1, fplog);
	fclose( fplog );
}

void message_write_iboxs(long TerminalID, LPCSTR msg)
{
	SYSTEMTIME st;
	GetLocalTime(&st);
	char		sline[4096];
	long len = sprintf(sline, "[%08d]%s\r\n", TerminalID, msg);

	CString strDir;
	if(strlen(g_szInstallPath) > 0)
	{
		strDir.Format("%sLog\\IBox_Log_%04d%02d%02d.txt", g_szInstallPath, st.wYear, st.wMonth, st.wDay);
	}
	else
	{
		strDir.Format("C:\\IBox_Log_%04d%02d%02d.txt", g_szInstallPath, st.wYear, st.wMonth, st.wDay);
	}

	FILE *		fplog;
	if((fplog = fopen( strDir, "a+b")) == NULL ) return;
	fwrite(sline, len, 1, fplog);
	fclose( fplog );
}

void SaveTroubleshootLog(int TerminalID, BYTE* pData, int nDataLen)
{
	//SYSTEMTIME st;
	//GetLocalTime(&st);
	CTime Time = CTime::GetCurrentTime();

	CString strDir;
	strDir.Format("%sLog\\UNIS_Troubleshooting_%04d-%02d-%02d.txt", g_szInstallPath, Time.GetYear(), Time.GetMonth(), Time.GetDay());
      
	char		sline[1024];
	FILE *		fplog;

	if((fplog = fopen( strDir, "a+b")) == NULL )
	{
		return;
	}

	
	memset( sline, 0, sizeof(sline) );
	wsprintf(sline, "+++++[TID:%d]%04d/%02d/%02d %02d:%02d:%02d+++++\r\n", TerminalID, Time.GetYear(), Time.GetMonth(), Time.GetDay(), Time.GetHour(), Time.GetMinute(), Time.GetSecond());
	fwrite(sline, strlen(sline), 1, fplog);
	fwrite(pData, nDataLen, 1, fplog);
	fwrite("\r\n\r\n\r\n", strlen("\r\n\r\n\r\n"), 1, fplog);
	fclose( fplog );
}

FILE *		DebugLog;

void SaveDebuggingLog(char* pszTerminalID, BYTE* pExtraData, int nExtraDataLen, int nCurrentIndex, int nTotalBlock)
{
	char szFileName[65]={0,};
	memcpy(szFileName, pExtraData, 64);
	long nDataLength;
	memcpy(&nDataLength, &pExtraData[64], 4);
	BYTE* pData = (BYTE*)&pExtraData[68];

	if(nCurrentIndex == 0)
	{
		if(DebugLog) 
		{
			fclose(DebugLog);
			DebugLog = NULL;
		}
		CTime Time = CTime::GetCurrentTime();
		CString strDir;
		strDir.Format("%sLog\\%s_%04d-%02d-%02d %02d%02d%02d_%s", g_szInstallPath, pszTerminalID, Time.GetYear(), Time.GetMonth(), Time.GetDay(), Time.GetHour(), Time.GetMinute(), Time.GetSecond(), szFileName);
		if((DebugLog = fopen( strDir, "a+b")) == NULL )
		{
			return;
		}
	}

	if(DebugLog)
	{
		fwrite(pData, nDataLength, 1, DebugLog);
		ftell(DebugLog);
	}

	/*
	int nBlock = nDataLength / 1024;
	for(int i = 0; i < nBlock; i ++)
		fwrite(&pData[i*1024], nDataLength, 1, fplog);
	if(nDataLength % 1024)
		fwrite(&pData[nBlock*1024], nDataLength-nBlock*1024, 1, fplog);
	*/
	//fwrite("\r\n", strlen("\r\n"), 1, fplog);

	if(nCurrentIndex == nTotalBlock-1)
	{
		fclose(DebugLog);
		DebugLog = NULL;
	}
	
}

bool GetTimeInByteData(BYTE *data, int length, int id, int idSize, BYTE* retTime)
{
	int val = 0;
	int idx = 0;
	int	count = 0;
	
	if(length < 4) return(false);
	idx = 0;
	memcpy(&count, &data[idx], 4); // 4Byte Count
	idx += 4;
	for(int i=0; i<count;i++)
	{
		val = 0;
		memcpy(&val, &data[idx], idSize);
		idx += idSize;
		if(val == id)
		{
			memcpy(retTime, &data[idx], 4); // Time Copy
			return(true);
		}
		idx += 4;
	}
	return(false);
}

bool FindIdInByteData(BYTE *data, int length, int id, int idSize)
{
	int val = 0;
	int idx = 0;
	int	count = 0;
	
	if(length < 4) return(false);
	idx = 0;
	memcpy(&count, &data[idx], 4); // 4Byte Count
	idx += 4;
	for(int i=0; i<count;i++)
	{
		val = 0;
		memcpy(&val, &data[idx], idSize);
		if(val == id) return true;
		idx += idSize;
	}
	return false;
}

BYTE CharToByte(BYTE chr)
{
    BYTE    retVal;
    
    if(chr >= '0' && chr <= '9') retVal = chr - '0';
    else if(chr >= 'a' && chr <= 'f') retVal = chr - 'a' + 10;
    else if(chr >= 'A' && chr <= 'F') retVal = chr - 'A' + 10;
    else retVal = 0;
    return (retVal);
}

DWORD StrToVal(BYTE *str, BYTE length, BYTE base)
{
    DWORD   value, inc;
    BYTE    i, j, temp;
    
    value = 0;
    for(i=0; i<length; i++)
    {                        
        temp = CharToByte(str[length - i - 1]);
        inc = 1;
        for(j=0;j<i;j++)
        {
            inc = inc * base;
        }
        value = value + temp * inc ;
    }                       
    return (value);
}


BOOL GetProgramDirectory(char * pszDir)
{
	HKEY	hKey;
	DWORD   dwType;
	DWORD   dwSize  = MAX_PATH;
	char	szPath[MAX_PATH+1]; memset(szPath, 0, sizeof szPath);

	if(RegOpenKey(HKEY_LOCAL_MACHINE, _T("SOFTWARE\\UNIS"), &hKey) == ERROR_SUCCESS)
	{
		RegQueryValueEx(hKey, "PATH", NULL, &dwType, (LPBYTE)szPath, &dwSize);
		RegCloseKey(hKey);
		if(szPath[strlen(szPath)-1] != '\\') strcat(szPath, "\\"); // v.1.4.4 이상에서 수정됨
		memcpy(pszDir, szPath, MAX_PATH);
		sprintf(g_szInstallPath, "%s", szPath);
		return TRUE;
	}
	return FALSE;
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


void GetUserPropertyFromAuthType(long AuthType, USER_PROPERTY* pUserProperty)
{
	memset(pUserProperty, 0, sizeof(USER_PROPERTY));

	switch(AuthType)
	{
		case 0: // FP = 1
			pUserProperty->finger = 1;
			break;
		case 1: // FP_Card= 2
			pUserProperty->fpcard = 1;
			break;
		case 2: // PW = 4
			pUserProperty->password = 1;
			break;
		case 3: // Card = 8
			pUserProperty->card = 1;
			break;
		case 4: // Card or FP = 9
			pUserProperty->card = 1;
			pUserProperty->finger = 1;
			break;
		case 5: // Card and FP = 41
			pUserProperty->operation = 1;
			pUserProperty->card = 1;
			pUserProperty->finger = 1;
			break;
		case 6: // Card or PW = 12
			pUserProperty->card = 1;
			pUserProperty->password = 1;
			break;
		case 7: // Card and PW = 44
			pUserProperty->operation = 1;
			pUserProperty->card = 1;
			pUserProperty->password = 1;
			break;
		case 8: // (ID and FP) or (Card and FP) = 17
			pUserProperty->cardid = 1;
			pUserProperty->finger = 1;
			break;
		case 9: // (ID and PW) or (Card and PW) = 20
			pUserProperty->cardid = 1;
			pUserProperty->password = 1;
			break;
		case 10:
			pUserProperty->operation = 1;
			pUserProperty->finger = 1;
			pUserProperty->password = 1;
			break;
		case 11:
			pUserProperty->finger = 1;
			pUserProperty->password = 1;
			break;
		case 12:
			pUserProperty->operation = 1;
			pUserProperty->card = 1;
			pUserProperty->finger = 1;
			pUserProperty->password = 1;
			break;

/************************ New AuthType ***********************************************************/

		case 13: // FA
			break;
		case 14: // FA or PW
			pUserProperty->password = 1;
			break;
		case 15: // Card or FA
			pUserProperty->card = 1;
			break;
		case 16: // FP or FA
			pUserProperty->finger = 1;
			break;
		case 17: // Card or FP or FA
			pUserProperty->card = 1;
			pUserProperty->finger = 1;
			break;
		case 18: // Card and FA
			pUserProperty->card = 1;
			pUserProperty->operation = 1;	//인증방식 확장
			break;
		case 19: // (ID & FA) or (Card & FA)
			pUserProperty->card = 1;
			break;
		case 20: // FP & FA
			pUserProperty->finger = 1;
			pUserProperty->operation = 1;	//인증방식 확장
			break;
		case 21: // FA & PW
			pUserProperty->password = 1;
			pUserProperty->operation = 1;	//인증방식 확장
			break;
		case 22: // Card & FP & FA
			pUserProperty->operation = 1;
			pUserProperty->card = 1;
			pUserProperty->finger = 1;
			break;
		case 23: // Card & FA & PW
			pUserProperty->operation = 1;
			pUserProperty->card = 1;
			pUserProperty->password = 1;
			break;
		case 24: // FP & FA & PW
			pUserProperty->operation = 1;
			pUserProperty->finger = 1;
			pUserProperty->password = 1;
			break;
		case 25: // Card & FP & FA & PW
			pUserProperty->operation = 1;
			pUserProperty->card = 1;
			pUserProperty->finger = 1;
			pUserProperty->password = 1;
			break;
	}
}


void CreateDirectoryWithFullPath(CString strfullPath)
{

    int nPos2 = 0;

    int nPos = strfullPath.Find('\\');

    CString csTmp = strfullPath.Mid(0, nPos);

    while(1)
    {
        nPos2 = strfullPath.Find('\\', nPos+1);
        if (nPos2 < 0)
        {
            ::CreateDirectory((LPCTSTR)strfullPath, NULL);
            SetFileAttributes(csTmp, FILE_ATTRIBUTE_NORMAL);
            break;
        }

        csTmp = strfullPath.Mid(0, nPos2);
        nPos = nPos2;
        ::CreateDirectory((LPCSTR)csTmp, NULL);
         SetFileAttributes(csTmp, FILE_ATTRIBUTE_NORMAL);
    }
}

long ChangeCodeErrorToResult(long Error)
{
	switch(Error) 
	{
		case ERR_INVALID_USER:
			return RESULT_INVALID_USER;
		case ERR_MATCHING:
			return RESULT_MATCHING_FAIL;
		case ERR_PERMISSION:
			return RESULT_PERMISSION;
		case ERR_CAPTURE:
			return RESULT_CAPTURE;
		case ERR_DUPLICATED_AUTHENTICATION:
			return RESULT_DUPLICATED_AUTHENTICATION;
		case ERR_ANTIPASSBACK:
			return RESULT_ANTIPASSBACK;
		case ERR_SOFTPASSBACK:
			return RESULT_SOFTPASSBACK;
		case ERR_BLACK_LIST:
			return RESULT_BLACK_LIST;

		case ERR_FAIL_MEALPAY:
			return RESULT_FAIL_MEALPAY;
		case ERR_FAIL_MEALTIME:
			return RESULT_FAIL_MEALTIME;
		case ERR_FAIL_NOT_EXISTS_MEALCODE:
			return RESULT_FAIL_NOT_EXISTS_MEALCODE;
		case ERR_FAIL_PERIOD:
			return RESULT_FAIL_PERIOD;
		case ERR_FAIL_MEAL_LIMIT:
			return RESULT_FAIL_MEAL_LIMIT;
		case ERR_FAIL_DAY_LIMIT:
			return RESULT_FAIL_DAY_LIMIT;
		case ERR_FAIL_MONTH_LIMIT:
			return RESULT_FAIL_MONTH_LIMIT;
//모바일키
		case ERR_INVALID_ISSUE_COUNT:
			return RESULT_ISSUECOUNT;
		case ERR_PERIOD_EXPIRE: // 모바일카드 기간 만료
			return RESULT_PERIOD_EXPIRE;
		case ERR_DISCORD_PHONENUMBER:
			return RESULT_DISCORD_PHONENUMBER;
		// 모바일카드 기간 이전 구분 안되어 있음
		
		case ERR_NO_LICENSE: // 라이센스 없음
			return RESULT_NO_LICENSE;
		default:
			return RESULT_AUTHORIZED;
	}
}

long ChangeCodeResultToError(long Result)
{
	switch(Result) 
	{
		case RESULT_INVALID_USER:
			return ERR_INVALID_USER;
		case RESULT_MATCHING_FAIL:
			return ERR_MATCHING;
		case RESULT_PERMISSION:
			return ERR_PERMISSION;
		case RESULT_CAPTURE:
			return ERR_CAPTURE;
		case RESULT_DUPLICATED_AUTHENTICATION:
			return ERR_DUPLICATED_AUTHENTICATION;
		case RESULT_ANTIPASSBACK:
			return ERR_ANTIPASSBACK;
		case RESULT_SOFTPASSBACK:
			return ERR_SOFTPASSBACK;
		case RESULT_FACE_DETECTION:
			return ERR_FACE_DETECTION;
		case RESULT_BLACK_LIST:
			return ERR_BLACK_LIST;
		case RESULT_FAIL_MEALPAY:
			return ERR_FAIL_MEALPAY;
		case RESULT_FAIL_MEALTIME:
			return ERR_FAIL_MEALTIME;
		case RESULT_FAIL_NOT_EXISTS_MEALCODE:
			return ERR_FAIL_NOT_EXISTS_MEALCODE;
		case RESULT_FAIL_PERIOD:
			return ERR_FAIL_PERIOD;
		case RESULT_FAIL_MEAL_LIMIT:
			return ERR_FAIL_MEAL_LIMIT;
		case RESULT_FAIL_DAY_LIMIT:
			return ERR_FAIL_DAY_LIMIT;
		case RESULT_FAIL_MONTH_LIMIT:
			return ERR_FAIL_MONTH_LIMIT;
		//모바일키 2017-01-23 kyc
		case RESULT_ISSUECOUNT:
			return ERR_INVALID_ISSUE_COUNT;
		case RESULT_PERIOD_EXPIRE:
			return ERR_PERIOD_EXPIRE;
		case RESULT_DISCORD_PHONENUMBER:
			return ERR_DISCORD_PHONENUMBER;
		case RESULT_PERIOD_BEFORE:
			return ERR_PERIOD_EXPIRE;

		case RESULT_NO_LICENSE:
			return ERR_NO_LICENSE;

		default:
			return ERR_NONE;
	}
}

void ChangeErrorCodeLongToChar(long ErrorCode, BYTE* pErrorCode)
{
	char szErrorCode[5];
	sprintf(szErrorCode, "%04d", ErrorCode);
	memcpy(pErrorCode, szErrorCode, LEN_ERRORCODE);
}

UINT GetDiffTerminalState(TERMINAL_STATE ts0, TERMINAL_STATE ts1)
{
	TERMINAL_STATE	tmask;
	tmask.state = 0;

	tmask.each.conn = (ts0.each.conn ^ ts1.each.conn);
	tmask.each.cover = (ts0.each.cover ^ ts1.each.cover);
	tmask.each.dlock = (ts0.each.dlock ^ ts1.each.dlock);
	tmask.each.door = (ts0.each.door ^ ts1.each.door);
	tmask.each.dopt = (ts0.each.dopt ^ ts1.each.dopt);
	tmask.each.tlock = (ts0.each.tlock ^ ts1.each.tlock);
	tmask.each.fire = (ts0.each.fire ^ ts1.each.fire);
	tmask.each.panic = (ts0.each.panic ^ ts1.each.panic);
	tmask.each.crisis = (ts0.each.crisis ^ ts1.each.crisis);
	tmask.each.extnal1 = (ts0.each.extnal1 ^ ts1.each.extnal1);
	tmask.each.extnal2 = (ts0.each.extnal2 ^ ts1.each.extnal2);
	tmask.each.extnal3 = (ts0.each.extnal3 ^ ts1.each.extnal3);
	tmask.each.extnal4 = (ts0.each.extnal4 ^ ts1.each.extnal4);
	tmask.each.counter1 = (ts0.each.counter1 ^ ts1.each.counter1);
	tmask.each.counter2 = (ts0.each.counter2 ^ ts1.each.counter2);
	tmask.each.counter3 = (ts0.each.counter3 ^ ts1.each.counter3);
	tmask.each.counter4 = (ts0.each.counter4 ^ ts1.each.counter4);
	tmask.each.duress = ts1.each.duress; // 무조건 전송

	return tmask.state;
}

UINT GetDiffACUState(ACU_STATE as0, ACU_STATE as1)
{
	ACU_STATE	tmask;
	tmask.state = 0;

	tmask.each.partition1 = (as0.each.partition1 ^ as1.each.partition1);
	tmask.each.partition1 = (as0.each.partition2 ^ as1.each.partition2);
	tmask.each.partition1 = (as0.each.partition3 ^ as1.each.partition3);
	tmask.each.partition1 = (as0.each.partition4 ^ as1.each.partition4);

	tmask.each.lock1 = (as0.each.lock1 ^ as1.each.lock1);
	tmask.each.lock1 = (as0.each.lock2 ^ as1.each.lock2);
	tmask.each.lock1 = (as0.each.lock3 ^ as1.each.lock3);
	tmask.each.lock1 = (as0.each.lock4 ^ as1.each.lock4);

	tmask.each.zone1 = (as0.each.zone1 ^ as1.each.zone1);
	tmask.each.zone2 = (as0.each.zone2 ^ as1.each.zone2);
	tmask.each.zone3 = (as0.each.zone3 ^ as1.each.zone3);
	tmask.each.zone4 = (as0.each.zone4 ^ as1.each.zone4);
	tmask.each.zone5 = (as0.each.zone5 ^ as1.each.zone5);
	tmask.each.zone6 = (as0.each.zone6 ^ as1.each.zone6);
	tmask.each.zone7 = (as0.each.zone7 ^ as1.each.zone7);
	tmask.each.zone8 = (as0.each.zone8 ^ as1.each.zone8);
	return tmask.state;
}

void MakeTimeInfo(BYTE * pBuf)
{
	SYSTEMTIME time;
	TIME_INFO systime;
	GetLocalTime(&time);
	systime.year = time.wYear;
	systime.mon = (BYTE)time.wMonth;
	systime.day = (BYTE)time.wDay;
	systime.hour = (BYTE)time.wHour;
	systime.min = (BYTE)time.wMinute;
	systime.sec = (BYTE)time.wSecond;
	systime.dummy = time.wDayOfWeek;

	memcpy(pBuf, &systime, sizeof(systime));
}

void MakeTimeInfo(BYTE * pBuf, TIME_ZONE_INFORMATION* tzi)
{

	SYSTEMTIME utc, local;
	TIME_INFO systime;
	GetSystemTime(&utc);
	SystemTimeToTzSpecificLocalTime(tzi, &utc, &local);

//	GetLocalTime(&time);
	systime.year = local.wYear;
	systime.mon = (BYTE)local.wMonth;
	systime.day = (BYTE)local.wDay;
	systime.hour = (BYTE)local.wHour;
	systime.min = (BYTE)local.wMinute;
	systime.sec = (BYTE)local.wSecond;
	systime.dummy = local.wDayOfWeek;

	memcpy(pBuf, &systime, sizeof(systime));
}

BOOL IsPermission(MATCH_INFO * pmi, USER_DATA * pudi, BYTE btype)
{
	//pmi->result = ERR_PERMISSION; // 출입권한 없음

	/*
	if(IsPermissionDate((char *)pudi->datelimit))
	{
		//출입권한이 있는 문인가?
		if(IsAthorizedGate(pmi, pudi))
		{
			pmi->result = ERR_NONE; // 매칭 성공
		}
	}
	*/

	/*
	switch(CvtUserPropertyToChar(pmi->uf))
	{
		case '0': // FP = 1
		case '1': // Voice = 2
		case '2': // PW = 4
		case 'A': // FP and PW = 37
		case 'B': // FP or PW = 5
		    if(btype == 0x01) pmi->result = ERR_PERMISSION;
			break;
		case '3': // Card = 8
		case '5': // Card and FP = 41
		case '7': // Card and PW = 44
			if(btype == 0x00) pmi->result = ERR_PERMISSION;
			break;
		case '4': // Card or FP = 9
		case '6': // Card or PW = 12
		case '8': // (ID and FP) or (Card and FP) = 17
		case '9': // (ID and PW) or (Card and PW) = 20
			break;
	}
	
	if(pmi->result == ERR_NONE)
		return TRUE;
	else
		return FALSE;

  */
	return FALSE;
}

BOOL IsValidAuthType(MATCH_INFO * pmi)
{
	
	long AuthType = pmi->bMatchingType;

	if(AuthType == MATCHING_TYPE_FP_1_TO_1 || AuthType == MATCHING_TYPE_FP_1_TO_N )
	{
		if(pmi->Property.finger) return TRUE;
	}
	else if(AuthType == MATCHING_TYPE_CARD)
	{
		if(pmi->Property.card || pmi->Property.fpcard) return TRUE; // 지문카드도 인증성공처리함 => by kks
	}
	else if(AuthType == MATCHING_TYPE_PASSWORD)
	{
		if(pmi->Property.password) return TRUE;
	}
	else
	{
		// UserID or UniqueID 입력 시 1:1 인증만 유효함.

		return TRUE; // 2016-04-11 : 이재우

		// Finger
		if(pmi->Property.finger && !pmi->Property.card && !pmi->Property.password && !pmi->Property.operation) return TRUE;
		// Card
		//if(pmi->Property.card && !pmi->Property.finger && !pmi->Property.password && !pmi->Property.operation) return TRUE;
		// Password
		if(pmi->Property.password && !pmi->Property.card && !pmi->Property.finger && !pmi->Property.operation) return TRUE;
		// Card or FP
		if(pmi->Property.card && pmi->Property.finger && !pmi->Property.operation) return TRUE;
		// Card or PW
		if(pmi->Property.card && pmi->Property.password && !pmi->Property.operation) return TRUE;
		// (ID or Card) and FP
		if(pmi->Property.cardid && pmi->Property.finger && !pmi->Property.password && pmi->Property.operation) return TRUE;
		// (ID or FP) and PW
		if(pmi->Property.finger && pmi->Property.password && !pmi->Property.card && pmi->Property.operation) return TRUE;
		// (ID or FP) or PW
		if(pmi->Property.finger && pmi->Property.password && !pmi->Property.card && !pmi->Property.operation) return TRUE;
		// FP and PW
		if(pmi->Property.finger && pmi->Property.password && !pmi->Property.card && pmi->Property.operation) return TRUE;
		// FP or PW
		if(pmi->Property.finger && pmi->Property.password && !pmi->Property.card && !pmi->Property.operation) return TRUE;

		//MobileKey
		if(pmi->PropertyEx.mobilekey)	return TRUE;

		//Face : 덕하=>임시처리
		if(pmi->PropertyEx.face)	return TRUE;
	}

	return FALSE;
}

BOOL IsLastAuthentication(MATCH_INFO * pmi, bool bNotFace)
{

	// KeyType : 0=UserID, 1=Card, 2=UniqueID
	long AuthType = pmi->bMatchingType;

	// FP_CARD ==> 별도 처리 by kks
	if(pmi->Property.fpcard) return FALSE;

#if 1	//황덕하(2016.04.20) => 라스트 인증수단 체크방법 변경

	if(pmi->Property.operation == 1)	// AND 조합이라면
	{		
		//////////////////////   AND 조합 이 2개일 경우   ///////////////////////////
		// Card & FP
		if(pmi->Property.card && pmi->Property.finger && !pmi->Property.password && !pmi->PropertyEx.face && pmi->Property.operation && (AuthType == MATCHING_TYPE_FP_1_TO_1 || AuthType == MATCHING_TYPE_FP_1_TO_N))	return TRUE;
		// Card & FA
		if(pmi->Property.card && pmi->PropertyEx.face && !pmi->Property.password && !pmi->Property.finger && pmi->Property.operation && (AuthType == MATCHING_TYPE_FACE_1_TO_1 || AuthType == MATCHING_TYPE_FACE_1_TO_N))	return TRUE;
		// Card & PW
		if(pmi->Property.card && pmi->Property.password && !pmi->Property.finger && !pmi->PropertyEx.face && pmi->Property.operation  && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		// FP & FA
		if(pmi->Property.finger && pmi->PropertyEx.face && !pmi->Property.password && !pmi->Property.card && pmi->Property.operation && (AuthType == MATCHING_TYPE_FACE_1_TO_1 || AuthType == MATCHING_TYPE_FACE_1_TO_N))	return TRUE;
		// FP & PW
		if(pmi->Property.finger && pmi->Property.password && !pmi->Property.card && !pmi->PropertyEx.face && pmi->Property.operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		// FA & PW
		if(pmi->PropertyEx.face && pmi->Property.password && !pmi->Property.card && !pmi->Property.finger && pmi->Property.operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		
		//////////////////////   AND 조합 이 3개일 경우   ///////////////////////////
		// Card & FP & FA
		if(pmi->Property.card && pmi->Property.finger && pmi->PropertyEx.face && !pmi->Property.password && pmi->Property.operation && (AuthType == MATCHING_TYPE_FACE_1_TO_1 || AuthType == MATCHING_TYPE_FACE_1_TO_N))	return TRUE;
		// Card & FP & FA (서버 인증 시 FA 없는 단말기에서 인증 할 경우 예외처리 - 191128 otk)
		if (pmi->Property.card && pmi->Property.finger && pmi->PropertyEx.face && !pmi->Property.password && pmi->Property.operation && bNotFace == false)	return TRUE;
		// Card & FP & PW
		if(pmi->Property.card && pmi->Property.finger && pmi->Property.password && !pmi->PropertyEx.face && pmi->Property.operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		// Card & FA & PW
		if(pmi->Property.card && pmi->PropertyEx.face && pmi->Property.password && !pmi->Property.finger && pmi->Property.operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		// FP & FA & PW
		if(pmi->Property.finger && pmi->PropertyEx.face && pmi->Property.password && !pmi->Property.card && pmi->Property.operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
	}
	else
	{
		//Card
		if(pmi->Property.card && (AuthType == MATCHING_TYPE_CARD))	return TRUE;
		//FP
		if(pmi->Property.finger && (AuthType == MATCHING_TYPE_FP_1_TO_1 || AuthType == MATCHING_TYPE_FP_1_TO_N))	return TRUE;
		//Face
		if(pmi->PropertyEx.face && (AuthType == MATCHING_TYPE_FACE_1_TO_1 || AuthType == MATCHING_TYPE_FACE_1_TO_N))	return TRUE;
		//PW
		if(pmi->Property.password && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		//MobileCard
		if(pmi->PropertyEx.mobilekey && (AuthType == MATCHING_TYPE_MOBILEKEY))	return TRUE;
	}

#else
	// Card
	if(pmi->Property.card && !pmi->Property.cardid && !pmi->Property.finger && !pmi->Property.password && !pmi->Property.operation) return TRUE;
	// Finger
	if(pmi->Property.finger && !pmi->Property.card && !pmi->Property.cardid && !pmi->Property.password && !pmi->Property.operation) return TRUE;
	// Password
	if(pmi->Property.password && !pmi->Property.card && !pmi->Property.cardid && !pmi->Property.finger && !pmi->Property.operation) return TRUE;
	// Card or FP
	if(pmi->Property.card && pmi->Property.finger && !pmi->Property.operation && (AuthType == MATCHING_TYPE_FP_1_TO_1 || AuthType == MATCHING_TYPE_FP_1_TO_N || AuthType == MATCHING_TYPE_CARD)) return TRUE;
	// Card and FP
	if(pmi->Property.card && pmi->Property.finger && !pmi->Property.password && pmi->Property.operation && AuthType == MATCHING_TYPE_FP_1_TO_1) return TRUE;
	// Card or PW
	if(pmi->Property.card && pmi->Property.password && !pmi->Property.operation && (AuthType == MATCHING_TYPE_CARD || AuthType == MATCHING_TYPE_PASSWORD)) return TRUE;
	// Card and PW
	if(pmi->Property.card && pmi->Property.password && !pmi->Property.finger && pmi->Property.operation && AuthType == MATCHING_TYPE_PASSWORD) return TRUE;
	// (ID or Card) and FP
	if(pmi->Property.cardid && pmi->Property.finger && !pmi->Property.password && !pmi->Property.operation && AuthType == MATCHING_TYPE_FP_1_TO_1) return TRUE;
	// (ID or Card) and PW
	if(pmi->Property.cardid && pmi->Property.password && !pmi->Property.card && !pmi->Property.operation  && AuthType == MATCHING_TYPE_PASSWORD) return TRUE;
	// FP and PW
	if(pmi->Property.finger && pmi->Property.password && !pmi->Property.card && pmi->Property.operation && AuthType == MATCHING_TYPE_PASSWORD) return TRUE;
	// FP or PW
	if(pmi->Property.finger && pmi->Property.password && !pmi->Property.card && !pmi->Property.operation)
	{
		if(pmi->MatchedResult.Result == ERR_NONE && (AuthType == MATCHING_TYPE_FP_1_TO_1 || AuthType == MATCHING_TYPE_FP_1_TO_N)) return TRUE;
		if(pmi->MatchedResult.Result != ERR_NONE && (AuthType == MATCHING_TYPE_FP_1_TO_1 || AuthType == MATCHING_TYPE_FP_1_TO_N)) 
			pmi->MatchedResult.Result = ERR_NONE; // 여기서 인증 기록을 저장하지 않기 위해 지문인증 실패인 경우 결과를 성공으로 수정한다.
		if(AuthType == MATCHING_TYPE_PASSWORD) return TRUE;
	}

	// Card and PW and FP
	if(pmi->Property.card && pmi->Property.finger && pmi->Property.password && pmi->Property.operation && AuthType == MATCHING_TYPE_FP_1_TO_1) 
		return TRUE;
#endif	//황덕하
	return FALSE;

}


void GetExportDatabaseInfo(CString strIniPath)
{
/* UNIS.ini Example Code
	[Export Database Info]
	ExportNum=1

	[Export Database 1]
	IsUsed=1
	OdbcName=UNIS_PeopleCount
	DBMS=Oracle
	LogonID=pdaprd
	LogonPwd=lgfprd99
	SiteName=LG Fashion // udb object를 찾기위한 Key
	SiteCode=0001
	QueryForCheck=select count(*) from TB_PPCNT10 where PC10_DATE='20100204'

*/
	char	szTemp[256];

	theApp.dbExportInfo.ExportNum = GetPrivateProfileInt("Export Database Info", "ExportNum", 0, strIniPath);
	for(int i = 0; i < theApp.dbExportInfo.ExportNum; i ++)
	{
		CString strAppName;
		strAppName.Format("Export Database %d", i+1);
		theApp.dbExportInfo.info[i].IsUsed = GetPrivateProfileInt(strAppName, "IsUsed", 0, strIniPath);
		GetPrivateProfileString(strAppName, "OdbcName", "", theApp.dbExportInfo.info[i].OdbcName, sizeof(theApp.dbExportInfo.info[i].OdbcName), strIniPath);
		GetPrivateProfileString(strAppName, "IsEncrypt", "N", szTemp, sizeof(szTemp), strIniPath);
		if(szTemp[0] == 'y' || szTemp[0] == 'Y') theApp.dbExportInfo.info[i].IsEncrypt = true;
		else theApp.dbExportInfo.info[i].IsEncrypt = false;
		if(theApp.dbExportInfo.info[i].IsEncrypt == false) 
		{
			// 평문은 그대로 저장함
			GetPrivateProfileString(strAppName, "LogonID", "", theApp.dbExportInfo.info[i].LogonID, sizeof(theApp.dbExportInfo.info[i].LogonID), strIniPath);
			GetPrivateProfileString(strAppName, "LogonPW", "", theApp.dbExportInfo.info[i].LogonPW, sizeof(theApp.dbExportInfo.info[i].LogonPW), strIniPath);
		}
		else
		{
			// 암호문은 평문으로 전환하여 저장함
			GetPrivateProfileString(strAppName, "LogonID", "", szTemp, sizeof(szTemp), strIniPath);
			DecrytoString(theApp.dbExportInfo.info[i].LogonID, szTemp);
			GetPrivateProfileString(strAppName, "LogonPW", "", szTemp, sizeof(szTemp), strIniPath);
			DecrytoString(theApp.dbExportInfo.info[i].LogonPW, szTemp);
		}
		GetPrivateProfileString(strAppName, "DBMS", "", theApp.dbExportInfo.info[i].DBMS, sizeof(theApp.dbExportInfo.info[i].DBMS), strIniPath);
		GetPrivateProfileString(strAppName, "SiteName", "", theApp.dbExportInfo.info[i].SiteName, sizeof(theApp.dbExportInfo.info[i].SiteName), strIniPath);
		theApp.dbExportInfo.info[i].SiteCode = GetPrivateProfileInt(strAppName, "SiteCode", 0, strIniPath);
		GetPrivateProfileString(strAppName, "QueryForCheck", "", theApp.dbExportInfo.info[i].QueryForCheck, sizeof(theApp.dbExportInfo.info[i].QueryForCheck), strIniPath);
	}
}

int FindExportDatabaseIndexWithSiteName(CString strSiteName)
{
	for(int i = 0; i < theApp.dbExportInfo.ExportNum;  i ++)
	{
		if(theApp.dbExportInfo.info[i].IsUsed == TRUE)
		{
			if(strcmp(theApp.dbExportInfo.info[i].SiteName, strSiteName.GetBuffer(0)) == 0)
				return i;
		}
	}

	return -1;
}

CUDBClient* FindExportDatabaseObjectWithSiteName(CString strSiteName)
{
	for(int i = 0; i < theApp.dbExportInfo.ExportNum;  i ++)
	{
		if(theApp.dbExportInfo.info[i].IsUsed == TRUE)
		{
			if(strcmp(theApp.dbExportInfo.info[i].SiteName, strSiteName.GetBuffer(0)) == 0)
				return &theApp.dbExportInfo.udb[i];
		}
	}

	return NULL;
}

void Conv1To2(BYTE ch, BYTE *Temp)
{
	BYTE    ch1;
	    
	ch1 = ch;
	ch &= 0x0f;
	ch |= 0x30;
	if (ch > 0x39)
//		ch += 0x27; // 소문자로 변경
		ch += 0x07; // 대문자로 변경
	
	*(Temp + 1) = ch;
	ch1 >>= 4;
	ch1 &= 0x0f;
	ch1 |= 0x30;
	if (ch1 > 0x39)
//		ch1 += 0x27; // 소문자로 변경
		ch1 += 0x07; // 대문자로 변경
	*Temp = ch1;
}

BOOL HexToStr(BYTE *target, BYTE *source, BYTE length)
{
    UINT i, index;
    
    index = 0; 
    for(i = 0; i < length; i++)
    {                            
        Conv1To2(source[i], &target[index]);
        index = index + 2;
    }
    return(TRUE);
}

// 문자열로 된 Hex값을 1/2Byte의 순수한 Hex값으로 변환한다.
// ex1) "34AB" --> 0x34,0xab
// ex2) "34A"  --> 0x03,0x4a
WORD StrToHex(BYTE *sour, BYTE *dest, int sLen)
{
    int     i,j;
    BYTE    ch;
    WORD	result;

    j = (int)(sLen/2);
    if((sLen % 2) == 1)	// 홀수이면
    	j++;
    result = j;			// Return Length;
    //memset(dest, 0x00, (j+1));
	memset(dest, 0x00, (j));
    j--;
    for(i = (sLen-1); i >= 0; i--)
    {
        if(sour[i] >= '0' && sour[i] <= '9')
            ch = sour[i] - 0x30;
        else if(sour[i] >= 'a' && sour[i] <= 'f')
            ch = sour[i] - 0x57;
        else if(sour[i] >= 'A' && sour[i] <= 'F')
            ch = sour[i] - 0x37;
        else
            ch = 0x00;
        if(i%2 == 0) 	// 홀수 Byte 변환
        {
            if(sLen%2 == 1)
            	dest[j] = ch & 0x0f;
            else
            {
	            dest[j] |= (ch << 4) & 0xf0;
	            j--;
	        }
        }
        else 			// 짝수 Byte 변환
        {
            if(sLen%2 == 1)
            {
	            dest[j] |= (ch << 4) & 0xf0;
	            j--;
	        }
	        else
            	dest[j] = ch & 0x0f;
        }
    }
    return(result);
}

#ifdef _PEOPLE_COUNT
long GetPeopleCountOfHourWithZone(CString strBranchCode, long ZoneID, char* pszDate, long Hour, long * pCount)
{	
	CString strLog;

	//strLog.Format("GetPeopleCountOfHourWithZone = 1\r\n");	message_output_peoplecount(strLog);

	char szQuery[1024]={0,};
	long d_Count[2] = {0,}; 

	CString sDate;
	sDate.Format("%s", pszDate);
	
	//strLog.Format("GetPeopleCountOfHourWithZone = 2\r\n");	message_output_peoplecount(strLog);

	CTime Today = CTime( atoi(sDate.Mid(0,4)), atoi(sDate.Mid(4,2)), atoi(sDate.Mid(6,2)) ,0,0,0);	

	//strLog.Format("GetPeopleCountOfHourWithZone = 3\r\n");	message_output_peoplecount(strLog);
	/*
	if(Hour >= 24)
	{
		Today = Today + CTimeSpan(1,0,0,0);
		Hour = Hour - 24;
	}
	*/

	CString strTable;	
	CString strToday;
	
	strTable = "tPeopleEnter, tTerminal tt";
	strToday.Format("%04d%02d%02d", Today.GetYear(), Today.GetMonth(), Today.GetDay());	
	
	/*
	strQuery.Format("where tt.C_Office = '%04d' and l_tid = tt.l_id and C_Date+C_Time between '%s%02d0000' and '%s%02d0000'", 
		TerminalID, pszDate, Hour, strToday, Hour+1);
	*/

	/*
	strQuery.Format("where tt.C_Office = '%s' and L_Zone = %d and l_tid = tt.l_id and C_Date+C_Time between '%s%02d0000' and '%s%02d0000'", 
		strBranchCode, ZoneID, strToday, Hour, strToday, Hour+1);
	*/
	if(theApp.udbMain.dbType == DB_ORACLE)
	{
		sprintf(szQuery, "where tt.C_Office = '%s' and L_Zone = %d and l_tid = tt.l_id and (C_Date||C_Time >= '%s%02d0000' and C_Date||C_Time < '%s%02d0000')", 
			strBranchCode, ZoneID, strToday, Hour, strToday, Hour+1);
	}
	else
	{
		sprintf(szQuery, "where tt.C_Office = '%s' and L_Zone = %d and l_tid = tt.l_id and (C_Date+C_Time >= '%s%02d0000' and C_Date+C_Time < '%s%02d0000')", 
			strBranchCode, ZoneID, strToday, Hour, strToday, Hour+1);
	}

	//strLog.Format("GetPeopleCountOfHourWithZone = 4\r\n");	message_output_peoplecount(strLog);

	DWORD dwLen = 0;
	BYTE retVal = theApp.udbMain.dbRecordRead(strTable, 2, szQuery,  
		"sum(L_InCount)", COL_LONG, &d_Count[0], sizeof(LONG), &dwLen,
		"sum(L_OutCount)", COL_LONG, &d_Count[1], sizeof(LONG), &dwLen);	
		
	//strLog.Format("GetPeopleCountOfHourWithZone = 5\r\n");	message_output_peoplecount(strLog);
	if(pCount)
	{
		//strLog.Format("GetPeopleCountOfHourWithZone = 6\r\n");	message_output_peoplecount(strLog);
		memcpy(pCount, d_Count, sizeof d_Count);
		//strLog.Format("GetPeopleCountOfHourWithZone = 7\r\n");	message_output_peoplecount(strLog);
	}
	return 0;
}

long GetPeopleCountOfToday(CString strBranchCode, char* pszDate, long OpenTime, long CloseTime)
{
	CString strQuery;
	long d_Count[2] = {0,}; 
	
	CString sDate;
	sDate.Format("%s", pszDate);

	CTime Today = CTime( atoi(sDate.Mid(0,4)), atoi(sDate.Mid(4,2)), atoi(sDate.Mid(6,2)) ,0,0,0);	

	/*
	if(CloseTime >= 24)
	{
		Today = Today + CTimeSpan(1,0,0,0);
		CloseTime = CloseTime - 24;
	}
	*/
	
	CString strTable;	
	CString strToday;	

	strTable = "tDailyCount, tTerminal tt";
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and C_Date = '%s'", strBranchCode, pszDate);

	
	DWORD dwLen = 0;
	DWORD dwError = theApp.udbMain.dbRecordRead(strTable, 2, strQuery,  
		"sum(L_InCount)", COL_LONG, &d_Count[0], sizeof(LONG), &dwLen,
		"sum(L_OutCount)", COL_LONG, &d_Count[1], sizeof(LONG), &dwLen);	

	long PeopleCount = 0;
	switch(0)
	{
		case 0:
			PeopleCount = d_Count[0];
			break;
		case 1:
			PeopleCount = d_Count[1];
			break;
		case 2:
			PeopleCount = d_Count[0] + d_Count[1];
			if(PeopleCount) PeopleCount = PeopleCount / 2;
			break;

	}
	return PeopleCount;
}

void DBGetWorkingTime(CString strBranchCode, long DayOfWeek, long* OpenTime, long* CloseTime)
{
	char	q[1024];
	DWORD dwLen = 0, retVal = 0;
	sprintf(q, "where c_code = '%s'", strBranchCode);		
	
	DB_WORKING_TIME wti;
	memset(&wti, 0, sizeof DB_WORKING_TIME);
	
	retVal = theApp.udbMain.dbRecordRead("iWorkTime", 7, q,		
		"C_Mon",	COL_CHAR,  wti.WorkTime[INDEX_MON].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Tue",	COL_CHAR,  wti.WorkTime[INDEX_TUE].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Wed",	COL_CHAR,  wti.WorkTime[INDEX_WED].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Thu",	COL_CHAR,  wti.WorkTime[INDEX_THU].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Fri",	COL_CHAR,  wti.WorkTime[INDEX_FRI].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Sat",	COL_CHAR,  wti.WorkTime[INDEX_SAT].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Sun",	COL_CHAR,  wti.WorkTime[INDEX_SUN].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen);

	if(retVal != RSP_OK)
	{
		for(int i = 0; i < 7; i ++) sprintf(wti.WorkTime[i].Period, "00000000");
	}

	CString strPeriod;
	strPeriod = wti.WorkTime[DayOfWeek-1].Period;
	
	if(strPeriod.GetLength() == 0) return;
	
	*OpenTime = atoi(strPeriod.Mid(0,2));
	*CloseTime = atoi(strPeriod.Mid(4,2));

	//if(atoi(strPeriod.Mid(6,2)) > 0) *CloseTime += 1;
	*CloseTime += 1;
}
#endif

void ConvertDateLimit(BYTE* pDate, BYTE* pDateLimit)
{
	char	szTemp[5]={0};
	short	Year;
	memcpy(szTemp, &pDateLimit[0], 4);
	Year = atoi(szTemp);
	memcpy(pDate, &Year, 2);
	memcpy(szTemp, &pDateLimit[4], 2); szTemp[2] = 0;
	pDate[2] = atoi(szTemp);
	memcpy(szTemp, &pDateLimit[6], 2); szTemp[2] = 0;
	pDate[3] = atoi(szTemp);
}

/*
BOOL CheckAccessGroupShift(char* pBefore, char* pAfter)
{
	CTime ThisTime = CTime::GetCurrentTime();

	char szDate[SIZE_DATEONLY+1];
	char szTime[SIZE_TIMEONLY+1];
	sprintf(szDate, "%04d%02d%02d", ThisTime.GetYear(), ThisTime.GetMonth(), ThisTime.GetDay());
	sprintf(szTime, "%02d%02d%02d", ThisTime.GetHour(), ThisTime.GetMinute(), ThisTime.GetSecond());


	ACCESS_GROUP_SHIFT_INFO ShiftGroup; memset(&ShiftGroup, 0, sizeof(ACCESS_GROUP_SHIFT_INFO));
	CString str;
	DWORD dwLen;
	str.Format("where C_Date+C_Time <= '%s%s' and C_Before = '%s' order by C_Date+C_Time DESC", szDate, szTime, pBefore);

	DWORD retVal = theApp.udbMain.dbFetchRead("tAccessGroupShift", 6, str,
		"L_AdminID", COL_LONG, &ShiftGroup.AdminID, sizeof LONG, &dwLen,
		"C_Date", COL_CHAR, ShiftGroup.Date, sizeof ShiftGroup.Date, &dwLen,
		"C_Time", COL_CHAR, ShiftGroup.Time, sizeof ShiftGroup.Time, &dwLen,
		"C_Before", COL_CHAR, ShiftGroup.Before, sizeof ShiftGroup.Before, &dwLen,
		"C_After", COL_CHAR, ShiftGroup.After, sizeof ShiftGroup.After, &dwLen,
		"L_Result", COL_LONG, &ShiftGroup.Result, sizeof LONG, &dwLen);
	if(retVal == RSP_OK)
	{
		while(theApp.udbMain.dbFetchGet() == RSP_OK)
		{
			memcpy(pAfter, ShiftGroup.After, SIZE_CODE4);
			theApp.udbMain.dbFetchEnd();	
			return TRUE;
		}
	}
	theApp.udbMain.dbFetchEnd();	

	return FALSE;
}
*/

long GetPictureImage(BYTE *pBuff, LPCSTR sDate, LPCSTR sTime, long tid, long uid)
{
	CString strPicName, strIdxName, strFullName;
	strPicName.Format("%s%s-%08d-%08d", sDate, sTime, tid, uid);
	strIdxName = strPicName.Left(10);
	
	strFullName.Format("%s\\%s\\%s.idx", theApp.m_sc.PicturePath, strPicName.Left(8), strIdxName);

	// Head 얻음
	FILE* IdxPtr = fopen(strFullName, "r+b");
	if(IdxPtr == NULL) return 0;

	PICTURE_INDEX pidx; memset(&pidx, 0, sizeof(PICTURE_INDEX));

	fseek(IdxPtr, 0, SEEK_END);
	int FileSize = ftell(IdxPtr);
	if(FileSize < sizeof(PICTURE_INDEX))
	{
		if(IdxPtr) fclose(IdxPtr);
		return 0;
	}
	fseek(IdxPtr, 4, SEEK_SET);
	for(int i = 0; i < (FileSize-4)/sizeof(PICTURE_INDEX); i ++)
	{
		PICTURE_INDEX idx;
		fread(&idx, 1, sizeof(PICTURE_INDEX), IdxPtr);
		if(strncmp(idx.szPicName, strPicName, 32) == 0)
		{
			memcpy(&pidx, &idx, sizeof(PICTURE_INDEX));
			break;
		}
	}
	if(IdxPtr) fclose(IdxPtr);
	
	// 실제 Data 얻음
	FILE* DatPtr = NULL;
	strFullName.Replace(".idx", ".dat");
	PICTURE_HEADER ph; memset(&ph, 0, sizeof(PICTURE_HEADER));
	if(pidx.PicSize)
	{
		DatPtr = fopen(strFullName, "r+b");
		if(DatPtr == NULL) return 0;

		fseek(DatPtr, pidx.Position, SEEK_SET);
		fread(&ph, 1, sizeof(PICTURE_HEADER), DatPtr);
		fread(pBuff, 1, ph.Size, DatPtr);
	}
	if(DatPtr) fclose(DatPtr);
	return ph.Size;
}

BYTE ConvertUserPropertyToAuthValue(USER_PROPERTY Property)
{
	BYTE AuthValue = 0;

	AuthValue |= Property.admin << 7;
	AuthValue |= Property.identify << 6;
	AuthValue |= Property.operation << 5;
	AuthValue |= Property.cardid << 4;
	AuthValue |= Property.card << 3;
	AuthValue |= Property.password << 2;
	AuthValue |= Property.fpcard << 1;
	AuthValue |= Property.finger << 0;

	return AuthValue;
}

BYTE ConvertUserPropertyExToAuthValue(USER_PROPERTY_EX PropertyEx)
{
	BYTE AuthValue = 0;
	
	AuthValue |= PropertyEx.iris << 3;
	AuthValue |= PropertyEx.ccid << 2;
	AuthValue |= PropertyEx.mobilekey << 1;
	AuthValue |= PropertyEx.face << 0;
	
	return AuthValue;
}

BYTE ConvertAuthPropertyToAuthValue(AUTH_PROPERTY Property)
{
	BYTE AuthValue = 0;

	AuthValue |= Property.mobilekey << 7;
	AuthValue |= Property.face << 6;
	AuthValue |= Property.operation << 5;
	AuthValue |= Property.iris << 4;
	AuthValue |= Property.card << 3;
	AuthValue |= Property.password << 2;
	AuthValue |= Property.fpcard << 1;
	AuthValue |= Property.finger << 0;

	return AuthValue;
}


void ConvertAuthTypeToUserProperty(long AuthType, USER_PROPERTY* Property)
{
	switch(AuthType) 
	{
		case 0:
			Property->finger = 1;
			break;
		case 1:
			Property->fpcard = 1;
			break;
		case 2:
			Property->password = 1;
			break;
		case 3:
			Property->card = 1;
			break;
		case 4:
			Property->card = 1;
			Property->finger = 1;
			break;
		case 5:
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 6:
			Property->card = 1;
			Property->password = 1;
			break;
		case 7:
			Property->operation = 1;
			Property->card = 1;
			Property->password = 1;
			break;
		case 8:
			Property->cardid = 1;
			Property->finger = 1;
			break;
		case 9:
			Property->cardid = 1;
			Property->password = 1;
			break;
		case 10:
			Property->operation = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
		case 11:
			Property->finger = 1;
			Property->password = 1;
			break;
		case 12:
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
/************************ New AuthType ***********************************************************/
		case 13: // FA
			break;
		case 14: // FA or PW
			Property->password = 1;
			break;
		case 15: // Card or FA
			Property->card = 1;
			break;
		case 16: // FP or FA
			Property->finger = 1;
			break;
		case 17: // Card or FP or FA
			Property->card = 1;
			Property->finger = 1;
			break;
		case 18: // Card and FA
			Property->card = 1;
			break;
		case 19: // (ID or Card) and FA
			Property->card = 1;
			break;
		case 20: // FP & FA
			Property->finger = 1;
			break;
		case 21: // FA & PW
			Property->password = 1;
			break;
		case 22: // Card & FP & FA
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 23: // Card & FA & PW
			Property->operation = 1;
			Property->card = 1;
			Property->password = 1;
			break;
		case 24: // FP & FA & PW
			Property->operation = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
		case 25: // Card & FP & FA & PW
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			Property->password = 1;
			break;			
	};
}

void ConvertAuthTypeToAuthProperty(long AuthType, AUTH_PROPERTY* Property)
{
	switch(AuthType) 
	{
		case 0:
			Property->finger = 1;
			break;
		case 1:
			Property->fpcard = 1;
			break;
		case 2:
			Property->password = 1;
			break;
		case 3:
			Property->card = 1;
			break;
		case 4:
			Property->card = 1;
			Property->finger = 1;
			break;
		case 5:
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 6:
			Property->card = 1;
			Property->password = 1;
			break;
		case 7:
			Property->operation = 1;
			Property->card = 1;
			Property->password = 1;
			break;
		case 8:
			Property->iris = 1;
			Property->finger = 1;
			break;
		case 9:
			Property->iris = 1;
			Property->password = 1;
			break;
		case 10:
			Property->operation = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
		case 11:
			Property->finger = 1;
			Property->password = 1;
			break;
		case 12:
			Property->operation = 1;
			Property->card = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
/************************ New AuthType ***********************************************************/
		case 13: // FA
			Property->face = 1;
			break;
		case 14: // FA or PW
			Property->face = 1;
			Property->password = 1;
			break;
		case 15: // Card or FA
			Property->face = 1;
			Property->card = 1;
			break;
		case 16: // FP or FA
			Property->face = 1;
			Property->finger = 1;
			break;
		case 17: // Card or FP or FA
			Property->face = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 18: // Card and FA
			Property->face = 1;
			Property->card = 1;
			break;
		case 19: // (ID or Card) and FA
			Property->face = 1;
			Property->card = 1;
			break;
		case 20: // FP & FA
			Property->finger = 1;
			Property->face = 1;
			break;
		case 21: // FA & PW
			Property->face = 1;
			Property->password = 1;
			break;
		case 22: // Card & FP & FA
			Property->operation = 1;
			Property->face = 1;
			Property->card = 1;
			Property->finger = 1;
			break;
		case 23: // Card & FA & PW
			Property->operation = 1;
			Property->face = 1;
			Property->card = 1;
			Property->password = 1;
			break;
		case 24: // FP & FA & PW
			Property->operation = 1;
			Property->face = 1;
			Property->finger = 1;
			Property->password = 1;
			break;
		case 25: // Card & FP & FA & PW
			Property->operation = 1;
			Property->face = 1;
			Property->card = 1;
			Property->finger = 1;
			Property->password = 1;
			break;			
	};
}


char ConvertPropertyToChar(USER_PROPERTY Property)
{
	BYTE AuthType = 0;

	AuthType |= Property.operation << 5;
	AuthType |= Property.cardid << 4;
	AuthType |= Property.card << 3;
	AuthType |= Property.password << 2;
	AuthType |= Property.fpcard << 1;
	AuthType |= Property.finger << 0;

	switch(AuthType)
	{
		case 1: // FP
			return '0';
		case 2: // FPCard
			return '1';
		case 4: // PW
			return '2';
		case 8: // Card
			return '3';
		case 9: // Card or FP
			return '4';
		case 41: // Card and FP
			return '5';
		case 12: // Card or PW
			return '6';
		case 44: // Card and PW
			return '7';
		case 17: // (ID and FP) or (Card and FP)
			return '8';
		case 20: // (ID and PW) or (Card and PW)
			return '9';
		case 37: // FP and PW
			return 'A';
		case 5:  // FP or PW
			return 'B';
		default:
			return '0';
	}
}

BOOL IsAdmin(long TerminalID, long UserID)
{
	char szQuery[1025];
	long d_Id = 0;
	DWORD dwLen;

	sprintf(szQuery, "where L_TID = %d and L_UID = %d", TerminalID, UserID);
	DWORD dwError = theApp.udbCmd.dbRecordRead("iTerminalAdmin", 1, szQuery,
		"L_UID", COL_LONG, &d_Id, sizeof LONG, &dwLen);
	
	if(RSP_OK == dwError)
	{
		return TRUE;
	}
	return FALSE;
}

bool IsAdminUser(long tid, long uid, bool *pAdminFlag)
{
	char szQuery[1025];
	long d_Id = 0, l_id;

	sprintf(szQuery, "where L_TID = %d and L_UID = %d", tid, uid);
	BYTE retVal = theApp.udbCmd.dbRecordRead("iTerminalAdmin", 1, szQuery,
		"L_UID", COL_LONG, &d_Id, sizeof LONG, &l_id);
	if(retVal == RSP_ERROR) 
	{
		message_output(theApp.udbCmd.ErrorString("[R:iTerminalAdmin] Fail to get Admin Info.!!!"), tid, uid);
		if(theApp.udbCmd.IsNeedReconnect()) theApp.udbCmd.fStateDB = false;
		return false;
	}
	if(d_Id == uid) *pAdminFlag = true;
	else *pAdminFlag = false;
	return true;
}

// 출입 타입 ==> 0:출입불가(삭제), 1:추가(일반), 2:추가(Admin)
bool CheckValidAccess(long tid, long uid, LPCSTR accessGroup, long *pDownFlag)
{
	// 단말기 관리자 체크(관리자는 출입 허용)
	bool bAdminFlag;
	if(!IsAdminUser(tid, uid, &bAdminFlag)) return false;
	if(bAdminFlag)
	{
		*pDownFlag = 2; // 단말관리자
		return true;
	}
	// 출입 그룹 미지정자는 모든 단말기에 대해 인증가능(NULL도 미지정으로 간주함)
	// 단, 미지정자 출입제한 Flag = 1인경우는 출입불가 ==> 삭제처리 (by kks)
	if(!strncmp(accessGroup, NONE_DEFINED, SIZE_CODE4) || !strcmp(accessGroup, ""))
	{
		if(theApp.m_sc.defNotAccess == 1) // 출입제한시 ==> 출통그룹 미지정자는 삭제처리
		{
			*pDownFlag = 0; // 출입불가 ==> 삭제
			return true;
		}
		else // 기존에는 출입허용으로 처리됨
		{
			*pDownFlag = 1; // 알반 사용자
			return true;
		}
	}
	
	bool bResult = true;

	BYTE retVal;
	CString strQuery;
	long	d_tid, l_tid;

	strQuery.Format("where a.C_Code = '%s' and a.L_Type = 1 and a.C_AccessCode = b.C_Code", accessGroup);
	retVal = theApp.udbCmd.dbFetchRead("iAccessGroup a, iAccessArea b", 1, strQuery,
				"b.L_TID", COL_LONG, &d_tid, sizeof LONG, &l_tid);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udbCmd.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(tid == d_tid)
			{
				*pDownFlag = 1; // 일반 사용자
				break;
			}
		}
	}
	if(retVal == RSP_ERROR)
	{
		message_output(theApp.udbCmd.ErrorString("[R:iAccessGroup, iAccessArea] Fail to get Valid Access.!!!"), accessGroup, tid);
		if(theApp.udbCmd.IsNeedReconnect()) theApp.udbCmd.fStateDB = false;
		bResult = false;
	}
	retVal = theApp.udbCmd.dbFetchEnd();
	return bResult;
}

bool MakeUserInfo(USER_DATA *pUserData, PK_USER_INFO* pUserInfo)
{
	// 단말기로 전송할 사용자 정보를 생성한다.
	// 얼굴 데이터가 있는 경우 UserProperty(얼굴 데이터 표현 못함) 대신 AuthTypeEx를 사용한다.
	// 하지만 얼굴 정보를 제외한 나머지 인증 정보는 여전히 UserProperty에 설정하도록 하자. 기존 로직에서 많은 참조가 있기 때문이다.

	bool	bResult = true;

	pUserInfo->UserID = pUserData->UserInfo.UserID;

	BYTE byData[2];				memset(&byData, 0x00, sizeof(byData));
	USER_PROPERTY up;			memset(&up, 0x00, sizeof(up));
	USER_PROPERTY_EX up_ex;		memset(&up_ex, 0x00, sizeof(up_ex));
	memcpy(&byData, &pUserData->UserInfo.AuthValue, sizeof(byData));
	memcpy(&up, &byData[0], sizeof(USER_PROPERTY));
	memcpy(&up_ex, &byData[1], sizeof(USER_PROPERTY_EX));
	memcpy(&pUserData->UserInfo.Property, &up, sizeof(USER_PROPERTY));

	memcpy(&pUserInfo->Property, &up, sizeof(USER_PROPERTY));
	memcpy(&pUserInfo->Property_Ex, &up_ex, sizeof(USER_PROPERTY_EX));
	

		
#ifdef _AC7000

		BYTE bProperty, bPropertyEx;
		memcpy(&bProperty, &pUserInfo->Property, sizeof(BYTE));
		memcpy(&bPropertyEx, &pUserInfo->Property_Ex, sizeof(BYTE));

		if( bPropertyEx == 1)	//얼굴인증수단만 설정되어 있다면(기존 AC7000 방식)
		{
			//admin, Identify 정보를 없애기 위함.
			bProperty = bProperty << 2;
			bProperty = bProperty >> 2;
			
			BYTE data[2];
			memset(&data, 0x00, sizeof(data));
			memcpy(&data[0], &bProperty, sizeof(BYTE));
			memcpy(&data[1], &bPropertyEx, sizeof(BYTE));
			long nAuthValue;
			nAuthValue = data[0];
			nAuthValue += data[1] << 8;			
			
			pUserInfo->AuthTypeEx = GetAuthTypeExFromUserProperty2(nAuthValue) + 1;
			GetUserPropertyFromAuthTypeEx(pUserInfo);
		}	
		else
		{
			pUserInfo->AuthTypeEx = 0;
		}

#endif	//_AC7000
	pUserInfo->SecuLevel.verify = pUserData->AuthData.VerifyLevel;
	pUserInfo->OptDateLimit = pUserData->UserInfo.Authority.OptDateLimint;
	pUserInfo->Property.identify = pUserData->UserInfo.Property.identify;
	pUserInfo->AccessFlag.Face1toN = pUserData->UserInfo.Face1toN;
	pUserInfo->AccessFlag.Iris1toN = pUserData->UserInfo.Iris1toN;

	ConvertDateLimit(pUserInfo->StartDate, (BYTE*)&pUserData->UserInfo.Authority.DateLimit[0]);
	ConvertDateLimit(pUserInfo->EndDate, (BYTE*)&pUserData->UserInfo.Authority.DateLimit[8]);
	memcpy(pUserInfo->AccessGroup, pUserData->UserInfo.Authority.AccessGroup, SIZE_CODE4);
	memcpy(pUserInfo->UserName, pUserData->UserInfo.Name, SIZE_TUSERNAME);
	memcpy(pUserInfo->Unique, pUserData->UserInfo.UniqueID, SIZE_UNIQUEID);
	memcpy(pUserInfo->Password, pUserData->AuthData.Password, SIZE_PASSWORD);
	
	if(theApp.m_sc.blacklist && pUserData->UserInfo.IsBlackList == 1) // Blacklist
		pUserInfo->AccessFlag.blacklist = 1;
	else
		pUserInfo->AccessFlag.blacklist = 0;

	if(pUserData->UserInfo.exceptPassback == 1) pUserInfo->AccessFlag.exceptpassback = 1; // 안티패스백 예외적용자
	else pUserInfo->AccessFlag.exceptpassback = 0;

	return bResult;
}

int MakeExtraData(CMainFrame& rMain, long UserID, BYTE* pExtraData)
{
	bool	bResult = true;

	long	d_IsWideChar;
	BYTE	d_Finger[SIZE_FINGER+1];
	char    d_Card[SIZE_CARDNUM+1];
//	BYTE    d_Face[SIZE_FACE];			long    l_Face;
	BYTE    d_Iris[SIZE_IRIS];			long    l_Iris;

	char	szQuery[1025];
	BYTE	retVal;

	DWORD	dwExtraLen=0;
	DWORD   dwLen = 0, dwFingerLen = 0, dwFaceLen = 0, dwIrisLen = 0;
	SHORT	sLen=0;
	UCBioAPI_FIR_TEXTENCODE	TextFIR;
	UCBioAPI_INPUT_FIR InputFIR;
	UCBioAPI_EXPORT_DATA ExportData;

	/////////////////////////////////////////////////////////////////////////////////////////////////////
	// 얼굴 데이터 생성
	/////////////////////////////////////////////////////////////////////////////////////////////////////
	/*
#ifdef _AC7000
	#ifndef _AC7000_MULTI
		sprintf(szQuery, "WHERE L_UID = %d", UserID);
		retVal = theApp.udb.dbRecordRead("iUserFace", 1, szQuery,
			"B_Face", COL_LVBINARY, d_Face, sizeof d_Face, &dwFaceLen);
		//if(RSP_OK == retVal && dwFaceLen > 0 && pUserInfo->AuthTypeEx > 13)
		if(RSP_OK == retVal && dwFaceLen > 0)
		{
			int pos = 0;
			int FaceNumber = 0;
			int TotalLen = 0;
			int FaceType = 0;

			// FACE_DATA 구조체 참고 
			memcpy(&TotalLen, &d_Face[pos], 4); pos += 4; // total data length
			memcpy(&FaceType, &d_Face[pos], 4); pos += 4; // Face Type skip
			memcpy(&FaceNumber, &d_Face[pos], 4); pos += 4;

			for(int i = 0; i < FaceNumber; i ++)
			{
				pExtraData[dwExtraLen] = 0x08;							dwExtraLen += 1;	
				long DataLen;
				memcpy(&DataLen, &d_Face[pos], 4); pos += 4;
				sLen = DataLen;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2); dwExtraLen += 2;
				pos += 4; // skip reserved area
				memcpy(&pExtraData[dwExtraLen], &d_Face[pos], DataLen); dwExtraLen += DataLen;
				pos += DataLen;
			}
		}
	#endif
#endif
	*/
	USER_DATA * pUserData = rMain.m_pUser->GetUserWithID(UserID);

	/////////////////////////////////////////////////////////////////////////////////////////////////////
	// 지문 데이터 생성
	/////////////////////////////////////////////////////////////////////////////////////////////////////
	//if (up_ex.iris)
	{
		sprintf(szQuery, "WHERE L_UID = %d", UserID);
		retVal = theApp.udbMain.dbRecordRead("iUserIris", 1, szQuery, "B_Iris", COL_LVBINARY, d_Iris, sizeof d_Iris, &dwIrisLen);

		if (RSP_OK == retVal && dwIrisLen > 0)
		{
			int pos = 0;
			int IrisNumber = 0;
			int TotalLen = 0;
			int IrisType = 0;

			// IRIS_DATA 구조체 참고 
			memcpy(&TotalLen, &d_Iris[pos], 4); pos += 4; // total data length
			memcpy(&IrisType, &d_Iris[pos], 4); pos += 4; // Iris Type skip
			memcpy(&IrisNumber, &d_Iris[pos], 4); pos += 4;

			for (int i = 0; i < IrisNumber; i++)
			{
				pExtraData[dwExtraLen] = 0x0A;							dwExtraLen += 1;
				long DataLen;
				memcpy(&DataLen, &d_Iris[pos], 4); pos += 4;
				sLen = DataLen;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2); dwExtraLen += 2;
				pos += 4; // skip reserved area
				memcpy(&pExtraData[dwExtraLen], &d_Iris[pos], DataLen); dwExtraLen += DataLen;
				pos += DataLen;
			}
		}
	}

	sprintf(szQuery, "WHERE L_UID = %d", UserID);
	retVal = theApp.udbCmd.dbRecordRead("iUserFinger", 2, szQuery,
		"L_IsWideChar", COL_LONG, &d_IsWideChar, sizeof LONG, &dwLen,
		"B_TextFIR", COL_LVBINARY, d_Finger, sizeof d_Finger, &dwFingerLen);

	if(retVal == RSP_ERROR)
	{
		message_output(theApp.udbCmd.ErrorString("[R:iUserFinger] Fail to get download Finger Info.!!!"), UserID);
		bResult = false;
	}
	else
	{
		if(dwFingerLen > 0)
		{
			//TextFIR.TextFIR = (UCBioAPI_CHAR_PTR)malloc(dwFingerLen);
			TextFIR.IsWideChar = d_IsWideChar;
			TextFIR.TextFIR = (char*)d_Finger;
			//memcpy(TextFIR.TextFIR, d_Finger, dwFingerLen);

			InputFIR.Form = UCBioAPI_FIR_FORM_TEXTENCODE;
			InputFIR.InputFIR.TextFIR = &TextFIR;

			//DWORD dwRet = UCBioAPI_FIRToTemplate(rMain.m_hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			DWORD dwRet;
			if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) // UNION type (400)
				dwRet = UCBioAPI_FIRToTemplate(rMain.m_hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);
			else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
				dwRet = UCBioAPI_FIRToTemplate(rMain.m_hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE500);
			else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
				dwRet = UCBioAPI_FIRToTemplate(rMain.m_hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE600);
			else  // 기본 UNION Type
				dwRet = UCBioAPI_FIRToTemplate(rMain.m_hUCBioAPI, &InputFIR, &ExportData, UCBioAPI_TEMPLATE_TYPE_SIZE400);

			// 존재하는 손가락에 +1, 내려갈 손가락에 +1; 도합2가 되면 내려감, 1이면 존재하되 내려가지 않는 손가락
			char fpDown[10] = {0,}; // 손가락별 값([0]:오른엄지, [1]:오른검지..[4]오른소지, [5]왼엄지, [6]:왼검지..[9]:왼소지)
			int i;
			for(i=0; i<ExportData.FingerNum; i++)
			{
				if(ExportData.FingerInfo[i].FingerID > UCBioAPI_FINGER_ID_UNKNOWN && ExportData.FingerInfo[i].FingerID < UCBioAPI_FINGER_ID_MAX)
					fpDown[ExportData.FingerInfo[i].FingerID-1] = 1; //Finger ID ==> 1 ~ 10까지 가짐
				else // Finger ID 에러 상황임 ==> 에러표시후 패스
				{
					message_output("Finger ID Error.!!!!(MakeExtraData)", UserID);
				}
			}

			long fpCount = 0, fpIdx;
			for(i=0; i<10; i++)
			{
				fpIdx = theApp.m_sc.fingerOrder[i]-'0';
				if(fpIdx < 0 || fpIdx > 9) break;
				if(fpDown[fpIdx] == 1)  // 손가락 존재함
				{
					fpDown[fpIdx] ++;
					fpCount++;
					if(fpCount == theApp.m_sc.downFpNum) break;
				}
			}

			for(i =0; i < ExportData.FingerNum; i ++)
			{
				if(fpDown[ExportData.FingerInfo[i].FingerID-1] < 2) continue; // 다운로드 대상이 아님
				if(ExportData.FingerInfo[i].FingerID < UCBioAPI_FINGER_ID_RIGHT_THUMB || ExportData.FingerInfo[i].FingerID > UCBioAPI_FINGER_ID_LEFT_LITTLE) continue; // 1~10 범위 밖의 값은 skip

				pExtraData[dwExtraLen] = 1;							dwExtraLen += 1;
				sLen = ExportData.FingerInfo[i].TemplateInfo->Length*ExportData.SamplesPerFinger;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[0].Data, ExportData.FingerInfo[i].TemplateInfo[0].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[0].Length;
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[1].Data, ExportData.FingerInfo[i].TemplateInfo[1].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[1].Length;
				// 지문정보자료(6)추가하여 보냄(V-Terminal에서만 사용함)
				pExtraData[dwExtraLen] = 6;							dwExtraLen += 1;
				sLen = ExportData.FingerInfo[i].TemplateInfo->Length*ExportData.SamplesPerFinger + 4;
				memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
				pExtraData[dwExtraLen] = theApp.m_sc.TemplateFormat;	dwExtraLen += 1;		// 지문타입
				pExtraData[dwExtraLen] = ExportData.FingerInfo[i].FingerID;	dwExtraLen += 1; // 손가락종류
				pExtraData[dwExtraLen] = pUserData->UserInfo.DuressFinger[ExportData.FingerInfo[i].FingerID-1];	dwExtraLen += 1; // Duress Finger.이재우 2014-11-04
				pExtraData[dwExtraLen] = 0;							dwExtraLen += 1; //Dummy
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[0].Data, ExportData.FingerInfo[i].TemplateInfo[0].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[0].Length;
				memcpy(&pExtraData[dwExtraLen], ExportData.FingerInfo[i].TemplateInfo[1].Data, ExportData.FingerInfo[i].TemplateInfo[1].Length);	dwExtraLen += ExportData.FingerInfo[i].TemplateInfo[1].Length;
			}
			dwRet = UCBioAPI_FreeExportData(&ExportData);
		}
	}

	/////////////////////////////////////////////////////////////////////////////////////////////////////
	// Card 데이터 생성
	/////////////////////////////////////////////////////////////////////////////////////////////////////
	sprintf(szQuery, "WHERE L_UID = %d", UserID);
	retVal = theApp.udbCmd.dbFetchRead("iUserCard", 1, szQuery,
		"C_CardNum", COL_CHAR, d_Card, sizeof d_Card, &dwLen);
	while(retVal == RSP_OK)
	{
		memset(d_Card, 0, sizeof(d_Card));
		retVal = theApp.udbCmd.dbFetchGet();
		if(retVal == RSP_OK)
		{
			pExtraData[dwExtraLen] = 0x02;						dwExtraLen += 1;
			sLen = SIZE_CARDNUM; // Card 길이는 고정 24바이트 사용. 절대 수정 금지
			memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
			memcpy(&pExtraData[dwExtraLen], d_Card, sLen);		dwExtraLen += sLen;
			memset(d_Card, 0, sizeof(d_Card));
		}
	}
	if(retVal==RSP_ERROR)
	{
		message_output(theApp.udbCmd.ErrorString("[RF:iUserCard] Fail to get download Card.!!!"));
		bResult = false;
	}
	theApp.udbCmd.dbFetchEnd();

	/////////////////////////////////////////////////////////////////////////////////////////////////////
	// 사진 데이터 생성
	/////////////////////////////////////////////////////////////////////////////////////////////////////

	BYTE	d_picture[SIZE_PICTURE_BUFF];		long l_picture;

	memset(d_picture, 0, sizeof(d_picture)); l_picture = 0;
	sprintf(szQuery, "WHERE L_UID = %d", UserID);
	retVal = theApp.udbCmd.dbRecordRead("iUserPicture", 1, szQuery,
		"B_Picture", COL_LVBINARY, d_picture, sizeof d_picture, &l_picture);
	if(retVal == RSP_ERROR)
	{
		message_output(theApp.udbCmd.ErrorString("[R:iUserPicture] Fail to get download Picture.!!!"));
		bResult = false;
	}
	else
	{
		if(l_picture)
		{
			pExtraData[dwExtraLen] = 0x03;						dwExtraLen += 1;
			sLen = l_picture;
			memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
			memcpy(&pExtraData[dwExtraLen], d_picture, sLen);	dwExtraLen += sLen;
			memset(d_picture, 0, sizeof(d_picture));
		}
	}

	char d_usermsg[SIZE_MESSAGE+1] = {0,}; 
	// User Message 생성 ==> by kks
	sprintf(szQuery, "WHERE L_ID = %d", UserID);
	retVal = theApp.udbCmd.dbRecordRead("tUser", 1, szQuery,
			"C_UserMessage", COL_VCHAR, d_usermsg, sizeof(d_usermsg), &dwLen);
	if(retVal == RSP_ERROR)
	{
		message_output(theApp.udbCmd.ErrorString("[R:tUser] Fail to get download UserMessage.!!!"));
		bResult = false;
	}
	else
	{
		if(strlen(d_usermsg) > 0)
		{
			pExtraData[dwExtraLen] = 0x04;						dwExtraLen += 1; // UserMessage
			sLen = strlen(d_usermsg) + 1; // Null 포함
			memcpy(&pExtraData[dwExtraLen], &sLen, 2);			dwExtraLen += 2;
			memcpy(&pExtraData[dwExtraLen], d_usermsg, sLen);	dwExtraLen += sLen;
		}
	}




	//hwang: voip 
	long	d_voipused;						long l_voipused;
	long	d_dooropen;						long l_dooropen;
	long	d_autoanswer;					long l_autoanswer;
	long	d_enablemeta[2];				long l_enablemeta[2];	
	long	d_ringcount[2];					long l_ringcount[2];	
	char	d_loginid[2][20];				long l_loginid[2];	
	char	d_sipaddr[2][36];				long l_sipaddr[2];	
	char	d_post[SIZE_DEPTNAME];				long l_post;
	char	d_code[SIZE_DEPTNAME];				long l_code;

	
	memset(d_loginid[0], 0, sizeof(d_loginid[0]));
	memset(d_loginid[1], 0, sizeof(d_loginid[1]));
	memset(d_sipaddr[0], 0, sizeof(d_loginid[0]));
	memset(d_sipaddr[1], 0, sizeof(d_loginid[1]));
	memset(d_post, 0, sizeof(d_post));
	memset(d_code, 0, sizeof(d_code));

	sprintf(szQuery, "WHERE a.L_ID = %d and a.L_ID = b.L_UID and b.C_Post = c.c_code", UserID);
	retVal = theApp.udbCmd.dbRecordRead("tUser a, tEmploye b, cPost c", 13, szQuery,  		
			"a.L_VOIPUsed", COL_LONG, &d_voipused, sizeof(d_voipused), &l_voipused,
			"a.L_DoorOpen", COL_LONG, &d_dooropen, sizeof(d_dooropen), &l_dooropen,
			"a.L_AutoAnswer", COL_LONG, &d_autoanswer, sizeof(d_autoanswer), &l_autoanswer,
			"a.L_EnableMeta1", COL_LONG, &d_enablemeta[0], sizeof(d_enablemeta[0]), &l_enablemeta[0],
			"a.L_RingCount1", COL_LONG, &d_ringcount[0], sizeof(d_ringcount[0]), &l_ringcount[0],
			"a.C_LoginID1", COL_VCHAR, d_loginid[0], sizeof(d_loginid[0]), &l_loginid[0],
			"a.C_SipAddr1", COL_VCHAR, d_sipaddr[0], sizeof(d_sipaddr[0]), &l_sipaddr[0],
			"a.L_EnableMeta2", COL_LONG, &d_enablemeta[1], sizeof(LONG), &l_enablemeta[1],
			"a.L_RingCount2", COL_LONG, &d_ringcount[1], sizeof(LONG), &l_ringcount[1],
			"a.C_LoginID2", COL_VCHAR, d_loginid[1], sizeof(d_loginid[1]), &l_loginid[1],
			"a.C_SipAddr2", COL_VCHAR, d_sipaddr[1], sizeof(d_sipaddr[1]), &l_sipaddr[1],
			"c.c_name", COL_VCHAR, d_post, sizeof(d_post), &l_post,
			"c.c_code", COL_VCHAR, d_code, sizeof(d_code), &l_code);	
	
	if(retVal == RSP_ERROR)
	{
		message_output(theApp.udbCmd.ErrorString("[R:tUser] Fail to get download VoipInfo.!!!"));
		bResult = false;
	}
	else
	{
		if( d_voipused == 0 || d_voipused == 1)
		{
			VOIPDATA_USER_DATA voipdata_user_data;
			voipdata_user_data.header.version[0] = 0;
			voipdata_user_data.header.version[1] = 1;
			
			voipdata_user_data.header.size = sizeof(VOIPDATA_USER_INFO);
			voipdata_user_data.user_info.Property.permission = NULL;
			int nLen = sizeof(VOIPDATA_USER_DATA);
			
			//permission
			if(d_voipused > 0)
				voipdata_user_data.user_info.Property.permission |= VOIPDATA_PERMISSION_FLAG_ENABLE;		
			if(d_autoanswer > 0)
				voipdata_user_data.user_info.Property.permission |= VOIPDATA_PERMISSION_FLAG_AUTOANSWER;
			if(d_dooropen > 0)
				voipdata_user_data.user_info.Property.permission |= VOIPDATA_PERMISSION_FLAG_DOOROPEN;
			//Reserved
			memset(voipdata_user_data.user_info.Property.reserved, 0x00, sizeof(voipdata_user_data.user_info.Property.reserved));
			
			//department name
			memset(voipdata_user_data.user_info.Property.department, 0x00, SIZE_DEPTNAME);
			memcpy(&voipdata_user_data.user_info.Property.department, &d_post, SIZE_DEPTNAME);
			
			
			/*
			for(int j = 0; j < 4; j++)
			{		
			voipdata_user_data.user_info.Property.department_code[j] = d_code[j];
			}
			*/
			memcpy(voipdata_user_data.user_info.Property.department_code, d_code, SIZE_CODE4);
			
			for(int i = 0; i < 2; i++)
			{
				//meta
				memset(voipdata_user_data.user_info.Addr[i].meta, 0, sizeof(voipdata_user_data.user_info.Addr[i].meta));
				if(d_enablemeta[i] > 0)
					voipdata_user_data.user_info.Addr[i].meta[0] = 0;
				if(d_ringcount[i] > 0)
					voipdata_user_data.user_info.Addr[i].meta[1] = d_ringcount[i];
				//login id 1
				memset(voipdata_user_data.user_info.Addr[i].logon_id, 0, sizeof(voipdata_user_data.user_info.Addr[i].logon_id));
				if(strlen(d_loginid[i]) > 0)
					memcpy(&voipdata_user_data.user_info.Addr[i].logon_id, d_loginid[i], strlen(d_loginid[i]));
				
				//sip addr
				memset(voipdata_user_data.user_info.Addr[i].sip_addr, 0, sizeof(voipdata_user_data.user_info.Addr[i].sip_addr));
				if(strlen(d_sipaddr[i]) > 0)
					memcpy(&voipdata_user_data.user_info.Addr[i].sip_addr, d_sipaddr[i], strlen(d_sipaddr[i]));
			}
			
			pExtraData[dwExtraLen] = 0x07;									dwExtraLen += 1;		
			memcpy(&pExtraData[dwExtraLen], &nLen, 2);						dwExtraLen += 2;
			memcpy(&pExtraData[dwExtraLen], &voipdata_user_data, nLen);		dwExtraLen += nLen;
		}
	}

	//Mobile Key	
	char	d_countrycode[SIZE_COUNTRYCODE + 1] = {0,};			long l_countrycode;	
	char	d_mobilephone[SIZE_MOBILEPHONE + 1] = {0,};			long l_mobilephone;
	long    d_issuecount = 0;									long l_issuecount;
 	byte	d_uuid[SIZE_UUID] = {0,};							long l_uuid;

	sprintf(szQuery, "On (a.L_ID = b.L_UID) where a.L_ID = %d", UserID);
	retVal = theApp.udbMain.dbRecordRead("tUser a left outer join iUserMobilekey b", 4, szQuery,
		"b.C_CountryCode", COL_VCHAR, d_countrycode, sizeof(d_countrycode), &l_countrycode,						
		"b.L_IssueCount", COL_LONG, &d_issuecount, sizeof(d_issuecount), &l_issuecount,
		"b.C_MobilePhone", COL_VCHAR, d_mobilephone, sizeof(d_mobilephone), &l_mobilephone,
 		"b.B_UUID", COL_LVBINARY, d_uuid, sizeof(d_uuid), &l_uuid);
	
	if(retVal == RSP_OK)
	{
		//Mobile Key
		//			if(strlen(d_uuid) > 0)
		if(d_uuid != NULL)
		{	
			int nLen;
			PK_MKEY_INFO pkMobilekeyInfo;
			memset(&pkMobilekeyInfo, 0x00, sizeof(pkMobilekeyInfo));
			
			memcpy(&pkMobilekeyInfo.phone_info.country_code, &d_countrycode, sizeof(pkMobilekeyInfo.phone_info.country_code));
			memcpy(&pkMobilekeyInfo.phone_info.phone_num, &d_mobilephone, sizeof(pkMobilekeyInfo.phone_info.phone_num));
			pkMobilekeyInfo.issue_count = d_issuecount;
			memcpy(&pkMobilekeyInfo.uuid, &d_uuid, sizeof(pkMobilekeyInfo.uuid));
			
			pExtraData[dwExtraLen] = 0x0B;										dwExtraLen += 1;
			nLen = sizeof(PK_MKEY_INFO);
			memcpy(&pExtraData[dwExtraLen], &nLen, 2);							dwExtraLen += 2;
			memcpy(&pExtraData[dwExtraLen], &pkMobilekeyInfo, nLen);	dwExtraLen += nLen;		
		}
	}
	else
	{
		message_output(theApp.udbCmd.ErrorString("[R:tUser a left outer join iUserMobilekey b] Fail to get download MobileKeyInfo.!!!"));
		bResult = false;
	}

	if(bResult) return dwExtraLen;
	else return (-1);
}

int MakeFaceData(long UserID, PK_USER_INFO* pUserInfo, BYTE* pExtraData)
{
	char    szQuery[1024];
	DWORD	dwError=0;
	DWORD	dwExtraLen=0;
	DWORD   dwLen=0, dwFaceLen=0;
	SHORT	sLen=0;
	BYTE    d_Face[SIZE_FACE];			//long    l_Face;

	// 얼굴 데이터 가져오기
	sprintf(szQuery, "WHERE L_UID = %d", UserID);
	dwError = theApp.udbCmd.dbRecordRead("iUserFace", 1, szQuery, "B_Face", COL_LVBINARY, d_Face, sizeof d_Face, &dwFaceLen);
	
	//if(RSP_OK == dwError && dwFaceLen > 0 && pUserInfo->AuthTypeEx > 13)
	if(RSP_OK == dwError && dwFaceLen > 0)
	{
		int pos = 0;
		int FaceNumber = 0;
		int TotalLen = 0;
		int FaceType = 0;

		// FACE_DATA 구조체 참고 
		memcpy(&TotalLen, &d_Face[pos], 4); pos += 4; // total data length
		memcpy(&FaceType, &d_Face[pos], 4); pos += 4; // Face Type skip
		memcpy(&FaceNumber, &d_Face[pos], 4); pos += 4;

		for(int i = 0; i < FaceNumber; i ++)
		{
			pExtraData[dwExtraLen] = 0x08;							dwExtraLen += 1;	
			long DataLen;
			memcpy(&DataLen, &d_Face[pos], 4); pos += 4;
			sLen = DataLen;
			memcpy(&pExtraData[dwExtraLen], &sLen, 2); dwExtraLen += 2;
			pos += 4; // skip reserved area
			memcpy(&pExtraData[dwExtraLen], &d_Face[pos], DataLen); dwExtraLen += DataLen;
			pos += DataLen;
		}
	}

	return dwExtraLen;
}

bool CheckValidUser(long uid, LPCSTR accessGroup, long tid)
{
	if(!strncmp(accessGroup, NONE_DEFINED, SIZE_CODE4)) return TRUE;  // 미지정자는 모든 단말기에 대해 인증가능
	if(!strcmp(accessGroup, "")) return TRUE;  // NULL로 미지정된 사용자도 추가로 보냄
	
	bool bResult = FALSE;
	BYTE retVal;
	CString strQuery;
	long	d_tid, l_tid;
	// 단말기 Admin 체크
	strQuery.Format("where L_UID = %d and L_TID = %d", uid, tid);
	retVal = theApp.udbCmd.dbRecordRead("iTerminalAdmin", 1, strQuery,
		"L_TID", COL_LONG, &d_tid, sizeof(LONG), &l_tid);
	if(retVal == RSP_OK)
	{
		bResult = TRUE;
		return TRUE;
	}

	strQuery.Format("where a.C_Code = '%s' and a.L_Type = 1 and a.C_AccessCode = b.C_Code", accessGroup);
	retVal = theApp.udbCmd.dbFetchRead("iAccessGroup a, iAccessArea b", 1, strQuery,
				"b.L_TID", COL_LONG, &d_tid, sizeof LONG, &l_tid);
	while(retVal == RSP_OK)
	{
		retVal = theApp.udbCmd.dbFetchGet();
		if(retVal == RSP_OK)
		{
			if(tid == d_tid)
			{
				bResult = TRUE;
				break;
			}
		}
	}
	retVal = theApp.udbCmd.dbFetchEnd();
	return bResult;
}

bool IsErrorCode(BYTE* pErrorCode, long ErrorCode)
{
	char szErrorCode[5];
	sprintf(szErrorCode, "%04d", ErrorCode);
	if(!strncmp((char*)pErrorCode, szErrorCode, LEN_ERRORCODE)) return true;
	else return false;
}

// diff < 0 : 이전날짜, diff > 0 : 이후날짜
CString GetDiffDate(LPCSTR sDate, int diff)
{
	char sDest[10];
	GetDiffDate(sDest, sDate, diff);
	CString	str = sDest;
	return str;
}

void GetDiffDate(char *dDate, LPCSTR sDate, int diff)
{
	COleDateTime	tTime1, tTime2;
	tTime1.SetDateTime(StrToVal((BYTE*)&sDate[0], 4, 10), StrToVal((BYTE*)&sDate[4], 2, 10), StrToVal((BYTE*)&sDate[6], 2, 10), 0, 0, 0); 
	COleDateTimeSpan	tSpan(diff, 0, 0, 0);
	tTime2 = tTime1 + tSpan;
	sprintf(dDate, "%04d%02d%02d", tTime2.GetYear(), tTime2.GetMonth(), tTime2.GetDay());
}

// 0:체크없음 기타:초단위 체크
void WatchDog_Enable(bool fEnable)
{
	if(fEnable) // 사용함
	{
		theApp.WriteProfileString("UNIS_WATCHDOG", "WatchDog_Enable", "T");
	}
	else // 사용안함
	{
		theApp.WriteProfileString("UNIS_WATCHDOG", "WatchDog_Enable", "F");
	}
}

void WatchDog_Check()
{
	SYSTEMTIME	st;
	GetLocalTime(&st);

	CString str;
	str.Format("%04d-%02d-%02d %02d:%02d:%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);

	theApp.WriteProfileString("UNIS_WATCHDOG", "WatchDog_MainFrame", str);
}

void BroadcastClientModify(CMainFrame& rMain, long jobClass, long jobType, long id, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2, long ClientID)
{
	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK; // Mark
	bh.Command = CMD_BROADCAST_SYNCH_DATA; // Broadcast
	bh.ClientID = ClientID;	// System
	bh.Param1 = jobClass;
	bh.Param2 = jobType;
	memcpy(bh.Param3, &id, sizeof(id));
	if(up1) memcpy(&bh.Param3[4], up1, sizeof(CHANGED_USERDATA_PROPERTY_1));
	else bh.Param3[4] = 0;
	if(up2) memcpy(&bh.Param3[5], up2, sizeof(CHANGED_USERDATA_PROPERTY_2));
	else bh.Param3[5] = 0;
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;
	
	rMain.m_pClientPool->SendToAllClient((BYTE*)&bh, LEN_HEADER, 0);
}
void BroadcastClientModify(CMainFrame& rMain, long jobClass, long jobType, long id, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2, BYTE* pExtraData, int ExtraLen)
{
	if(pExtraData == NULL || ExtraLen == 0) return;

	// 2015.10.20 이재우. 
	// UNIS v4.0에서 사용자의 위치(Passback Status)를 표시하기 위해 ExtraData에 Passback Status 값을 함께 보낸다.
	// ExtraData에 보내는 이유는 클라이언트에서 데이터베이스 접근을 최소화 하기 위함.

	char Data[4096]={0,};
	memset(Data, 0, sizeof Data);

	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK; // Mark
	bh.Command = CMD_BROADCAST_SYNCH_DATA; // Broadcast
	bh.ClientID = 0;	// System
	bh.Param1 = jobClass;
	bh.Param2 = jobType;
	memcpy(bh.Param3, &id, sizeof(id));
	if(up1) memcpy(&bh.Param3[4], up1, sizeof(CHANGED_USERDATA_PROPERTY_1));
	else bh.Param3[4] = 0;
	if(up2) memcpy(&bh.Param3[5], up2, sizeof(CHANGED_USERDATA_PROPERTY_2));
	else bh.Param3[5] = 0;

	bh.ExtraDataLen = 0;
	bh.ExtraCheckSum = 0;
	if(pExtraData != NULL && ExtraLen > 0)
	{
		bh.ExtraDataLen = ExtraLen;
		memcpy(&Data[LEN_HEADER], pExtraData, ExtraLen);
	}
	
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = GetExtraCheckSum(pExtraData, ExtraLen);

	memcpy(Data, &bh, LEN_HEADER);
	
	rMain.m_pClientPool->SendToAllClient((BYTE*)Data, LEN_HEADER+bh.ExtraDataLen, 0);
}

void BroadcastClientModify(CMainFrame& rMain, long jobClass, long jobType, LPCSTR strCode, CHANGED_USERDATA_PROPERTY_1* up1, CHANGED_USERDATA_PROPERTY_2* up2)
{
	PACKET_HEADER	bh;
	memset(&bh, 0x00, LEN_HEADER);
	bh.Start = START_MARK; // Mark
	bh.Command = 0xD0; // Broadcast
	bh.ClientID = 0;	// System
	bh.Param1 = jobClass;
	bh.Param2 = jobType;
	memcpy(bh.Param3, strCode, max(4, strlen(strCode))); // 4byte 까지만 넣음 ==> by kks
	if(up1) memcpy(&bh.Param3[4], up1, sizeof(CHANGED_USERDATA_PROPERTY_1));
	else bh.Param3[4] = 0;
	if(up2) memcpy(&bh.Param3[5], up2, sizeof(CHANGED_USERDATA_PROPERTY_2));
	else bh.Param3[5] = 0;
	bh.ExtraDataLen = 0;
	bh.HeaderCheckSum = GetHeaderCheckSum((BYTE*)&bh);
	bh.ExtraCheckSum = 0;

	rMain.m_pClientPool->SendToAllClient((BYTE*)&bh, LEN_HEADER, 0);
}

// TM2 - TM1 ==> second
double GetDiffSeconds(LPCSTR strTM2, LPCSTR strTM1)
{
	if(strlen(strTM2) < 14 || strlen(strTM1) < 14) return 0;
	CString str;
	CTime tm2, tm1;
	CTimeSpan tSpan;

	int yy, mo, dd, hh, mi, ss;

	str = strTM2;
	yy = atoi(str.Mid(0, 4));
	mo = atoi(str.Mid(4, 2));
	dd = atoi(str.Mid(6, 2));
	hh = atoi(str.Mid(8, 2));
	mi = atoi(str.Mid(10, 2));
	ss = atoi(str.Mid(12, 2));
	tm2 = CTime(yy,mo,dd, hh, mi, ss);

	str = strTM1;
	yy = atoi(str.Mid(0, 4));
	mo = atoi(str.Mid(4, 2));
	dd = atoi(str.Mid(6, 2));
	hh = atoi(str.Mid(8, 2));
	mi = atoi(str.Mid(10, 2));
	ss = atoi(str.Mid(12, 2));
	tm1 = CTime(yy,mo,dd,hh,mi,ss);

	tSpan = tm2 - tm1;
	dd = tSpan.GetDays();
	hh = tSpan.GetHours();
	mi = tSpan.GetMinutes();
	ss = tSpan.GetSeconds();
	
	return tSpan.GetTotalSeconds();
}

void InitializeGCS(long idx, LPCSTR strName)
{
	InitializeCriticalSection(&theApp.gcs[idx].cs);
	strcpy(theApp.gcs[idx].szName, strName);
	strcpy(theApp.gcs[idx].szEnter, "");
	theApp.gcs[idx].tmEnter = 0;
}

void DeleteGCS(long idx)
{
	strcpy(theApp.gcs[idx].szName, "");
	strcpy(theApp.gcs[idx].szEnter, "");
	theApp.gcs[idx].tmEnter = 0;
	DeleteCriticalSection(&theApp.gcs[idx].cs);	
}

void EnterGCS(long idx, LPCSTR strEnter)
{
	EnterCriticalSection(&theApp.gcs[idx].cs);
	strcpy(theApp.gcs[idx].szEnter, strEnter);
	theApp.gcs[idx].tmEnter = GetTickCount();
	if(theApp.gcs[idx].tmEnter == 0) theApp.gcs[idx].tmEnter = 1;
}

void LeaveGCS(long idx)
{
	strcpy(theApp.gcs[idx].szEnter, "");
	theApp.gcs[idx].tmEnter = 0;
	LeaveCriticalSection(&theApp.gcs[idx].cs);
}

void CheckGCS(LPCSTR strThread)
{
	DWORD cur = GetTickCount(); if(cur == 0) cur = 1;

	// Check Client Socket Holding (Timeout = 5초)
	if(theApp.cSocket.hSocket != INVALID_SOCKET && theApp.cSocket.tmEnter != 0)
	{
		if(theApp.cSocket.tmEnter < cur)
		{
			if((cur - theApp.cSocket.tmEnter) > 5000) // 5초간 Holding
			{
				message_output("[SEND_TIMEOUT] Client Socket Holding.!!!");
				closesocket(theApp.cSocket.hSocket); // Socket 강제 종료
				theApp.cSocket.tmEnter = 0;
				theApp.cSocket.hSocket = INVALID_SOCKET;
				LeaveCriticalSection(&theApp.cSocket.cs);		// by cider 2017.10.31
			}
		}
		else theApp.cSocket.tmEnter = cur; // 시각 한바퀴 회전한 경우 현재시각으로 설정
	}
	// Check Terminal Socket Holding (Timeout = 5초)
	if(theApp.tSocket.hSocket != INVALID_SOCKET && theApp.tSocket.tmEnter != 0)
	{
		if(theApp.tSocket.tmEnter < cur)
		{
			if((cur - theApp.tSocket.tmEnter) > 5000) // 5초간 Holding
			{
				message_output("[SEND_TIMEOUT] Terminal Socket Holding.!!!");
				closesocket(theApp.tSocket.hSocket); // Socket 강제 종료
				theApp.tSocket.tmEnter = 0;
				theApp.tSocket.hSocket = INVALID_SOCKET;
				LeaveCriticalSection(&theApp.tSocket.cs);	// by cider 2017.10.31
			}
		}
		else theApp.tSocket.tmEnter = cur; // 시각 한바퀴 회전한 경우 현재시각으로 설정
	}
	
	for(int i=0; i < GCS_TOTALCOUNT; i++)
	{
		if(theApp.gcs[i].tmEnter > 0)
		{
			if(theApp.gcs[i].tmEnter < cur)
			{
				if((cur - theApp.gcs[i].tmEnter) > 1000 * 60) // 1분간 Holding
				{
					message_output("[GCS_Error] Crititcal_Section_Holding.!!!", theApp.gcs[i].szName, theApp.gcs[i].szEnter, strThread);
					LeaveGCS(i); // LeaveCriticalSection
				}
			}
			else theApp.gcs[i].tmEnter = cur; // 시각 한바퀴 회전한 경우 현재시각으로 설정
		}
		i++;
	}
}

bool IsOverBlockingTime(long uid, TIME_INFO ti)
{
	bool bResult = true;

	CString strQ;
	char sDate[10] = {0,};
	char sTime[10] = {0,};
	long	len;

	strQ.Format(" where L_UID = %d and L_Result = 0 order by C_Date desc, C_Time desc", uid); // 가장 최근 성공한 자료 읽음
	BYTE retVal = theApp.udbLog.dbRecordRead("tEnter", 2, strQ,
					"C_Date", COL_VCHAR, sDate, sizeof(sDate), &len,
					"C_Time", COL_VCHAR, sTime, sizeof(sTime), &len);
	if(retVal == RSP_OK) // 시간 체크
	{
		COleDateTime	tm;
		tm.SetDateTime(ti.year, ti.mon, ti.day, ti.hour, ti.min, ti.sec);
		COleDateTimeSpan	tSpan(0, 0, 0, theApp.m_sc.blockingTime);
		tm = tm - tSpan;
		CString strTime; // 비교타임(마지막 시각이 이시간이전이어야 함)
		strTime.Format("%04d%02d%02d%02d%02d%02d", tm.GetYear(), tm.GetMonth(), tm.GetDay(), tm.GetHour(), tm.GetMinute(), tm.GetSecond());

		CString strLast;
		strLast.Format("%s%s", sDate, sTime);
		if(strLast < strTime) bResult = true;
		else bResult = false;
	}
	else if(retVal == RSP_NODATA) // 자료없음 ==> 무조건 성공
	{
		bResult = true;
	}
	else // Error ==> 무조건 실패
	{
		message_output(theApp.udbLog.ErrorString("[R:tEnter] Fail to get last verified time.!!!"), uid);
		bResult = false;
	}
	return bResult;
}

long GetUserCountAfterDate(LPCSTR strDate)
{
	long nCount = 0;

	CString strQ;
	strQ.Format("where C_RegDate >= '%s'", strDate);
	BYTE retVal = theApp.udbMain.dbGetRecordCount("tUser", strQ, &nCount);
	if(retVal != RSP_OK)
	{
		message_output(theApp.udbMain.ErrorString("[R:tUser] Fail to get User Count after date.!!!"), strDate);
		nCount = -1;
	}
	return nCount;
}

int ParsingACUAlarmString(LPCSTR pszData, ALARM_DATA* pData)
{
	char szEvent[SIZE_ACU_ALARM_DATA+1]={0,}; 
	memcpy(szEvent, pszData, SIZE_ACU_ALARM_DATA);

	if(strlen(szEvent) == SIZE_ACU_ALARM_DATA)
	{
		CString str(szEvent);
		pData->Account = atoi(str.Left(4));
		pData->Qualifier = atoi(str.Mid(6, 1));
		pData->Event = atoi(str.Mid(7, 3));
		pData->Partition = atoi(str.Mid(10,2));
		pData->TargetID = atoi(str.Mid(12,3));
		memcpy(pData->Source, pszData, SIZE_ACU_ALARM_DATA);
	}
	else
	{
		// Invalid data
		memset(pData, 0, sizeof(ALARM_DATA));
	}

	//memcpy(&pData->time, pkData->time, sizeof(TIME_INFO));
	return true; // true
}

int GetACUAlarmLogClass(int EventCode)
{
	int logClass = 0;

	if(EventCode >= 100 && EventCode <= 102)
		logClass = 100; // Medical Alarm
	else if(EventCode >= 110 && EventCode <= 118)
		logClass = 110; // Fire Alarm
	else if(EventCode >= 120 && EventCode <= 125)
		logClass = 120; // Panic Alarm
	else if(EventCode >= 130 && EventCode <= 139)
		logClass = 130; // Burglar Alarm
	else if(EventCode >= 140 && EventCode <= 147)
		logClass = 140; // General Alarm
	else if(EventCode >= 150 && EventCode <= 169)
		logClass = 150; // 24H Non-Burglary
	else if(EventCode >= 200 && EventCode <= 206)
		logClass = 200; // Fire Supervisory
	else if(EventCode >= 300 && EventCode <= 316)
		logClass = 300; // System Trouble
	else if(EventCode >= 320 && EventCode <= 327)
		logClass = 320; // Sounder/Relay Troubles
	else if(EventCode >= 330 && EventCode <= 345)
		logClass = 330; // System Peripheral Trouble
	else if(EventCode >= 350 && EventCode <= 357)
		logClass = 350; // Communication Troubles
	else if(EventCode >= 370 && EventCode <= 378)
		logClass = 370; // Protection Loop Trouble
	else if(EventCode >= 380 && EventCode <= 393)
		logClass = 380; // Sensor Trouble
	
	else if((EventCode >= 400 && EventCode <= 409) || (EventCode >= 435 && EventCode <= 466))
		logClass = 400; // Open/Close
	else if(EventCode >= 411 && EventCode <= 416)
		logClass = 411; // Remote Access
	else if(EventCode >= 421 && EventCode <= 434)
		logClass = 421; // Access Control
	else if(EventCode >= 500 && EventCode <= 501)
		logClass = 501; // System Disable
	else if(EventCode >= 520 && EventCode <= 527)
		logClass = 520; // Sounder/Relay Disable
	else if(EventCode >= 531 && EventCode <= 532)
		logClass = 531; // System Peripheral Disable
	else if(EventCode >= 551 && EventCode <= 553)
		logClass = 551; // Communication Disable
	else if(EventCode >= 570 && EventCode <= 579)
		logClass = 570; // Bypass
	else if(EventCode >= 601 && EventCode <= 616)
		logClass = 601; // Test/Misc.
	else if(EventCode >= 621 && EventCode <= 628)
		logClass = 621; // Event Log.
	else if(EventCode >= 630 && EventCode <= 632)
		logClass = 630; // Scheduling
	else if(EventCode >= 641 && EventCode <= 642)
		logClass = 641; // Personnel Monitoring.
	else if((EventCode >= 651 && EventCode <= 651) || (EventCode >= 750 && EventCode <= 789))
		logClass = 651; // Special Codes.
	else if(EventCode >= 700 && EventCode <= 800)
		logClass = 700; // Expand	
	else if(EventCode >= 654 && EventCode <= 962)
		logClass = 654; // Miscellaneous.
	else if(EventCode >= 999 && EventCode <= 999)
		logClass = 999; // Miscellaneous.
	return logClass;
}
/*
CString GetMacAddress(CString sNetBiosName)
{
    ASTAT Adapter;
	
    NCB ncb;
    UCHAR uRetCode;
	
    memset(&ncb, 0, sizeof(ncb));
    ncb.ncb_command = NCBRESET;
    ncb.ncb_lana_num = 0;
	
    uRetCode = Netbios(&ncb);
	
    memset(&ncb, 0, sizeof(ncb));
    ncb.ncb_command = NCBASTAT;
    ncb.ncb_lana_num = 0;
	
    sNetBiosName.MakeUpper();
	
    FillMemory(ncb.ncb_callname, NCBNAMSZ - 1, 0x20);
	
    strcpy((char *)ncb.ncb_callname, (LPCTSTR) sNetBiosName);
	
    ncb.ncb_callname[sNetBiosName.GetLength()] = 0x20;
    ncb.ncb_callname[NCBNAMSZ] = 0x0;
	
    ncb.ncb_buffer = (unsigned char *) &Adapter;
    ncb.ncb_length = sizeof(Adapter);
	
    uRetCode = Netbios(&ncb);
    
    CString sMacAddress;
	
    if (uRetCode == 0)
    {
		sMacAddress.Format(_T("%02x%02x%02x%02x%02x%02x"),
			Adapter.adapt.adapter_address[0],
            Adapter.adapt.adapter_address[1],
            Adapter.adapt.adapter_address[2],
            Adapter.adapt.adapter_address[3],
            Adapter.adapt.adapter_address[4],
            Adapter.adapt.adapter_address[5]);
    }
    return sMacAddress;
}
*/

// 3일짜리 분값을 전날00:00기준으로 날짜시각처리(-00:00에서 +23:59까지)
CString ConvDHHMMfromMinute(long tm)
{
	CString	str;
	str.GetBuffer(10);
	ConvDHHMMfromMinute(str.GetBuffer(0), tm);
	return str;
}

bool ConvDHHMMfromMinute(char *str, long tm)
{
	char	date;
	if(tm < 0 || tm >= 4320)
	{
		sprintf(str, "#--:--");
		return false;
	}

	if(tm < 1440)
	{
		date = '-';
	}
	else if(tm < 2880)
	{
		date = ' ';
		tm = tm - 1440;
	}
	else
	{
		date = '+';
		tm = tm - 2880;
	}
	long	hh = tm / 60;
	long	mm = tm % 60;
	sprintf(str, "%c%02d:%02d", date, hh, mm);
	return true;
}

__int64 GetFolderSize(CString strPath)
{
    CFileFind finder;

    BOOL bWorking = finder.FindFile(strPath);

    if(!bWorking)
    {
        return FALSE;
    } 

    __int64 nTotalSize = 0;
    CString strFilePath;
    while(bWorking)
    {
        bWorking = finder.FindNextFile(); 

        // 폴더
        if( finder.IsDirectory() && !finder.IsDots() )
        {
            strFilePath = finder.GetFilePath(); // Full Path
            strFilePath += "\\*.*";
            nTotalSize += GetFolderSize(strFilePath);
        }
        // 파일
        else if(!finder.IsDirectory() && !finder.IsDots() )
        {
            strFilePath = finder.GetFilePath(); // Full Path
            nTotalSize += finder.GetLength();
        }
    } 

    return nTotalSize;
}

BOOL SafeTerminateProcess(HANDLE hProcess, UINT uExitCode)
{
	DWORD dwTID, dwCode, dwErr = 0;	
    HANDLE hProcessDup = INVALID_HANDLE_VALUE;	
    HANDLE hRT = NULL;	
    HINSTANCE hKernel = GetModuleHandle("Kernel32");    
	
    BOOL bSuccess = FALSE;	
    BOOL bDup = DuplicateHandle(GetCurrentProcess(), 		
		hProcess, 		
		GetCurrentProcess(), 		
		&hProcessDup, 		
		PROCESS_ALL_ACCESS, 		
		FALSE, 		
		0);
	
    if ( GetExitCodeProcess((bDup) ? hProcessDup : hProcess, &dwCode) 		
		&& (dwCode == STILL_ACTIVE) )		
    {		
		FARPROC pfnExitProc;		
		pfnExitProc = GetProcAddress(hKernel, "ExitProcess");		
		hRT = CreateRemoteThread((bDup) ? hProcessDup : hProcess, 			
			NULL, 			
			0, 			
			(LPTHREAD_START_ROUTINE)pfnExitProc,			
			(PVOID)uExitCode, 0, &dwTID);		
		if ( hRT == NULL ) dwErr = GetLastError();		
    }
	
    else 		
    {		
		dwErr = ERROR_PROCESS_ABORTED;		
	}
	
	if ( hRT )		
    {		
        WaitForSingleObject((bDup) ? hProcessDup : hProcess, INFINITE);		
        CloseHandle(hRT);		
        bSuccess = TRUE;		
    }
	
    if ( bDup ) 		
		CloseHandle(hProcessDup);
	
    if ( !bSuccess )		
		SetLastError(dwErr);    
	
	return bSuccess;	
}


BOOL FindProcess(LPSTR pProcessName)
{
	BOOL			bRet = FALSE;
	CREATESNAPSHOT	CreateToolhelp32Snapshot; 
	PROCESSWALK		Process32First; 
	PROCESSWALK		Process32Next; 
	HANDLE kernel = NULL;
	HANDLE snapshot = NULL;
	PROCESSENTRY32 proc;

	kernel = GetModuleHandle("KERNEL32.DLL");
	if(kernel == NULL) 
		return FALSE;

	CreateToolhelp32Snapshot = (CREATESNAPSHOT)GetProcAddress((HINSTANCE)kernel, "CreateToolhelp32Snapshot"); 
	Process32First = (PROCESSWALK)GetProcAddress((HINSTANCE)kernel, "Process32First"); 
	Process32Next  = (PROCESSWALK)GetProcAddress((HINSTANCE)kernel, "Process32Next"); 

	if (NULL == CreateToolhelp32Snapshot || NULL == Process32First || NULL == Process32Next)
	{
		return bRet;
	}

	proc.dwSize = sizeof(proc);

	snapshot = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);

	Process32First(snapshot, &proc);

	do
	{
		CString exeFile = proc.szExeFile;
		exeFile.MakeLower();

		//if(exeFile.Find(pProcessName) != -1)
		if(stricmp(exeFile, pProcessName) == 0)
		{
			//bRet = proc.th32ProcessID;
			bRet = TRUE;
			break;
		}
		/*
		else if(exeFile.Find("fpserver.exe") != -1)
		{
			bRet = TRUE;
			m_pId = proc.th32ProcessID;
		}
		*/

	} while (Process32Next(snapshot, &proc) == TRUE);

	CloseHandle(snapshot);

	return bRet;
}

UCBioAPI_RETURN AddFIRToFastSearchEngine(
                 UCBioAPI_HANDLE                    hHandle, 
                 const UCBioAPI_INPUT_FIR_PTR       pInputFIR,
                 UCBioAPI_UINT32                    nUserID,
                 UCBioAPI_FASTSEARCH_SAMPLE_INFO_PTR pSampleInfo)
{

/* Finger ID 정의 (정상인 경우 1..10)
#define UCBioAPI_FINGER_ID_UNKNOWN           	(0)
#define UCBioAPI_FINGER_ID_RIGHT_THUMB       	(1)
#define UCBioAPI_FINGER_ID_RIGHT_INDEX       	(2)
#define UCBioAPI_FINGER_ID_RIGHT_MIDDLE      	(3)
#define UCBioAPI_FINGER_ID_RIGHT_RING        	(4)
#define UCBioAPI_FINGER_ID_RIGHT_LITTLE      	(5)
#define UCBioAPI_FINGER_ID_LEFT_THUMB        	(6)
#define UCBioAPI_FINGER_ID_LEFT_INDEX        	(7)
#define UCBioAPI_FINGER_ID_LEFT_MIDDLE       	(8)
#define UCBioAPI_FINGER_ID_LEFT_RING         	(9)
#define UCBioAPI_FINGER_ID_LEFT_LITTLE       	(10)
#define UCBioAPI_FINGER_ID_MAX               	(11)
*/
	bool bResult = true;
	UCBioAPI_RETURN ret;
	UCBioAPI_EXPORT_DATA orgExport; memset(&orgExport, 0, sizeof(orgExport));

	if(theApp.m_sc.downFpNum > 0 && theApp.m_sc.downFpNum < 10)
	{
		// 단말로 다운로드 될 대상의 지문만 인증에서 사용됨 ==> 다운로드 대상 지문특징점으로 FIR 생성하여 FastSearchDB 추가함

		//DWORD dwRet = UCBioAPI_FIRToTemplate(hHandle, pInputFIR, &orgExport, UCBioAPI_TEMPLATE_TYPE_SIZE400);
		DWORD dwRet;
		if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) // UNION type (400)
			dwRet = UCBioAPI_FIRToTemplate(hHandle, pInputFIR, &orgExport, UCBioAPI_TEMPLATE_TYPE_SIZE400);
		else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) // ISO Standard (500)
			dwRet = UCBioAPI_FIRToTemplate(hHandle, pInputFIR, &orgExport, UCBioAPI_TEMPLATE_TYPE_SIZE500);
		else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) // ISO Extend (600)
			dwRet = UCBioAPI_FIRToTemplate(hHandle, pInputFIR, &orgExport, UCBioAPI_TEMPLATE_TYPE_SIZE600);
		else  // 기본 UNION Type
			dwRet = UCBioAPI_FIRToTemplate(hHandle, pInputFIR, &orgExport, UCBioAPI_TEMPLATE_TYPE_SIZE400);

		// 존재하는 손가락에 +1, 내려갈 손가락에 +1; 도합2가 되면 내려감, 1이면 존재하되 내려가지 않는 손가락
		BYTE fpDown[10] = {0,}; // 손가락별 값([0]:오른엄지, [1]:오른검지..[4]오른소지, [5]왼엄지, [6]:왼검지..[9]:왼소지)
		int i;
		for(i=0; i < orgExport.FingerNum; i++)
		{
			if(orgExport.FingerInfo[i].FingerID > UCBioAPI_FINGER_ID_UNKNOWN && orgExport.FingerInfo[i].FingerID < UCBioAPI_FINGER_ID_MAX) // FingerID가 0인 경우 존재
				fpDown[orgExport.FingerInfo[i].FingerID-1] = 1; //Finger ID ==> 1 ~ 10까지 가짐
			else // Finger ID 에러 상황임 ==> 에러표시후 패스
			{
				message_output("Finger ID Error.!!!!(AddFastSearchEngine)", nUserID);
			}
		}

		long fpCount = 0, fpIdx = 0;
		for(i=0; i < MAX_FINGER; i++)
		{
			fpIdx = theApp.m_sc.fingerOrder[i]-'0';
			if(fpIdx < 0 || fpIdx > 9) break;
			if(fpDown[fpIdx] == 1)  // 손가락 존재함
			{
				fpDown[fpIdx] ++;
				fpCount++;
				if(fpCount == theApp.m_sc.downFpNum) break;
			}
		}
				
		UCBioAPI_EXPORT_DATA ExportData;
		memset(&ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));
		ExportData.TemplateType = orgExport.TemplateType;
		ExportData.Length = sizeof(UCBioAPI_EXPORT_DATA);
		ExportData.FingerInfo = new UCBioAPI_FINGER_BLOCK[MAX_FINGER];
		ExportData.FingerNum = 0;

	
		// 다운로드 대상 지문만으로 InputFIR 생성함 ==> SearchEngineDB에 Add함(인증에 사용함)
		for(i =0; i < orgExport.FingerNum; i ++)
		{
			if(fpDown[orgExport.FingerInfo[i].FingerID-1] < 2) continue; // 다운로드 대상이 아님
			// FingerID가 UCBioAPI_FINGER_ID_UNKNOWN(0)인 경우 있다. 이유는 알 수 없음 (당연히 다운로드 대상이 아니지만 혹시 몰라 있으면 패스)
			if(orgExport.FingerInfo[i].FingerID < UCBioAPI_FINGER_ID_RIGHT_THUMB || orgExport.FingerInfo[i].FingerID > UCBioAPI_FINGER_ID_LEFT_LITTLE) continue; // 1~10 범위 밖의 값은 skip
		
			// 다운로드 대상만 새로운 ExportData로 만들어 FIR에 Import함
			ExportData.SamplesPerFinger = orgExport.SamplesPerFinger;
			ExportData.FingerInfo[ExportData.FingerNum].Length = sizeof(UCBioAPI_FINGER_BLOCK);
			ExportData.FingerInfo[ExportData.FingerNum].FingerID = orgExport.FingerInfo[i].FingerID;
			ExportData.FingerInfo[ExportData.FingerNum].TemplateInfo = new UCBioAPI_TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
			ExportData.FingerInfo[ExportData.FingerNum].TemplateInfo[0].Length = orgExport.FingerInfo[i].TemplateInfo[0].Length;
			ExportData.FingerInfo[ExportData.FingerNum].TemplateInfo[0].Data = new UCBioAPI_UINT8[orgExport.FingerInfo[i].TemplateInfo[0].Length];
			memcpy(ExportData.FingerInfo[ExportData.FingerNum].TemplateInfo[0].Data, orgExport.FingerInfo[i].TemplateInfo[0].Data, orgExport.FingerInfo[i].TemplateInfo[0].Length);
			ExportData.FingerInfo[ExportData.FingerNum].TemplateInfo[1].Length = orgExport.FingerInfo[i].TemplateInfo[1].Length;
			ExportData.FingerInfo[ExportData.FingerNum].TemplateInfo[1].Data = new UCBioAPI_UINT8[orgExport.FingerInfo[i].TemplateInfo[1].Length];
			memcpy(ExportData.FingerInfo[ExportData.FingerNum].TemplateInfo[1].Data, orgExport.FingerInfo[i].TemplateInfo[1].Data, orgExport.FingerInfo[i].TemplateInfo[0].Length);
			ExportData.FingerNum ++;
		}
		UCBioAPI_FreeExportData(&orgExport);

		if(ExportData.FingerNum > 0)
		{
			UCBioAPI_FIR_HANDLE hFIR = NULL;
			dwRet = UCBioAPI_ImportDataToFIR(hHandle, &ExportData, UCBioAPI_FIR_PURPOSE_ENROLL, &hFIR);
			if(dwRet == UCBioAPIERROR_NONE)
			{
				UCBioAPI_INPUT_FIR	InFIR;
				InFIR.Form = UCBioAPI_FIR_FORM_HANDLE;
				InFIR.InputFIR.FIRinBSP = &hFIR;

				ret = UCBioAPI_AddFIRToFastSearchDB(hHandle, &InFIR, nUserID, pSampleInfo);
				
			}
			if(hFIR) UCBioAPI_FreeFIRHandle(hFIR);
		}

		// Free Export
		if (ExportData.FingerInfo) 
		{
			for (UCBioAPI_UINT8 i = 0; i < ExportData.FingerNum; i++) 
			{
				if (ExportData.FingerInfo[i].TemplateInfo) 
				{
					for (UCBioAPI_UINT8 j = 0; j < ExportData.SamplesPerFinger; j++) 
					{
						if (ExportData.FingerInfo[i].TemplateInfo[j].Data) 
						{
							delete[] ExportData.FingerInfo[i].TemplateInfo[j].Data;
						}
					}
					delete[] ExportData.FingerInfo[i].TemplateInfo;	
				}
			}
			delete[] ExportData.FingerInfo;
		}
	}
	else
	{
		// 등록된 모든 지문이 인증에 사용됨
		ret = UCBioAPI_AddFIRToFastSearchDB(hHandle, pInputFIR, nUserID, pSampleInfo); 
	}
	return ret;
}


void GetUserPropertyFromAuthTypeEx(PK_USER_INFO* pUserInfo)
{
/*
// New 인증 타입 정의(AC7000)
#define AUTHTYPE_14_FA					"FA"
#define AUTHTYPE_15_FA_OR_PW			"FA or PW"
#define AUTHTYPE_16_CD_OR_FA			"Card or FA"
#define AUTHTYPE_17_FP_OR_FA			"FP or FA"
#define AUTHTYPE_18_CD_OR_FP_OR_FA		"Card or FP or FA"
#define AUTHTYPE_19_CD_AND_FA			"Card & FA"
#define AUTHTYPE_20_ID_FA_OR_CD_FA		"(ID & FA) or (Card & FA)"
#define AUTHTYPE_21_FP_AND_FA			"FP & FA"
#define AUTHTYPE_22_FA_AND_PW			"FA & PW"
#define AUTHTYPE_23_CD_AND_FP_AND_FA	"Card & FP & FA"
#define AUTHTYPE_24_CD_AND_FA_AND_PW	"Card & FA & PW"
#define AUTHTYPE_25_FP_AND_FA_AND_PW	"FP & FA & PW"
#define AUTHTYPE_26_CD_AND_FP_AND_FA_PW	"Card & FP & FA & PW"
*/
	if(pUserInfo->AuthTypeEx > 0)
	{
		pUserInfo->Property.operation = 0;
		pUserInfo->Property.card = 0;
		pUserInfo->Property.finger = 0;
		pUserInfo->Property.password = 0;

		switch(pUserInfo->AuthTypeEx) 
		{
			case 15: // AUTHTYPE_15_FA_OR_PW
				pUserInfo->Property.password = 1;
				break;
			case 16: // AUTHTYPE_16_CD_OR_FA 
				pUserInfo->Property.card = 1;
				break;
			case 17: // AUTHTYPE_17_FP_OR_FA
				pUserInfo->Property.finger = 1;
				break;
			case 18: // AUTHTYPE_18_CD_OR_FP_OR_FA
				pUserInfo->Property.card = 1;
				pUserInfo->Property.finger = 1;
				break;
			case 19: // AUTHTYPE_19_CD_AND_FA
				pUserInfo->Property.card = 1;
				pUserInfo->Property.operation= 1;
				break;
			case 20: // AUTHTYPE_20_ID_FA_OR_CD_FA
				pUserInfo->Property.card = 1;
				break;
			case 21: // AUTHTYPE_21_FP_AND_FA
				pUserInfo->Property.finger = 1;
				pUserInfo->Property.operation= 1;
				break;
			case 22: // AUTHTYPE_22_FA_AND_PW
				pUserInfo->Property.password = 1;
				pUserInfo->Property.operation= 1;
				break;
			case 23: // AUTHTYPE_23_CD_AND_FP_AND_FA
				pUserInfo->Property.operation= 1;
				pUserInfo->Property.card = 1;
				pUserInfo->Property.finger = 1;
				break;
			case 24: // AUTHTYPE_24_CD_AND_FA_AND_PW
				pUserInfo->Property.operation= 1;
				pUserInfo->Property.card = 1;
				pUserInfo->Property.password = 1;
				break;
			case 25: // AUTHTYPE_25_FP_AND_FA_AND_PW
				pUserInfo->Property.operation= 1;
				pUserInfo->Property.finger = 1;
				pUserInfo->Property.password = 1;
				break;
			case 26: // AUTHTYPE_26_CD_AND_FP_AND_FA_PW
				pUserInfo->Property.operation= 1;
				pUserInfo->Property.card = 1;
				pUserInfo->Property.finger = 1;
				pUserInfo->Property.password = 1;
				break;
		}
		//pUserInfo->AuthTypeEx = 0;
	}

}

void ConvertTimeZoneAuthTypeExToAuthProperty(long nAuthValue, AUTH_PROPERTY *pAuthProperty)
{
	switch(nAuthValue)
	{
	case 0:			//미지정
		break;
	case 1:			//FP
		pAuthProperty->finger = 1;
		break;
	case 2:			//FP-Card
		pAuthProperty->fpcard = 1;
		break;
	case 3:			//PW
		pAuthProperty->password = 1;
		break;
	case 4:			//Card
		pAuthProperty->card = 1;
		break;
	case 5:			//Card or FP
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		break;
	case 6:			// Card & FP
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->operation = 1;
		break;
	case 7:			//Card or PW
		pAuthProperty->card = 1;
		pAuthProperty->password = 1;
		break;
	case 8:			//Card & PW
		pAuthProperty->card = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 9:			//(ID or Card) & FP
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->operation = 1;
		break;
	case 10:		//(ID or Card) & PW
		pAuthProperty->card = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 11:		//FP & PW
		pAuthProperty->finger = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 12:		//FP or PW
		pAuthProperty->finger = 1;
		pAuthProperty->password = 1;
		break;
	case 13:		//Card & PW & FP
		pAuthProperty->card = 1;
		pAuthProperty->password = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->operation = 1;
		break;
	case 14:		//FA
		pAuthProperty->face = 1;
		break;
	case 15:		//FA or PW
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		break;
	case 16:		//Card or FA
		pAuthProperty->card = 1;
		pAuthProperty->face = 1;
		break;
	case 17:		//FP or FA
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		break;
	case 18:		//Card or FP or FA
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		break;
	case 19:		//Card & FA
		pAuthProperty->card = 1;
		pAuthProperty->face = 1;
		pAuthProperty->operation = 1;
		break;
	case 20:		//(ID or Card) & FA
		pAuthProperty->card = 1;
		pAuthProperty->face = 1;
		pAuthProperty->operation = 1;
		break;
	case 21:		//FP & FA
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		pAuthProperty->operation = 1;
		break;
	case 22:		//FA & PW
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 23:		//Card & FP & FA
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		pAuthProperty->operation = 1;
		break;
	case 24:		//Card & FA & PW
		pAuthProperty->card = 1;
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 25:		//FP & FA & PW
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	case 26:		//Card & FP & FA & PW
		pAuthProperty->card = 1;
		pAuthProperty->finger = 1;
		pAuthProperty->face = 1;
		pAuthProperty->password = 1;
		pAuthProperty->operation = 1;
		break;
	}
}


//인증방식 확장
//USER_FLAG 의 값을 기존 인증방식 번호로 변환 ( admin, Identify를 제외한 상태임)
int GetAuthTypeExFromUserProperty2(long nAuthValue)
{
	int nConvertVal = 0;
	switch(nAuthValue)
	{
	case 256:		//FA
		nConvertVal = 13;
		break;
	case 260:		//FA or PW
		nConvertVal = 14;
		break;
	case 264:		//Card or FA
		nConvertVal = 15;
		break;
	case 257:		//FP or FA
		nConvertVal = 16;
		break;
	case 265:		//Card or FP or FA
		nConvertVal = 17;
		break;
	case 296:		//Card & FA
		nConvertVal = 18;
		break;
	case 304:		//(ID or Card) and FA
		nConvertVal = 19;
		break;
	case 289:		//FP & FA
		nConvertVal = 20;
		break;
	case 292:		//FA & PW
		nConvertVal = 21;
		break;
	case 297:		//Card & FP & FA
		nConvertVal = 22;
		break;
	case 300:		//Card & FA & PW
		nConvertVal = 23;
		break;
	case 293:		//FP & FA & PW
		nConvertVal = 24;
		break;
	case 301:		//Card & FP & FA & PW
		nConvertVal = 25;
		break;	
	}
	return nConvertVal;
}


void reverse(char *str)
{
	char tmp;
	int len = strlen(str) -1;
	for(int i = 0; i <= len; i++)
	{

		tmp = str[i];
		str[i] = str[len - i];
		str[len-i] = tmp;
	}
}

BOOL CheckACUMailAuthority(int logClass)
{
	BOOL ret = TRUE;
	
	ACU_MAIL_AUTHORITY acuMail;
	memcpy(&acuMail, &theApp.m_sc.nACU, sizeof(theApp.m_sc.nACU));

	switch(logClass)
	{
		case 100: // ACU Alarm 이벤트 // Medical Alarm 
			ret = acuMail.Medical; break;
		case 110: // ACU Alarm 이벤트 // Fire Alarm
			ret =acuMail.FireAlarms; break;
		case 120: // ACU Alarm 이벤트 // Panic Alarm
			ret = acuMail.PanicAlarms; break;
		case 130: // ACU Alarm 이벤트 // Burglar Alarm
			ret = acuMail.BurglarAlarms; break;
		case 140: // ACU Alarm 이벤트 // General Alarm
			ret = acuMail.GeneralAlarms; break;
		case 150: // ACU Alarm 이벤트 // 24H Non-Burglary
			ret = acuMail.HourNonBurglary; break;
		case 200: // ACU Alarm 이벤트 // Fire Supervisory
			ret = acuMail.FireSupervisory; break;
		case 300: // ACU Alarm 이벤트 // System Trouble
			ret = acuMail.SystemTroubles; break;
		case 320: // ACU Alarm 이벤트 // Sounder/Relay Troubles
			ret = acuMail.SounderRelayTroubles; break;
		case 330: // ACU Alarm 이벤트 // System Peripheral Trouble
			ret = acuMail.SystemPeripheralTroubles; break;
		case 350: // ACU Alarm 이벤트 // Communication Troubles
			ret = acuMail.CommunicationTroubles; break;
		case 370: // ACU Alarm 이벤트 // Protection Loop Trouble
			ret = acuMail.ProtectionLoop; break;
		case 380: // ACU Alarm 이벤트 // Sensor Trouble
			ret = acuMail.Sensor; break;
		case 400: // ACU Alarm 이벤트 // Open/Close
			ret = acuMail.OpenClose; break;
		case 411: // ACU Alarm 이벤트 // Remote Access
			ret = acuMail.RemoteAccess; break;
		case 421: // ACU Alarm 이벤트 // Access Control
			ret = acuMail.AccessControl; break;
		case 501: // ACU Alarm 이벤트 // System Disable
			ret = acuMail.SystemDisables; break;
		case 520: // ACU Alarm 이벤트 // Sounder/Relay Disable
			ret = acuMail.SounderRelayDisables; break;
		case 531: // ACU Alarm 이벤트 // System Peripheral Disable
			ret = acuMail.SystemPeripheralDisables; break;
		case 551: // ACU Alarm 이벤트 // Communication Disable
			ret = acuMail.CommunicationDisables; break;
		case 570: // ACU Alarm 이벤트 // Bypass
			ret = acuMail.Bypasses; break;
		case 601: // ACU Alarm 이벤트 // Test/Misc.
			ret = acuMail.TestMisc; break;
		case 621: // ACU Alarm 이벤트 // Event Log.
			ret = acuMail.EventLog; break;
		case 630: // ACU Alarm 이벤트 // Scheduling.
			ret = acuMail.Scheduling; break;
		case 641: // ACU Alarm 이벤트 // Personnel Monitoring.
			ret = acuMail.PersonnelMonitoring; break;
		case 651: // ACU Alarm 이벤트 // Special Codes.
			ret = acuMail.SpecialCodes; break;
		case 654: // ACU Alarm 이벤트 // Miscellaneous.
			ret = acuMail.Miscellaneous; break;
		case 700: // Expand
			ret = acuMail.Expand; break;
		case 999: // Other
			ret = acuMail.Other; break;

	}
	
    return ret;
}


BOOL ProcessExtraData(BYTE* pExtraData, int ExtraDataLen, long nUid, BYTE cmd)
{
	BYTE		bDataType = 0x00;
	DWORD		dwLen = 0;
	int			Index = 0;
	int			Pos = 0;
	DWORD		dwRet = 0;
	int			nExistFinger = 0;

	UCBioAPI_FIR_TEXTENCODE TextFIR;
	UCBioAPI_FIR_HANDLE hFIR = NULL;
	UCBioAPI_EXPORT_DATA ExportData;
	memset(&ExportData, 0, sizeof(UCBioAPI_EXPORT_DATA));

	int		m_nCardCount;
	int		m_nFPCount;
	char	m_szCardNumber[12][SIZE_CARDNUM+1];
	PK_USER_INFO	m_UserInfo;
	long	d_id;
	long	d_iswidechar;					long l_iswidechar;
	char	d_textfir[SIZE_FINGER];			long l_textfir;
	char    d_password[SIZE_PASSWORD+1];	long l_password;
	BYTE	d_DuressFinger[MAX_FINGER];		long l_DuressFinger;

	m_nCardCount = 0;
	m_nFPCount = 0;
	memset(&m_UserInfo, 0, sizeof PK_USER_INFO);
	memset(d_textfir, 0, sizeof d_textfir);
	l_iswidechar = sizeof(LONG);
	l_textfir = 0;
//	l_picture = 0;

	memset(d_DuressFinger, 0, sizeof(d_DuressFinger));
	l_DuressFinger = 0;

//	if(m_UserInfo.Property.finger == 1 || m_UserInfo.Property.card == 1)
//	{
		Index += sizeof(PK_USER_INFO);

		if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_UNION400) ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE400;
		else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO500) ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE500;
		else if(theApp.m_sc.TemplateFormat == UCBioAPI_TEMPLATE_FORMAT_ISO600) ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE600;
		else ExportData.TemplateType = UCBioAPI_TEMPLATE_TYPE_SIZE400; // 기본 UNION Type (400)

		ExportData.Length = sizeof(UCBioAPI_EXPORT_DATA);
		ExportData.FingerInfo = new UCBioAPI_FINGER_BLOCK[MAX_FINGER];
		ExportData.FingerNum = 0;
		
		while(ExtraDataLen > Index)
		{
			short DataLen = 0;
			if(ExtraDataLen < 3) break;
			bDataType = pExtraData[Pos]; Pos++;
			memcpy(&DataLen, &pExtraData[Pos], 2); Pos += 2;
			if(ExtraDataLen < DataLen+3) break;
			
			if(bDataType == 0x01)
			{
				// 지문
				ExportData.FingerNum ++;
				ExportData.SamplesPerFinger = 2;
				ExportData.FingerInfo[m_nFPCount].Length = sizeof(UCBioAPI_FINGER_BLOCK);
				ExportData.FingerInfo[m_nFPCount].FingerID = ExportData.FingerNum;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo = new UCBioAPI_TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Length = 400;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data = new UCBioAPI_UINT8[400];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Length = 400;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data = new UCBioAPI_UINT8[400];
				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data, &pExtraData[Pos], 400); 
				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data, &pExtraData[Pos+400], 400);
				m_nFPCount ++;
			}
			else if(bDataType == 0x06) // 지문 정보 자료
			{
				// 지문정보(type:1, finger:1, 지문종류:1, dummy:1, fpdata(n)
				ExportData.FingerNum++;
				ExportData.SamplesPerFinger = 2;
				ExportData.FingerInfo[m_nFPCount].Length = sizeof(UCBioAPI_FINGER_BLOCK);
				ExportData.FingerInfo[m_nFPCount].FingerID = pExtraData[Pos+1];
				d_DuressFinger[ExportData.FingerInfo[m_nFPCount].FingerID-1] = pExtraData[Pos+2];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo = new UCBioAPI_TEMPLATE_BLOCK[ExportData.SamplesPerFinger];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Length = 400;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data = new UCBioAPI_UINT8[400];
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Length = 400;
				ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data = new UCBioAPI_UINT8[400];
				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[0].Data, &pExtraData[Pos+4], 400); 
				memcpy(ExportData.FingerInfo[m_nFPCount].TemplateInfo[1].Data, &pExtraData[Pos+400+4], 400);
				m_nFPCount ++;
			}
			else if(bDataType == 0x02)
			{
				// 카드(최대 10개만)
				if(m_nCardCount < 10)
				{
					memset(m_szCardNumber[m_nCardCount], 0, sizeof(m_szCardNumber[m_nCardCount]));
					memcpy(m_szCardNumber[m_nCardCount], &pExtraData[Pos], DataLen); 

					char szDebug[1024]; sprintf(szDebug, ",%d,%s", nUid, m_szCardNumber[m_nCardCount]);
					message_output(szDebug);
					m_nCardCount ++;
				}
			}
			else if(bDataType == 0x03)
			{
				// 사진
				/*
				d_picture = new BYTE[SIZE_PICTURE_BUFF];
				memset(d_picture, 0, sizeof(d_picture));
				memcpy(d_picture, &pExtraData[Pos], DataLen); 
				l_picture = DataLen;
				*/
	
				/*
				memset(d_picture, 0, sizeof(d_picture));
				memcpy(d_picture, &pExtraData[Pos], DataLen); 
				l_picture = DataLen;
				*/
			}
			else if(bDataType == 0x04) // User Message
			{
			}

			Pos += DataLen;
			Index += DataLen + 3;
		}

		if(m_nFPCount)
		{
			/*
			dwRet = UCBioAPI_ImportDataToFIR(m_pMain->m_hUCBioAPI, &ExportData, UCBioAPI_FIR_PURPOSE_ENROLL, &hFIR);
			if(dwRet == UCBioAPIERROR_NONE)
			{
				dwRet = UCBioAPI_GetTextFIRFromHandle(hFIR, &TextFIR, FALSE);
				if(dwRet != UCBioAPIERROR_NONE)
					return FALSE;
			}
			else
			{
				return FALSE;
			}

			if (ExportData.FingerInfo) 
			{
				for (UCBioAPI_UINT8 i = 0; i < ExportData.FingerNum; i++) 
				{
					if (ExportData.FingerInfo[i].TemplateInfo) 
					{
						for (UCBioAPI_UINT8 j = 0; j < ExportData.SamplesPerFinger; j++) 
						{
							if (ExportData.FingerInfo[i].TemplateInfo[j].Data) 
							{
								delete[] ExportData.FingerInfo[i].TemplateInfo[j].Data;
							}
						}
						delete[] ExportData.FingerInfo[i].TemplateInfo;	
					}
				}
				delete[] ExportData.FingerInfo;
			}

			l_textfir = strlen(TextFIR.TextFIR);
			memcpy(d_textfir, TextFIR.TextFIR, l_textfir);
			d_iswidechar = TextFIR.IsWideChar;
			UCBioAPI_FreeTextFIR(&TextFIR);
			UCBioAPI_FreeFIRHandle(hFIR);
		*/
		}
//	}
//	if(m_IsUpdate == TRUE)
	{

		if(m_UserInfo.Property.operation == 1)
		{
			// AND
			if(m_UserInfo.Property.finger)
			{
				if(l_textfir == 0) return FALSE;
			}

			if(m_UserInfo.Property.card || m_UserInfo.Property.cardid)
			{
				if(m_nCardCount == 0) return FALSE;
			}
		}
		else
		{
			// OR
			if(m_UserInfo.Property.finger)
			{
				if(l_textfir > 0) return TRUE;
			}

			if(m_UserInfo.Property.card || m_UserInfo.Property.cardid)
			{
				if(m_nCardCount > 0) return TRUE;
			}

			if(m_UserInfo.Property.password) return TRUE;
			return FALSE;
		}
	}
	return TRUE;
}


//황덕하 : 20160518  => 타임존의 마지막 인증수단 여부 체크
BOOL IsLastAuthenticationOfTimeZone(AUTH_PROPERTY *pAuthProperty, MATCH_INFO * pmi)
{
	// KeyType : 0=UserID, 1=Card, 2=UniqueID
	long AuthType = pmi->bMatchingType;
		
	// FP_CARD ==> 별도 처리 by kks
	if(pAuthProperty->fpcard) return FALSE;
		
	if(pAuthProperty->operation == 1)	// AND 조합이라면
	{		
		//////////////////////   AND 조합 이 2개일 경우   ///////////////////////////
		// Card & FP
		if(pAuthProperty->card && pAuthProperty->finger && !pAuthProperty->password && !pAuthProperty->face && pAuthProperty->operation && (AuthType == MATCHING_TYPE_FP_1_TO_1 || AuthType == MATCHING_TYPE_FP_1_TO_N))	return TRUE;
		// Card & FA
		if(pAuthProperty->card && pAuthProperty->face && !pAuthProperty->password && !pAuthProperty->finger && pAuthProperty->operation && (AuthType == MATCHING_TYPE_FACE_1_TO_1 || AuthType == MATCHING_TYPE_FACE_1_TO_N))	return TRUE;
		// Card & PW
		if(pAuthProperty->card && pAuthProperty->password && !pAuthProperty->finger && !pAuthProperty->face && pAuthProperty->operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		// FP & FA
		if(pAuthProperty->finger && pAuthProperty->face && !pAuthProperty->password && !pAuthProperty->card && pAuthProperty->operation && (AuthType == MATCHING_TYPE_FACE_1_TO_1 || AuthType == MATCHING_TYPE_FACE_1_TO_N))	return TRUE;
		// FP & PW
		if(pAuthProperty->finger && pAuthProperty->password && !pAuthProperty->card && !pAuthProperty->face && pAuthProperty->operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		// FA & PW
		if(pAuthProperty->face && pAuthProperty->password && !pAuthProperty->card && !pAuthProperty->finger && pAuthProperty->operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		
		//////////////////////   AND 조합 이 3개일 경우   ///////////////////////////
		// Card & FP & FA
		if(pAuthProperty->card && pAuthProperty->finger && pAuthProperty->face && !pAuthProperty->password && pAuthProperty->operation && (AuthType == MATCHING_TYPE_FACE_1_TO_1 || AuthType == MATCHING_TYPE_FACE_1_TO_N))	return TRUE;
		// Card & FP & PW
		if(pAuthProperty->card && pAuthProperty->finger && pAuthProperty->password && !pAuthProperty->face && pAuthProperty->operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		// Card & FA & PW
		if(pAuthProperty->card && pAuthProperty->face && pAuthProperty->password && !pAuthProperty->finger && pAuthProperty->operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		// FP & FA & PW
		if(pAuthProperty->finger && pAuthProperty->face && pAuthProperty->password && !pAuthProperty->card && pAuthProperty->operation && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
	}
	else
	{
		//Card
		if(pAuthProperty->card && (AuthType == MATCHING_TYPE_CARD))	return TRUE;
		//FP
		if(pAuthProperty->finger && (AuthType == MATCHING_TYPE_FP_1_TO_1 || AuthType == MATCHING_TYPE_FP_1_TO_N))	return TRUE;
		//Face
		if(pAuthProperty->face && (AuthType == MATCHING_TYPE_FACE_1_TO_1 || AuthType == MATCHING_TYPE_FACE_1_TO_N))	return TRUE;
		//PW
		if(pAuthProperty->password && (AuthType == MATCHING_TYPE_PASSWORD))	return TRUE;
		//MobileCard
		if(pAuthProperty->mobilekey && (AuthType == MATCHING_TYPE_MOBILEKEY))	return TRUE;
	}
	
	return FALSE;
	
}

//황덕하 20160527: 단말기별 지원하는 인증수단
unsigned short GetTerminalAuth(char *pFirmware)
{
	TERMINAL_AUTHPROPERTY	AuthType;
	memset(&AuthType, 0x00, sizeof(TERMINAL_AUTHPROPERTY));
	unsigned short authvalue = 0;

	if(strlen(pFirmware) > 0)
	{
		if(strncmp(pFirmware, "AC1000", 6) == 0)
		{
			AuthType.Card = 1;
			AuthType.Password = 1;			
		}
		else if(strncmp(pFirmware, "AC1100", 6) == 0)
		{
			AuthType.Card = 1;
			AuthType.Mobilekey = 1;
			AuthType.Password = 1;						
			
		}
		else if(strncmp(pFirmware, "AC2000", 6) == 0)
		{
			AuthType.Card = 1;
			AuthType.Finger = 1;	
			AuthType.Toc = 1;
			AuthType.Mobilekey = 1;
		}
		else if(strncmp(pFirmware, "AC2100", 6) == 0)
		{
			AuthType.Card = 1;
			AuthType.Finger = 1;	
			AuthType.Toc = 1;
		}
		else if(strncmp(pFirmware, "AC2200", 6) == 0)
		{
			AuthType.Card = 1;
			AuthType.Finger = 1;
			AuthType.Mobilekey = 1;						
			AuthType.Toc = 1;
		}
		else if(strncmp(pFirmware, "AC4000", 6) == 0)
		{
			AuthType.Card = 1;
			AuthType.Finger = 1;			
			AuthType.Password = 1;			
			AuthType.Toc = 1;
		}
		else if(strncmp(pFirmware, "AC5000", 6) == 0)
		{
			AuthType.Card = 1;
			AuthType.Finger = 1;
			AuthType.Mobilekey = 1;
			AuthType.Password = 1;
			AuthType.Toc = 1;
		}
		else if(strncmp(pFirmware, "AC6000", 6) == 0)
		{
			AuthType.Card = 1;
			AuthType.Finger = 1;
			AuthType.Password = 1;			
			AuthType.Toc = 1;
		}
		else if(strncmp(pFirmware, "AC7000", 6) == 0)
		{
			AuthType.Card = 1;
			AuthType.Finger = 1;			
			AuthType.Face = 1;
			AuthType.Password = 1;						
			AuthType.Toc = 1;
		}
	}

	memcpy(&authvalue, &AuthType, sizeof(TERMINAL_AUTHPROPERTY));

	return authvalue;
}

int GetAuthTypeExFromUserProperty(long nAuthValue)
{
	int nAuthType = 0;

	switch(nAuthValue)
	{
	case 1:		//FP
		nAuthType = 1;
		break;
	case 2:		//FP-Card
		nAuthType = 2;
		break;
	case 4:		//PW
		nAuthType = 3;
		break;
	case 8:		//Card
		nAuthType = 4;
		break;
	case 9:		//Card or FP
		nAuthType = 5;
		break;
	case 41:	//Card & FP , (ID or Card) & FP
		nAuthType = 6;
		break;
	case 12:	//Card or PW
		nAuthType = 7;
		break;
	case 44:	//Card & PW , (ID or Card) & PW
		nAuthType = 8;		
		break;
	case 37:	//FP & PW
		nAuthType = 11;
		break;
	case 5:		//FP or PW
		nAuthType = 12;
		break;
	case 45:	//Card & PW & FP
		nAuthType = 13;
		break;
	case 64:	//FA
		nAuthType = 14;
		break;
	case 68:	//FA or PW
		nAuthType = 15;
		break;
	case 72:	//Card or FA
		nAuthType = 16;
		break;
	case 65:	//FP or FA
		nAuthType = 17;
		break;
	case 73:	//Card or FP or FA
		nAuthType = 18;
		break;
	case 104:	//Card & FA , (ID or Card) & FA
		nAuthType = 19;
		break;
	case 97:	//FP & FA
		nAuthType = 21;
		break;
	case 100:	//FA & PW
		nAuthType = 22;
		break;
	case 105:	//Card & FP & FA
		nAuthType = 23;
		break;
	case 108:	//Card & FA & PW
		nAuthType = 24;
		break;
	case 101:	//FP & FA & PW
		nAuthType = 25;
		break;
	case 109:	//Card & FP & FA & PW
		nAuthType = 26;
		break;
	}

	return nAuthType;
}

void ConvertTimeInfo(char* pszTime, BYTE* pTarget)
{
	char	szTemp[5]={0};
	short	start, end;

	memcpy(szTemp, &pszTime[0], 4); szTemp[4] = 0;
	start = atoi(szTemp);
	memcpy(szTemp, &pszTime[4], 4); szTemp[4] = 0;
	end = atoi(szTemp);

	memcpy(pTarget, &start, 2);
	memcpy(&pTarget[2], &end, 2);
}

void ConvertHoliday(char* pszDate, BYTE* pTarget)
{
	char	szTemp[5]={0};
	short	holiday;

	memcpy(szTemp, pszDate, 4);
	holiday = atoi(szTemp);
	memcpy(pTarget, &holiday, 2);
}


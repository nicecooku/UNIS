#ifndef _GLOBAL_H_
#define _GLOBAL_H_

#include "Predef.h"

// inline Function 구현
inline CString Val2Str(long val, BYTE cipher)
{
	char fmt[10];
	sprintf(fmt, "%%0%dd", cipher);
	CString str;
	str.Format(fmt, val);
	return str;
};


COleDateTime GetDateWithDayOfWeek(long yy, long mm, long week, long yoil);
int GetDayOfWeek(LPCSTR sDate);
void SetText(CWnd* pWnd, LPCSTR str);
void SetFocusEdit(CWnd* editCtrl);
// eDate - sDate 날수
long GetDiffDays(LPCSTR sDate, LPCSTR eDate);
// diff < 0 : 이전날짜, diff > 0 : 이후날짜
CString GetDiffDate(LPCSTR sDate, int diff);
void GetDiffDate(char *dDate, LPCSTR sDate, int diff);

stCodeName* InsertCodeNameList(CPtrList& destList, LPCSTR code, LPCSTR name,  void *pInfo=NULL, long nInfoLen=0);
stCodeName* FindCodeNameWithCode(CPtrList& destList, LPCSTR code);
void DeleteCodeNameWithCode(CPtrList& destList, LPCSTR code);
CString GetCodeNameString(CPtrList& destList, LPCSTR code);
void SetCodeNameToList(CWnd *pWnd, CPtrList& ptrList);
void SetCodeNameToCombo(CWnd *pWnd, CPtrList& ptrList);

void ipStrToAddr(LPCSTR str, BYTE *pIP);
CString	ipLongToStr(long ip);
BOOL IsUserInfoEx(int gid);
BYTE CharToByte(BYTE chr);
// 문자열로 된 Hex값을 1/2Byte의 순수한 Hex값으로 변환한다.
// ex1) "34AB" --> 0x34,0xab
// ex2) "34A"  --> 0x03,0x4a
WORD StrToHex(BYTE *sour, BYTE *dest, int sLen);
// "15A7", 16 --> 0x15A7  "637",10  -> 637
DWORD StrToVal(BYTE* str, BYTE length, BYTE base);
BOOL HexToStr(BYTE *target, BYTE *source, UINT length);
DWORD HexToVal(BYTE* str, BYTE length);
void Conv1To2(BYTE ch, BYTE *Temp);
bool FindIdInByteData(BYTE *data, int length, int id, int idSize);
bool GetTimeInByteData(BYTE *data, int length, int id, int idSize, BYTE* retTime);
bool InsertIdInByteData(BYTE *data, int* length, int id, int idSize);
bool DeleteTimeInByteData(BYTE *data, int* length, int id, int idSize);
bool FindIdInByteArray(CByteArray& arrayData, int id, int idSize);
bool GetTimeInByteArray(CByteArray& aData, int id, int idSize, BYTE *retTime);
bool InsertIdInByteArray(CByteArray& aData, int id, int idSize);
BYTE InsertIdInByteDataLessMax(BYTE *data, long *len, long id, int idSize, int maxnum);
BOOL CALLBACK dlgProc(HWND hDlg, UINT message, WPARAM wParam, LPARAM lParam);

// 전날 00:00기준 3일간 HHMM을 분단위 값으로(0분에서 4319분까지)
long ConvDHHMMtoMinute(CString str);
long ConvDHHMMtoMinute(char *str);
// 3일짜리 분값을 전날00:00기준으로 날짜시각처리(-00:00에서 +23:59까지)
CString ConvDHHMMfromMinute(long tm);
bool ConvDHHMMfromMinute(char *str, long tm);
// 분단위(mmmm) 혹은 시간(hhhh:mm)울 분단위 처리
long ConvHHMMtoMinute(CString str, long minuteDigit = 0);
long ConvHHMMtoMinute(char *str, long minuteDigit = 0);
// 분값을 무조건 시분(hhhh:mm)형태로 처리 - 시간단위 제한없음
CString ConvHHMMfromMinute(long tm, long minuteDigit = 0);
bool ConvHHMMfromMinute(char *str, long tm, long minuteDigit = 0);
// '4'->0x04,   'A|a'-> 0x0a

void ConvertErrorCode(long ErrorCode, BYTE* pErrorCode);
bool IsErrorCode(BYTE* pErrorCode, long ErrorCode);
int toSHA256(char* plain, char* cipher, long bufLen);
#endif

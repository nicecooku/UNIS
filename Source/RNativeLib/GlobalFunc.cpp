#include "stdafx.h"
#include "../Common/Cryptography/SHA256/SHA256.h"
#include "GlobalFunc.h"

// 표준 C++ 관련 펑션만 기재바랍니다. ==> by kks
// DB 관련된것은 DBFunc.cpp에 
// 컨트롤과 관련된 것은 Util.cpp 를 이용바람.

extern System_Config sc;

// week : 1주차(1), 2주차(2)..5주차(5),   yoil:일(1), 월(2) .. 토(7)
COleDateTime GetDateWithDayOfWeek(long yy, long mm, long week, long yoil)
{
	long firstWeekDate;
	COleDateTime	tm;
	tm.SetDate(yy, mm, 1);
	long ww = tm.GetDayOfWeek();
	firstWeekDate = yoil - ww;
	if(firstWeekDate < 0) firstWeekDate += 8; // 지정요일이 1일보다 앞섬
	else firstWeekDate += 1;

	tm.SetDate(yy, mm, firstWeekDate); // 해당 주 첫째일자
	COleDateTimeSpan tSpan(7 * (week - 1), 0, 0, 0);
	tm += tSpan;
	return tm;
}

int GetDayOfWeek(LPCSTR sDate)
{
	CString	str = sDate;
	COleDateTime	tm;
	tm.SetDate(atoi(str.Mid(0,4)), atoi(str.Mid(4,2)), atoi(str.Mid(6,2)));
	return (tm.GetDayOfWeek());
}

void SetText(CWnd* pWnd, LPCSTR str)
{
	pWnd->SetWindowText(str);
	pWnd->UpdateWindow();
}

void SetFocusEdit(CWnd* editCtrl)
{
	editCtrl->SetFocus();
	((CEdit*)editCtrl)->SetSel(0, -1);
}

// eDate - sDate 날수
long GetDiffDays(LPCSTR sDate, LPCSTR eDate)
{
	COleDateTime	tTime1, tTime2;
	tTime1.SetDateTime(StrToVal((BYTE*)&sDate[0], 4, 10), StrToVal((BYTE*)&sDate[4], 2, 10), StrToVal((BYTE*)&sDate[6], 2, 10), 0, 0, 0); 
	tTime2.SetDateTime(StrToVal((BYTE*)&eDate[0], 4, 10), StrToVal((BYTE*)&eDate[4], 2, 10), StrToVal((BYTE*)&eDate[6], 2, 10), 0, 0, 0); 
	COleDateTimeSpan	tSpan = tTime2 - tTime1;
	return (tSpan.GetDays());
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

stCodeName* InsertCodeNameList(CPtrList& destList, LPCSTR code, LPCSTR name, void *pInfo, long nInfoLen)
{
	// 일단 생성하고
	stCodeName *pOneCN = (stCodeName*)malloc(sizeof stCodeName);
	strcpy(pOneCN->code, code);
	strcpy(pOneCN->name, name);

	if(pInfo == NULL || nInfoLen == 0)
	{
		pOneCN->pInfo = NULL;
	}
	else
	{
		pOneCN->pInfo = (void*)malloc(nInfoLen);
		memcpy(pOneCN->pInfo, pInfo, nInfoLen);
	}

	// 자기자리 찾아서 삽입하자
	POSITION	pos=destList.GetHeadPosition();
	if(pos == NULL) destList.AddTail(pOneCN); // List Empty ==> 추가
	else // 자기자리 찾아서 추가하자
	{
		stCodeName *pCN = NULL;
		for(pos=destList.GetHeadPosition(); pos != NULL; )
		{
			pCN = (stCodeName*)destList.GetAt(pos);
			if(strcmp(pCN->code, code) > 0)
			{
				pos = destList.InsertBefore(pos, pOneCN);
				break;
			}
			destList.GetNext(pos);
		}
		if(pos == NULL) // 덭큰 코드 없네 ==> 맨뒤에 넣자
		{
			destList.AddTail(pOneCN);
		}
	}
	return pOneCN;
}

stCodeName *FindCodeNameWithCode(CPtrList& destList, LPCSTR code)
{
	stCodeName *pCN = NULL;
	POSITION	pos;
	for(pos=destList.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)destList.GetAt(pos);
		if(!strcmp(pCN->code, code)) break;
		destList.GetNext(pos);
	}
	if(pos == NULL) pCN = NULL;
	return pCN;
}

void DeleteCodeNameWithCode(CPtrList& destList, LPCSTR code)
{
	stCodeName *pCN = NULL;
	POSITION	pos;
	for(pos=destList.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)destList.GetAt(pos);
		if(!strcmp(pCN->code, code))
		{
			if(pCN->pInfo != NULL) free(pCN->pInfo);
			free(pCN);
			break;
		}
		destList.GetNext(pos);
	}
	if(pos != NULL)
	{
		destList.RemoveAt(pos);
	}
}

CString GetCodeNameString(CPtrList& destList, LPCSTR code)
{
	CString str; str = "";

	stCodeName *pCN = NULL;
	POSITION	pos;
	for(pos=destList.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)destList.GetAt(pos);
		if(!strcmp(pCN->code, code))
		{
			str.Format("%s : %s", code, pCN->name);
			break;
		}
		destList.GetNext(pos);
	}
	return str;
}

void SetCodeNameToList(CWnd *pWnd, CPtrList& ptrList)
{
	((CListCtrl*)pWnd)->DeleteAllItems(); // 기존 내용 삭제

	long	count = 0;
	stCodeName *pCN = NULL;
	POSITION	pos;
	for(pos=ptrList.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)ptrList.GetAt(pos);
		if(pCN)
		{
			((CListCtrl*)pWnd)->InsertItem(count, pCN->code);
			((CListCtrl*)pWnd)->SetItemText(count, 1, pCN->name);
			count++;
		}
		ptrList.GetNext(pos);
	}
	return;
}

void SetCodeNameToCombo(CWnd *pWnd, CPtrList& ptrList)
{
	((CComboBox*)pWnd)->ResetContent(); // 기존 내용 삭제

	CString	str;
	stCodeName *pCN = NULL;
	POSITION	pos;
	for(pos=ptrList.GetHeadPosition(); pos != NULL; )
	{
		pCN = (stCodeName*)ptrList.GetAt(pos);
		if(pCN)
		{
			str.Format("%s : %s", pCN->code, pCN->name);
			((CComboBox*)pWnd)->AddString(str);
		}
		ptrList.GetNext(pos);
	}
	return;
}

void ipStrToAddr(LPCSTR str, BYTE *pIP)
{
	// IP 초기화
	pIP[0] = pIP[1] = pIP[2] = pIP[3] = 0;
	
	CString	strIP = str;
	long	strLen = strlen(str);
	char buf[4];

	int s = 0, e = 0;

	for(int i = 0; i < 4; i++)
	{
		e = strIP.Find(".", s);
		memset(buf, 0, sizeof buf);
		if(e == -1) e = strIP.GetLength(); 
		memcpy(buf, strIP.Mid(s), e-s);
		pIP[i] = (BYTE)atoi(buf);		
		s = min(e+1, strLen);
	}
}

CString	ipLongToStr(long ip)
{
	CString str;
	BYTE bip[5]={0,};
	memcpy(bip, &ip, 4);
	str.Format("%d.%d.%d.%d", bip[0], bip[1], bip[2], bip[3]);
	return str;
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

bool InsertIdInByteData(BYTE *data, int* length, int id, int idSize)
{
	int val = 0;
	int idx = 0;
	int	count = 0;
	
	if(*length < 4) return(false);
	idx = 0;
	memcpy(&count, &data[idx], 4); // 4Byte Count
	idx += 4;
	for(int i=0; i<count;i++)
	{
		val = 0;
		memcpy(&val, &data[idx], idSize);
		if(val == id) return(false);
		idx += idSize;
	}
	memcpy(&data[idx], &id, idSize);
	count++;
	memcpy(&data[0], &count, 4);
	*length += idSize;
	return(true);
}

bool FindIdInByteArray(CByteArray& aData, int id, int idSize)
{
	int val = 0;
	int idx = 0;
	int	count = 0;
	
	if(aData.GetSize() < 4) return(false);
	memcpy(&count, &aData.GetData()[idx], 4);
	idx += 4;
	for(int i=0; i<count;i++)
	{
		val = 0;
		memcpy(&val, &aData.GetData()[idx], idSize);
		if(val == id) return true;
		idx += idSize;
	}
	return false;
}
// time Data 4Byte Fixed
bool GetTimeInByteArray(CByteArray& aData, int id, int idSize, BYTE *retTime)
{
	int val = 0;
	int idx = 0;
	int	count = 0;
	
	if(aData.GetSize() < 4) return(false);
	memcpy(&count, &aData.GetData()[idx], 4);
	idx += 4;
	for(int i=0; i<count;i++)
	{
		val = 0;
		memcpy(&val, &aData.GetData()[idx], idSize);
		idx += idSize;
		if(val == id)
		{
			memcpy(retTime, &aData.GetData()[idx], 4); // Time Copy
			return(true);
		}
		idx += 4; // Time Value Skip

	}
	return(false);
}

bool InsertIdInByteArray(CByteArray& aData, int id, int idSize)
{
	int val = 0;
	int idx = 0;
	int	count = 0;
	int	size;
	
	size = aData.GetSize();
	if(size < 4) // 기존 Data 없음
	{
		aData.SetSize(4);
		memcpy(&aData.GetData()[idx], &count, 4);
		size = 4;
	}
	memcpy(&count, &aData.GetData()[idx], 4);
	idx += 4;
	for(int i=0; i<count;i++)
	{
		val = 0;
		memcpy(&val, &aData.GetData()[idx], idSize);
		if(val == id) return(true);
		idx += idSize;
	}
	// Not Exist
	count++;
	CByteArray temp;
	temp.SetSize(idSize);
	memcpy(temp.GetData(), &id, idSize);
	aData.InsertAt(idx, &temp);
	memcpy(&aData.GetData()[0], &count, 4);
	return(true);
}

// more Max : 0, exist :1 insert:2
BYTE InsertIdInByteDataLessMax(BYTE *data, long *len, long id, int idSize, int maxnum)
{
	int		idx = 0;
	long	val = 0;
	long	count = 0;
	
	if(*len < 4) // 기존 Data 없음
	{
		memcpy(&data[idx], &count, 4);
		*len = 4;
	}
	memcpy(&count, &data[idx], 4);
	idx += 4;
	for(int i=0; i<count;i++)
	{
		memcpy(&val, &data[idx], idSize);
		if(val == id) return(1);
		idx += idSize;
	}
	// Not Exist
	count++;
	if(count > maxnum) return(0);
	memcpy(&data[idx], &id, idSize);
	memcpy(&data[0], &count, 4);
	*len += idSize;
	return(2);
}

BOOL CALLBACK dlgProc(HWND hDlg, UINT message, WPARAM wParam, LPARAM lParam)
{
	HWND	hPar;
	RECT	rc;
	int		cx, cy;
	POINT	pt;

    switch (message)
    {
        case WM_INITDIALOG:
			GetClientRect(hDlg, &rc);
			cx = rc.right - rc.left;
			cy = rc.bottom - rc.top;
			hPar = GetParent(hDlg);
			GetClientRect(hPar, &rc);
			pt.x = (rc.right - rc.left) / 2 - cx / 2;
			pt.y = (rc.bottom - rc.top) / 2 - cy / 2;
			ClientToScreen(hPar, &pt);
			MoveWindow(hDlg, pt.x, pt.y, cx, cy, TRUE);
			break;
		case WM_CTLCOLORDLG :
			return((LONG)GetStockObject(GRAY_BRUSH));	
		case WM_CTLCOLORSTATIC :
			SetBkMode((HDC)wParam, TRANSPARENT);
			return((LONG)GetStockObject(GRAY_BRUSH));	
	}
    return (0L);
}

// 전날 00:00기준 3일간 HHMM을 분단위 값으로(0분에서 4319분까지)
long ConvDHHMMtoMinute(CString str) {return(ConvDHHMMtoMinute(str.GetBuffer(0)));}
long ConvDHHMMtoMinute(char *str)
{
	int	length = strlen(str);
	if(length > 10) return -1;

	char	dayMark = 0x00;
	char	hh[11], mm[11];
	memset(hh, 0x00, 11);
	memset(mm, 0x00, 11);
	int	hi = 0, mi = 0;

	bool	bColon = false;
	
	for(int i=0; i<length; i++)
	{
		if(!iswdigit(str[i]))
		{
			if(str[i] == ':')
			{
				if(bColon) return -1; // ':' 또나왔음
				else
				{
					if(hi == 0) return -1; // 시값 없음
					bColon = true;
				}
			}
			else if(str[i] == '-')
			{
				if(hi > 0) return -1; // 시값 이후 문자 Error
				if(dayMark == 0x00 || dayMark == ' ') dayMark = '-';
				else return -1;
			}
			else if(str[i] == '+')
			{
				if(hi > 0) return -1; // 시값 이후 문자 Error
				if(dayMark == 0x00 || dayMark == ' ') dayMark = '+';
				else return -1;
			}
			else if(str[i] == ' ')
			{
				if(hi > 0) return -1; // 시값 이후 문자 Error
				if(dayMark == 0x00 || dayMark == ' ') dayMark = ' ';
				else return -1;
			}
			else return -1;
		}
		else
		{
			if(!bColon) hh[hi++] = str[i];
			else mm[mi++] = str[i];
		}
	}

	if(hi == 4 && mi == 0) // 숫자4개만 입력시 ==> 시2:분2 로 인정
	{
		mm[0] = hh[2]; hh[2] = 0x00;
		mm[1] = hh[3]; hh[3] = 0x00;
		hi = 2; mi = 2;
	}

	long h = atol(hh);
	long m = atol(mm);
	if(h > 23 || m > 59) return -1; // 시값, 분값 정상치 초과
	long hm = (h*60) + m;
	if(dayMark == '-') return (hm);
	else if(dayMark == '+') return (2880 + hm);
	else return (1440 + hm);
}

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

// 분단위(mmmm) 혹은 시간(hhhh:mm)을 분단위 처리
long ConvHHMMtoMinute(CString str, long minuteDigit){return(ConvHHMMtoMinute(str.GetBuffer(0), minuteDigit));}
long ConvHHMMtoMinute(char *str, long minuteDigit)
{
	int	length = strlen(str);
	if(length > 10) return -1;

	char	dayMark = 0x00;
	char	hh[11], mm[11];
	memset(hh, 0x00, 11);
	memset(mm, 0x00, 11);
	int	hi = 0, mi = 0;

	bool	bColon = false;
	
	for(int i=0; i<length; i++)
	{
		if(!iswdigit(str[i]))
		{
			if(str[i] == ':')
			{
				if(bColon) return -1; // ':' 또나왔음
				else
				{
					if(hi == 0) return -1; // 시값 없음
					bColon = true;
				}
			}
			else if(str[i] == ' ')
			{
				if(hi > 0) return -1; // 시값 이후 문자 Error
				if(dayMark == 0x00 || dayMark == ' ') dayMark = ' ';
				else return -1;
			}
			else return -1;
		}
		else
		{
			if(!bColon) hh[hi++] = str[i];
			else mm[mi++] = str[i];
		}
	}

	if(!bColon && mi == 0) // ':'없으면서 분값이 없음
	{
		if(hi == 4) // 숫자4개 입력시 ==> 시2:분2 로 인정
		{
			mm[0] = hh[2]; hh[2] = 0x00;
			mm[1] = hh[3]; hh[3] = 0x00;
			hi = 2; mi = 2;
		}
		else // 시간값 모두 분처리
		{
			mi = hi;
			memcpy(mm, hh, mi);
			memset(hh, 0x00, 11);
			hi  = 0;
		}
	}

	long h = atol(hh);
	long m = atol(mm);
	if(bColon && m > 59) return -1; // 분값 정상치 초과
	return ((h*60) + m);
}

// 분값을 무조건 시분(hhhh:mm)형태로 처리 - 시간단위 제한없음
CString ConvHHMMfromMinute(long tm, long minuteDigit)
{
	CString str;
	str.GetBuffer(10);
	ConvHHMMfromMinute(str.GetBuffer(0), tm, minuteDigit);
	return str;
}

bool ConvHHMMfromMinute(char *str, long tm, long minuteDigit)
{
	long	hh = tm / 60;
	long	mm = tm % 60;

	if(minuteDigit == 0) // 시분형태 표시
	{
		if(tm < 0)
		{
			sprintf(str, "--:--");
			return true;
		}
		else
		{
			sprintf(str, "%02d:%02d", hh, mm);
			return true;
		}
	}
	else // 숫자형태 표시
	{
		if(tm < 0)
		{
			sprintf(str, "--.--");
			return true;
		}
		else
		{
			CString strFmt;
			strFmt.Format("%%.%df", minuteDigit);
			sprintf(str, strFmt, tm / 60.0);
			return true;
		}
	}
}

// '4'->0x04,   'A|a'-> 0x0a
BYTE CharToByte(BYTE chr)
{
    BYTE    retVal;
    
    if(chr >= '0' && chr <= '9') retVal = chr - '0';
    else if(chr >= 'a' && chr <= 'f') retVal = chr - 'a' + 10;
    else if(chr >= 'A' && chr <= 'F') retVal = chr - 'A' + 10;
    else retVal = 0;
    return (retVal);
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

// 0x12, 0x34 ==> 0x1234
DWORD HexToVal(BYTE* str, BYTE length)
{
    DWORD   value, inc;
    BYTE    i, j, temp;
    
    value = 0;
    for(i=0; i<length; i++)
    {                        
        temp = str[length - i - 1];
        inc = 1;
        for(j=0;j<i;j++)
        {
            inc = inc * 0x100;
        }
        value = value + temp * inc;
    }                       
    return (value);
}

// "15A7", 16 --> 0x15A7  "637",10  -> 637
DWORD StrToVal(BYTE* str, BYTE length, BYTE base)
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

BOOL HexToStr(BYTE *target, BYTE *source, UINT length)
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

void ConvertErrorCode(long ErrorCode, BYTE* pErrorCode)
{
	char szErrorCode[5];
	sprintf(szErrorCode, "%04d", ErrorCode);
	memcpy(pErrorCode, szErrorCode, LEN_ERRORCODE);
}

bool IsErrorCode(BYTE* pErrorCode, long ErrorCode)
{
	char szErrorCode[5];
	sprintf(szErrorCode, "%04d", ErrorCode);
	if(!strncmp((char*)pErrorCode, szErrorCode, LEN_ERRORCODE)) return true;
	else return false;
}

int toSHA256(char* plain, char* cipher, long bufLen) 
{
	BYTE	cryptopwd[32] = {0,};
	long len = strlen(plain);

	sha256_execute((BYTE*)plain, len, cryptopwd);
	memset(cipher, 0x00, bufLen);
	HexToStr((BYTE*)cipher, cryptopwd, 32);
	
	return strlen(cipher);

}
#include "stdafx.h"
#include "UDBServer.h"
#include "Util.h"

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
	strLogFilePath.Format("%sLog\\UDBServer_log_%04d-%02d-%02d.txt", theApp.szInstallDir, tm.GetYear(), tm.GetMonth(), tm.GetDay());

	if((fplog = fopen(strLogFilePath, "a+b")) == NULL ) return;
	sprintf(sline, "%04d/%02d/%02d %02d:%02d:%02d %s\r\n", tm.GetYear(), tm.GetMonth(), tm.GetDay(), tm.GetHour(), tm.GetMinute(), tm.GetSecond(), msg);

	fwrite(sline, strlen(sline), 1, fplog);
	fclose( fplog );
}

bool AddParamList(PacketItem *ppi, BYTE type, long len, void *data, CRITICAL_SECTION csParam)
{
	ParamData *param = (ParamData*)malloc(sizeof ParamData);
	if(param == NULL) return false;

	EnterCriticalSection(&csParam);
	param->type = type;
	if(type == PMT_STRING) param->len = len + 1; // NULL포함 시키기 위해
	else param->len = len;
	param->data = (BYTE*)malloc(param->len);
	memcpy(param->data, data, param->len);
	ppi->paramList.AddTail(param);
	LeaveCriticalSection(&csParam);
	return true;
}

bool AddParamList(PacketItem *ppi, BYTE type, CString str, CRITICAL_SECTION csParam)
{
	ParamData *param = (ParamData*)malloc(sizeof ParamData);
	if(param == NULL) return false;
	
	EnterCriticalSection(&csParam);
	param->type = type;
	param->len = str.GetLength()+1;  // NULL포함 시키기 위해
	param->data = (BYTE*)malloc(param->len);
	memcpy(param->data, str.GetBuffer(0), param->len);
	ppi->paramList.AddTail(param);
	LeaveCriticalSection(&csParam);
	return true;
}

void RemoveParamList(PacketItem *ppi, CRITICAL_SECTION csParam)
{
	EnterCriticalSection(&csParam);
	ParamData *ppd;
	while(!ppi->paramList.IsEmpty())
	{
		ppd = (ParamData*)ppi->paramList.GetTail();
		free(ppd->data);
		free(ppd);
		ppi->paramList.RemoveTail();
	}
	LeaveCriticalSection(&csParam);
}

void RemoveColumnList(CPtrList& colList)
{
	ColumnInfo *pci;

	while(!colList.IsEmpty())
	{
		pci = (ColumnInfo*)colList.GetTail();
		free(pci->pBuf);
		free(pci->pLen);
		free(pci);
		colList.RemoveTail();
	}
}

void RemoveBindingList(CPtrList& bindList)
{
	BindingInfo *pbi;

	while(!bindList.IsEmpty())
	{
		pbi = (BindingInfo*)bindList.GetTail();
		free(pbi);
		bindList.RemoveTail();
	}
}

bool SendPacket(CMySocket *pSock, PacketItem *ppi, CRITICAL_SECTION csParam)
{
	EnterCriticalSection(&csParam);
	// 전송할 Packet 실제 길이 계산
	long	sendLen = 4 + 1;
	POSITION	pos;
	for(pos=ppi->paramList.GetHeadPosition(); pos != NULL; )
	{
		ParamData *param = (ParamData*)ppi->paramList.GetAt(pos);
		sendLen += 4 + 1 + param->len;
		ppi->paramList.GetNext(pos);
	}

	// length, type setting
	BYTE	*sendData = (BYTE*)malloc(sendLen);
	long	idx = 0;
	memcpy(&sendData[idx], &sendLen, 4); idx += 4;
	sendData[idx] = ppi->type; idx += 1;
	// parameter setting
	for(pos=ppi->paramList.GetHeadPosition(); pos != NULL; )
	{
		ParamData *param = (ParamData*)ppi->paramList.GetAt(pos);
		sendData[idx] = param->type; idx += 1;
		memcpy(&sendData[idx], &param->len, 4); idx += 4;
		memcpy(&sendData[idx], param->data, param->len); idx += param->len;
		ppi->paramList.GetNext(pos);
	}
	long	len = 0;
	idx = 0;
	while(idx < sendLen)
	{
		len = pSock->Send(&sendData[idx], sendLen-idx);
		if(len <= SOCKET_ERROR)
		{
			free(sendData);
			LeaveCriticalSection(&csParam);
			return false;
		}
		idx += len;
	}
	free(sendData);
	LeaveCriticalSection(&csParam);
	return true;
}

bool ParsingPacket(PacketItem *ppi, BYTE *recvData, long recvLen, CRITICAL_SECTION csParam)
{
	EnterCriticalSection(&csParam);
	// Packet Data 생성
	long idx = 4;
	ppi->type = recvData[idx]; idx += 1;  // Packet Type
	// Parameter List 생성
	while(idx < recvLen)
	{
		ParamData *param = (ParamData*)malloc(sizeof ParamData);
		param->type = recvData[idx]; idx += 1;
		memcpy(&param->len, &recvData[idx], 4); idx += 4;
		param->data = (BYTE*)malloc(param->len);
		memcpy(param->data, &recvData[idx], param->len); idx += param->len;
		ppi->paramList.AddTail(param);
	}
	LeaveCriticalSection(&csParam);
	return true;
}

void ErrorProcess(BYTE type, LPCSTR code)
{
	CString	str;
	str.Format("(0x%02X) [%s]", type, code);
	message_output(str);
	return;
}

CString GetLastErrorCode()
{
	CString str;
	DWORD err = GetLastError();
	str.Format("%d", err);
	return str;
}

CString GetSqlErrorCode(HENV hEnv, HDBC hDbc, HSTMT hStmt)
{
	char	str[10];
	char	pszError[1024];
	LONG	lNativeError;
	SHORT	nMsgLen, nMaxLen = 1024;

	if(hEnv == NULL)
	{
		strcpy(str, ERR_ALLOCHENV);
	}
	else if(hDbc == NULL)
	{
		strcpy(str, ERR_ALLOCHDBC);
	}
	else if(hStmt == NULL)
	{
		strcpy(str, ERR_ALLOCSTMT);
	}
	else
	{
		SQLError(hEnv, hDbc, hStmt, (UCHAR*)str, &lNativeError, (UCHAR FAR*)pszError, nMaxLen, &nMsgLen);
	}
	return str;
}


// 0:체크없음 기타:초단위 체크
void WatchDog_Enable(bool fEnable)
{

	if(fEnable) // 사용함
	{
		theApp.WriteProfileString("UDB_WATCHDOG", "WatchDog_Enable", "T");
	}
	else // 사용안함
	{
		theApp.WriteProfileString("UDB_WATCHDOG", "WatchDog_Enable", "F");
	}
}

void WatchDog_Check()
{
	SYSTEMTIME	st;
	GetLocalTime(&st);
	
	CString str;
	str.Format("%04d-%02d-%02d %02d:%02d:%02d", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
	
	theApp.WriteProfileString("UDB_WATCHDOG", "WatchDog_MainFrame", str);
}

void GFSleep(DWORD dwWait)	//이재우
{
	DWORD dwLastTime = 0;
	MSG msg;
	
	dwLastTime = GetTickCount();
	
	while (GetTickCount() - dwLastTime < dwWait)
	{
		if(PeekMessage(&msg,0,(UINT)NULL,(UINT)NULL,PM_REMOVE)) 
		{
			TranslateMessage(&msg);
			DispatchMessage(&msg);
		}
	}
	return;
}
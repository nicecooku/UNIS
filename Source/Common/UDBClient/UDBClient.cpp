// UDBClient.cpp : implementation file
//

//#include "stdafx.h"
//#include APP_HEADER_FILE

#include "UDBClient.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CUDBClient
#define MAX_SOCKETBUFSIZE	21000	// Buffer Size
#define RECV_TIMEOUT		180000	// 기본 180초(3분) Recv 타임아웃

CUDBClient::CUDBClient()
{
	InitializeCriticalSection(&m_cs);

	strMsgFold = "C:\\"; // 기본 메세지 폴더
	odbcName = _T("");
	regState = 0; // 초기는 미확인 상태
	fConnSvr = false;
	fStateDB = false;
}

CUDBClient::~CUDBClient()
{
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	odbcName = _T("");
	if(fConnSvr) Close();
	DeleteCriticalSection(&m_cs);
}

/////////////////////////////////////////////////////////////////////////////
// CUDBClient member functions
void CUDBClient::OnClose(int nErrorCode) 
{
	regState = 0; // 초기는 미확인 상태
	fConnSvr = false; // 현재 단절상태
	fStateDB = false;	// DB 상태 비정상

	CMySocket::OnClose(nErrorCode);
}

BYTE CUDBClient::GetErrorCode(LPSTR code)
{
	strcpy(code, errCode);
	return errType;
}

void CUDBClient::ErrorMessage(LPCSTR msg)
{
	CString str;
	str = ErrorString(msg);
#ifndef _SAMSUNG_SDS
	AfxMessageBox(str);
#endif
}

CString CUDBClient::ErrorString(LPCSTR msg)
{
	CString str;
	str.Format("[ODBC:%s, ErrorCode:%s]", odbcName, errCode);

	switch(errType)
	{
	case PMT_ERRORCMD:
		str += "UDB Protocal Error.!!!";
		break;
	case PMT_ERRORSYS:
		str += "UDB System Error.!!!";
		break;
	case PMT_ERRORSOCK:
		str += "UDB Socket Error.!!!";
		break;
	case PMT_ERRORDB:
		str += "UDB SQL Error.!!!";
		break;
	case PMT_ERRORETC:
		str += "UDB Extra Error.!!!";
		break;
	}
	str += "\r\n";
	str += msg;
	return str;
}

// 0:OK else:Error Type
BYTE CUDBClient::svrConnect(LPCSTR ip, UINT port, char *pszVersion)
{
	EnterCriticalSection(&m_cs);

	if(fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_RECONNECT;
		LeaveCriticalSection(&m_cs); // Fetch 계열 전체 종료 ==> by kks
		return RSP_ERROR;
	}

	fConnSvr = false;
	if(!Create())
	{
		errType = PMT_ERRORSOCK;
		errCode = _GetLastErrorCode();
		LeaveCriticalSection(&m_cs); // Fetch 계열 전체 종료 ==> by kks
		return RSP_ERROR;
	}

	// Recv TimeOut 지정
	int nRecvTimeout = RECV_TIMEOUT;
	SetSockOpt(SO_RCVTIMEO, (char *)&nRecvTimeout, sizeof(nRecvTimeout), SOL_SOCKET);

	if(!Connect(ip, port))
	{
		errType = PMT_ERRORSOCK;
		errCode = _GetLastErrorCode();
		Close();
		LeaveCriticalSection(&m_cs); // Fetch 계열 전체 종료 ==> by kks
		return RSP_ERROR;
	}
	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_SVRCONNECT;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK)
	{
		fConnSvr = true;
		retVal = rpi.type;
		// Get Version
		if(pszVersion)
		{
			ParamData *ppd;
			POSITION pos = rpi.paramList.GetHeadPosition();
			if(pos != NULL)
			{
				ppd = (ParamData*)rpi.paramList.GetNext(pos);
				strncpy(pszVersion, (char*)ppd->data, SIZE_APP_VERSION);
			}
		}
	}
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

	LeaveCriticalSection(&m_cs); // Fetch 계열 전체 종료 ==> by kks
	return retVal;
}

BYTE CUDBClient::svrDisconnect()
{
	EnterCriticalSection(&m_cs);
	Close();
	fConnSvr = false;
	fStateDB = false;
	LeaveCriticalSection(&m_cs);
	return RSP_OK;
}

// ACCESS 에서만 정상처리(단 연결된 상태에서만 가능)
BYTE CUDBClient::dbGetMDBPath(PSTR pszPath)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	BYTE retVal = RSP_OK;
	spi.type = CMD_GETMDBPATH;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;

	if(retVal == RSP_OK)
	{
		// Parsing Column Data
		ParamData *ppd;
		POSITION pos = rpi.paramList.GetHeadPosition();
		if(pos != NULL)
		{
			ppd = (ParamData*)rpi.paramList.GetNext(pos);
			if(pszPath) strncpy(pszPath, (char*)ppd->data, 255);
		}
	}
	else
	{
		dbType = DB_UNKNOWN;
	}

	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

// 반드시 DB Disconnect 상태에서 처리됨
BYTE CUDBClient::dbGetSource(LPCSTR on, LPCSTR ou, LPCSTR op, PSTR pszDesp)
{
	EnterCriticalSection(&m_cs);

	odbcName = on;
	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	regState = 0; // 미확인

	// Make Packet Data
	_AddParamList(&spi, PMT_STRING, strlen(on), on);
	_AddParamList(&spi, PMT_STRING, strlen(ou), ou);
	_AddParamList(&spi, PMT_STRING, strlen(op), op);

	// Send & Recv Packet
	BYTE  retVal = RSP_OK;
	spi.type = CMD_ODBCGETSOURCE;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;

	if(retVal == RSP_OK)
	{
		regState = 1; // 등록확인
		// Parsing Column Data
		ParamData *ppd;
		POSITION pos = rpi.paramList.GetHeadPosition();
		ppd = (ParamData*)rpi.paramList.GetNext(pos);
		if(ppd->len == 4) memcpy(&dbType, ppd->data, ppd->len);
		if(pos != NULL) 
		{
			ppd = (ParamData*)rpi.paramList.GetNext(pos);
			if(pszDesp) strncpy(pszDesp, (char*)ppd->data, 255);
		}
	}
	else
	{
		regState = 2; // 미등록확인
		dbType = DB_UNKNOWN;
	}
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	LeaveCriticalSection(&m_cs);
	return retVal;
}

// 반드시 DB Disconnect 상태에서 처리됨
BYTE CUDBClient::dbSetEntry(LPCSTR pDSN, long dbType, LPCSTR strPath, LPCSTR strFile)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	_AddParamList(&spi, PMT_STRING, strlen(pDSN), pDSN);
	_AddParamList(&spi, PMT_VALUE4, 4, &dbType);
	_AddParamList(&spi, PMT_STRING, strlen(strPath), strPath);
	_AddParamList(&spi, PMT_STRING, strlen(strFile), strFile);

	// Send & Recv Packet
	BYTE  retVal = RSP_OK;
	spi.type = CMD_ODBCSETENTRY;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;

	if(retVal == RSP_OK) regState = 1; // 등록확인

	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

// 0:OK, else:Error Type
BYTE CUDBClient::dbConnectOption(long fIsolate, long param2, long param3)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	// Make Packet Data
	_AddParamList(&spi, PMT_VALUE4, 4, &fIsolate);
	_AddParamList(&spi, PMT_VALUE4, 4, &param2);
	_AddParamList(&spi, PMT_VALUE4, 4, &param3);

	// Send & Recv Packet
	BYTE  retVal = RSP_OK;
	spi.type = CMD_CONNECTOPT;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;

	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	LeaveCriticalSection(&m_cs);
	return retVal;
}

// 0:OK, else:Error Type
BYTE CUDBClient::dbConnect(LPCSTR on, LPCSTR ou, LPCSTR op)
{
	EnterCriticalSection(&m_cs);

	odbcName = on;
	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	// Make Packet Data
	_AddParamList(&spi, PMT_STRING, strlen(on), on);
	_AddParamList(&spi, PMT_STRING, strlen(ou), ou);
	_AddParamList(&spi, PMT_STRING, strlen(op), op);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_DBCONNECT;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;

	if(retVal == RSP_OK) fStateDB = true;

	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbDisconnect()
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	fStateDB = false;

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_DISCONNECT;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbRecordRead(LPCSTR tName, int count, LPCSTR wq, ...)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}
	if(count <= 0)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_FORMAT;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	CString	query = "select ";
	char	*colName;
	int		idx = 0;

	va_list	marker;
	va_start(marker, wq);

	long colLen = 0;
	BYTE *colBuffer = NULL;
	while(true)
	{
		ColumnInfo *pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		colName = va_arg(marker, char*);
		pci->type = va_arg(marker, BYTE);
		pci->pBuf = va_arg(marker, void*);
		pci->size = va_arg(marker, int);
		pci->pLen = va_arg(marker, long *);
		query += colName;
		if(colBuffer == NULL) colBuffer = (BYTE*)malloc(5);
		else colBuffer = (BYTE*)realloc(colBuffer, colLen + 5);
		colBuffer[colLen] = pci->type; colLen += 1;
		memcpy(&colBuffer[colLen], &pci->size, 4); colLen += 4;
		colList.AddTail(pci);
		idx++;
		if(idx >= count) break; // end
		query += ", "; // Insert Separate
	}
	va_end(marker);
	CString	tStr;
	tStr.Format(" from %s %s", tName, wq);
	query += tStr;

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, query.GetLength(), query.GetBuffer(0));
	_AddParamList(&spi, PMT_COLTYPE, colLen, colBuffer);
	free(colBuffer);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_RECORDREAD;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;

	if(retVal == RSP_OK)
	{
		retVal = rpi.type;
		if(retVal == RSP_OK)
		{
			// Parsing Column Data
			ParamData *ppd = (ParamData*)rpi.paramList.GetHead();
			idx = 0;
			POSITION pos = colList.GetHeadPosition();
			while(pos)
			{
				ColumnInfo *pci = (ColumnInfo*)colList.GetNext(pos);
				memcpy(pci->pLen, &ppd->data[idx], 4); idx += 4;
				memcpy(pci->pBuf, &ppd->data[idx], *pci->pLen); idx += *pci->pLen;
				// COL_CHAR, COL_VCHAR, COL_LVCHAR 타입은 String으로 간주 Null Terminate처리함.
				// 단 Buffer Size > data Length 경우만 처리함.
				if(pci->type == COL_CHAR || pci->type == COL_VCHAR || pci->type == COL_LVCHAR)
				{
					if(pci->size > *pci->pLen) ((char*)pci->pBuf)[*pci->pLen] = NULL;
				}
			}
		}
	}
	_RemoveColumnList(colList);
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbFetchBindCol(LPCSTR wq, int count, ...)
{
	EnterCriticalSection(&m_cs); // FetchEnd에서 무조건 해제함으로 무조건 Enter들어가 줘야함 ==> by kks

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		return RSP_ERROR;
	}
	if(count <= 0)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_FORMAT;
		return RSP_ERROR;
	}

	CString	query = wq;
	char	*colName;
	int		idx = 0;

	va_list	marker;
	va_start(marker, count);

	long colLen = 0;
	BYTE *colBuffer = NULL;

	while(true)
	{
		ColumnInfo *pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		colName = va_arg(marker, char*);
		pci->type = va_arg(marker, BYTE);
		pci->pBuf = va_arg(marker, void*);
		pci->size = va_arg(marker, int);
		pci->pLen = va_arg(marker, long *);

		// Make Column Data
		if(colBuffer == NULL) colBuffer = (BYTE*)malloc(5);
		else colBuffer = (BYTE*)realloc(colBuffer, colLen + 5);
		colBuffer[colLen] = pci->type; colLen += 1;
		memcpy(&colBuffer[colLen], &pci->size, 4); colLen += 4;
		colList.AddTail(pci);
		idx++;
		if(idx >= count) break; // end
	}

	va_end(marker);

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, query.GetLength(), query.GetBuffer(0));
	_AddParamList(&spi, PMT_COLTYPE, colLen, colBuffer);
	free(colBuffer);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_FETCHBINDCOL;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

//	LeaveCriticalSection(&m_cs);

	return retVal;
}


BYTE CUDBClient::dbFetchRead(LPCSTR tName, int count, LPCSTR wq, ...)
{
	EnterCriticalSection(&m_cs); // FetchEnd에서 무조건 해제함으로 무조건 Enter들어가 줘야함 ==> by kks

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		return RSP_ERROR;
	}
	if(count <= 0)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_FORMAT;
		return RSP_ERROR;
	}

	CString	query = "select ";
	char	*colName;
	int		idx = 0;

	va_list	marker;
	va_start(marker, wq);

	long colLen = 0;
	BYTE *colBuffer = NULL;

	while(true)
	{
		ColumnInfo *pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		colName = va_arg(marker, char*);
		pci->type = va_arg(marker, BYTE);
		pci->pBuf = va_arg(marker, void*);
		pci->size = va_arg(marker, int);
		pci->pLen = va_arg(marker, long *);
		query += colName;
		// Make Column Data
		if(colBuffer == NULL) colBuffer = (BYTE*)malloc(5);
		else colBuffer = (BYTE*)realloc(colBuffer, colLen + 5);
		colBuffer[colLen] = pci->type; colLen += 1;
		memcpy(&colBuffer[colLen], &pci->size, 4); colLen += 4;
		colList.AddTail(pci);
		idx++;
		if(idx >= count) break; // end
		query += ", "; // Insert Separate
	}

	va_end(marker);
	CString	tStr;
	tStr.Format(" from %s %s", tName, wq);
	query += tStr;

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, query.GetLength(), query.GetBuffer(0));
	_AddParamList(&spi, PMT_COLTYPE, colLen, colBuffer);
	free(colBuffer);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_FETCHREAD;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

//	LeaveCriticalSection(&m_cs);

	return retVal;
}

BYTE CUDBClient::dbFetchGet()
{
	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		return RSP_ERROR;
	}

	// Create Packet Item
	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_FETCHGET;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK)
	{
		retVal = rpi.type;
		if(retVal == RSP_OK)
		{
			// Parsing Column Data
			ParamData *ppd = (ParamData*)rpi.paramList.GetHead();
			long idx = 0;
			POSITION pos = colList.GetHeadPosition();
			while(pos)
			{
				ColumnInfo *pci = (ColumnInfo*)colList.GetNext(pos);
				memcpy(pci->pLen, &ppd->data[idx], 4); idx += 4;
				memcpy(pci->pBuf, &ppd->data[idx], *pci->pLen); idx += *pci->pLen;

				// COL_CHAR, COL_VCHAR, COL_LVCHAR 타입은 String으로 간주 Null Terminate처리함.
				// 단 Buffer Size > data Length 경우만 처리함.
				if(pci->type == COL_CHAR || pci->type == COL_VCHAR || pci->type == COL_LVCHAR)
				{
					if(pci->size > *pci->pLen) ((char*)pci->pBuf)[*pci->pLen] = NULL;
				}
			}
		}
	}
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

	return retVal;
}

BYTE CUDBClient::dbRecordWrite(LPCSTR tName, int count, ...)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}
	if(count <= 0)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_FORMAT;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	CString	query;
	query.Format("insert into %s(", tName);

	char	*colName;
	int		idx = 0;

	va_list	marker;
	va_start(marker, count);

	long colLen = 0;
	BYTE *colBuffer = NULL;
	while(true)
	{
		ColumnInfo *pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		colName = va_arg(marker, char*);
		pci->type = va_arg(marker, BYTE);
		pci->pBuf = va_arg(marker, void*);
		pci->size = va_arg(marker, int);
		query += colName;
		// Make Column Data
		if(colBuffer == NULL) colBuffer = (BYTE*)malloc(5 + pci->size);
		else colBuffer = (BYTE*)realloc(colBuffer, colLen + 5 + pci->size);
		colBuffer[colLen] = pci->type; colLen += 1;
		memcpy(&colBuffer[colLen], &pci->size, 4); colLen += 4;
		memcpy(&colBuffer[colLen], pci->pBuf, pci->size); colLen += pci->size;
		colList.AddTail(pci);
		idx++;
		if(idx >= count) break; // end
		query += ", "; // Insert Separate
	}
	va_end(marker);

	query += ") values (";
	for(idx=1; idx < count; idx++) query += "?, ";
	query += "?)";

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, query.GetLength(), query.GetBuffer(0));
	_AddParamList(&spi, PMT_COLITEM, colLen, colBuffer);
	free(colBuffer);
	
	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_RECORDWRITE;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbFetchWrite(LPCSTR tName, int count, ...)
{
	EnterCriticalSection(&m_cs); // FetchEnd에서 무조건 해제함으로 무조건 Enter들어가 줘야함 ==> by kks

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		return RSP_ERROR;
	}
	if(count <= 0)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_FORMAT;
		return RSP_ERROR;
	}

	CString	query;
	query.Format("insert into %s(", tName);

	char	*colName;
	int		idx = 0;

	va_list	marker;
	va_start(marker, count);

	long colLen = 0;
	BYTE *colBuffer = NULL;
	while(true)
	{
		ColumnInfo *pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		colName = va_arg(marker, char*);
		pci->type = va_arg(marker, BYTE);
		pci->pBuf = va_arg(marker, void*);
		pci->size = va_arg(marker, int);
		pci->pLen = va_arg(marker, long *);
		query += colName;
		// Make Column Data
		if(colBuffer == NULL) colBuffer = (BYTE*)malloc(5);
		else colBuffer = (BYTE*)realloc(colBuffer, colLen + 5);
		colBuffer[colLen] = pci->type; colLen += 1;
		memcpy(&colBuffer[colLen], &pci->size, 4); colLen += 4;
		colList.AddTail(pci);
		idx++;
		if(idx >= count) break; // end
		query += ", "; // Insert Separate
	}
	va_end(marker);

	query += ") values (";
	for(idx=1; idx < count; idx++) query += "?, ";
	query += "?)";

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, query.GetLength(), query.GetBuffer(0));
	_AddParamList(&spi, PMT_COLTYPE, colLen, colBuffer);
	free(colBuffer);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_FETCHWRITE;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

//	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbFetchPut()
{
	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		return RSP_ERROR;
	}

	long colLen = 0;
	BYTE *colBuffer = NULL;
	POSITION pos = colList.GetHeadPosition();
	while(pos != NULL)
	{
		ColumnInfo *pci = (ColumnInfo*)colList.GetNext(pos);
		if(colBuffer == NULL) colBuffer = (BYTE*)malloc(4 + *pci->pLen);
		else colBuffer = (BYTE*)realloc(colBuffer, colLen + 4 + *pci->pLen);
		memcpy(&colBuffer[colLen], pci->pLen, 4); colLen += 4;
		memcpy(&colBuffer[colLen], pci->pBuf, *pci->pLen); colLen += *pci->pLen;
	}

	// Create Packet Item
	_AddParamList(&spi, PMT_COLDATA, colLen, colBuffer);
	free(colBuffer);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_FETCHPUT;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

	return retVal;
}

BYTE CUDBClient::dbFetchEnd()
{
	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		_RemoveParamList(&spi);
		_RemoveParamList(&rpi);
		_RemoveColumnList(colList);
		LeaveCriticalSection(&m_cs); // Fetch 계열 전체 종료 ==> by kks
		return RSP_ERROR;
	}

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_FETCHEND;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	LeaveCriticalSection(&m_cs); // Fetch 계열 전체 종료 ==> by kks
	return retVal;
}

BYTE CUDBClient::dbRecordUpdate(LPCSTR tName, int count, LPCSTR wq, ...)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}
	if(count <= 0)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_FORMAT;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	CString	query;
	query.Format("update %s set ", tName);

	char	*colName;
	int		idx = 0;

	va_list	marker;
	va_start(marker, wq);

	long colLen = 0;
	BYTE *colBuffer = NULL;
	while(true)
	{
		ColumnInfo *pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		colName = va_arg(marker, char*);
		pci->type = va_arg(marker, BYTE);
		pci->pBuf = va_arg(marker, void*);
		pci->size = va_arg(marker, int);
		query += colName;
		// Make Column Data
		if(colBuffer == NULL) colBuffer = (BYTE*)malloc(5 + pci->size);
		else colBuffer = (BYTE*)realloc(colBuffer, colLen + 5 + pci->size);
		colBuffer[colLen] = pci->type; colLen += 1;
		memcpy(&colBuffer[colLen], &pci->size, 4); colLen += 4;
		memcpy(&colBuffer[colLen], pci->pBuf, pci->size); colLen += pci->size;
		colList.AddTail(pci);
		idx++;
		if(idx >= count) break; // end
		query += "=?, "; // Insert Separate
	}
	va_end(marker);

	CString	tStr;
	tStr.Format("=? %s", wq); // Add Condition
	query += tStr;

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, query.GetLength(), query.GetBuffer(0));
	_AddParamList(&spi, PMT_COLITEM, colLen, colBuffer);
	free(colBuffer);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_RECORDUPDATE;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbRecordDelete(LPCSTR tName, LPCSTR wq)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}
	
	CString	query;
	query.Format("delete from %s %s", tName, wq);

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, query.GetLength(), query.GetBuffer(0));

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_EXECUTEQUERY;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

// 독립형 UDB에서는 에러남("ISTRS")
BYTE CUDBClient::dbSetTransactMode(long mode)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	// Create Packet Item
	_AddParamList(&spi, PMT_VALUE4, 4, &mode);

	BYTE retVal = RSP_OK;
	spi.type = CMD_SETTRANSACTMODE;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbGetRecordCount(LPCSTR tName, LPCSTR wq, long *pRet)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, strlen(tName), tName);
	_AddParamList(&spi, PMT_STRING, strlen(wq), wq);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_GETRECORDCOUNT;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;

	if(retVal == RSP_OK)
	{
		retVal = rpi.type;
		if(retVal == RSP_OK)
		{
			// Parsing Column Data
			ParamData *ppd = (ParamData*)rpi.paramList.GetHead();
			if(ppd->type == PMT_VALUE4 && ppd->len == 4)
			{
				memcpy(pRet, ppd->data, 4);
			}
			else
			{
				*pRet = -1;
			}
		}
	}
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbGetFieldLength(LPCSTR tName, LPCSTR fName, LPCSTR wq, long *pRet)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, strlen(tName), tName);
	_AddParamList(&spi, PMT_STRING, strlen(fName), fName);
	_AddParamList(&spi, PMT_STRING, strlen(wq), wq);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_GETFIELDLENGTH;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;

	if(retVal == RSP_OK)
	{
		retVal = rpi.type;
		if(retVal == RSP_OK)
		{
			// Parsing Column Data
			ParamData *ppd = (ParamData*)rpi.paramList.GetHead();
			if(ppd->type == PMT_VALUE4 && ppd->len == 4)
			{
				memcpy(pRet, ppd->data, 4);
			}
			else
			{
				*pRet = -1;
			}
		}
	}
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbExecuteQuery(LPCSTR query)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, strlen(query), query);

	BYTE retVal = RSP_OK;
	spi.type = CMD_EXECUTEQUERY;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbTestFunc(LPCSTR query)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, strlen(query), query);

	BYTE retVal = RSP_OK;
	spi.type = CMD_TESTFUNC;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

// 독립형 UDB에서는 에러남("ISTRS")
BYTE CUDBClient::dbExecuteTransact(long endTran)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}


	// Create Packet Item
	_AddParamList(&spi, PMT_VALUE4, 4, &endTran);

	BYTE retVal = RSP_OK;
	spi.type = CMD_EXECUTETRANSACT;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

BYTE CUDBClient::dbBackup(LPCSTR strFileName)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, strlen(strFileName), strFileName);

	BYTE retVal = RSP_OK;
	spi.type = CMD_BACKUPDB;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	if(retVal == RSP_OK) retVal = rpi.type;
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveColumnList(colList);

	LeaveCriticalSection(&m_cs);
	return retVal;
}

bool CUDBClient::_AddParamList(PacketItem *ppi, BYTE type, long len, const void *data)
{
	ParamData *param = (ParamData*)malloc(sizeof ParamData);
	if(param == NULL) return false;
	param->type = type;
	if(type == PMT_STRING) param->len = len + 1; // NULL포함 시키기 위해
	else param->len = len;
	param->data = (BYTE*)malloc(param->len);
	memcpy(param->data, data, param->len);
	ppi->paramList.AddTail(param);
	return true;
}

void CUDBClient::_RemoveParamList(PacketItem *ppi)
{
	ParamData *ppd;
	while(!ppi->paramList.IsEmpty())
	{
		ppd = (ParamData*)ppi->paramList.GetTail();
		free(ppd->data);
		free(ppd);
		ppi->paramList.RemoveTail();
	}
}

void CUDBClient::_RemoveColumnList(CPtrList& colList)
{
	ColumnInfo *pci;

	while(!colList.IsEmpty())
	{
		pci = (ColumnInfo*)colList.GetTail();
		free(pci);
		colList.RemoveTail();
	}
}

void CUDBClient::_RemoveBindingList(CPtrList& bindList)
{
	BindingInfo *pbi;

	while(!bindList.IsEmpty())
	{
		pbi = (BindingInfo*)bindList.GetTail();
		free(pbi);
		bindList.RemoveTail();
	}
}

bool CUDBClient::_SendPacket(PacketItem *ppi)
{
	// 전송할 Packet 실제 길이 계산
	long		sendLen = 4 + 1;
	POSITION	pos;

	for(pos=ppi->paramList.GetHeadPosition(); pos != NULL; )
	{
		ParamData *param = (ParamData*)ppi->paramList.GetAt(pos);
		sendLen += 4 + 1 + param->len;
		ppi->paramList.GetNext(pos);
	}

	// length, type setting
	BYTE*	sendData = NULL;
	BYTE    sendBuf[MAX_SOCKETBUFSIZE]={0,};

	if(sendLen > MAX_SOCKETBUFSIZE)
	{
		sendData = (BYTE*)malloc(sendLen);
		if(sendData == NULL)
		{
			errType = PMT_ERRORSYS;
			errCode = ERR_MEMORY;
			fConnSvr = false;
			fStateDB = false;	// DB 상태 비정상
			return false;
		}
	}
	else
	{
		sendData = sendBuf;
	}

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

	BYTE retryCount = 0; 
	long len = 0;
	idx = 0;
	while(idx < sendLen)
	{
		len = Send(&sendData[idx], sendLen-idx);
		if(len == SOCKET_ERROR)	
		{
			if(sendLen > MAX_SOCKETBUFSIZE) free(sendData);
			DWORD ret = WSAGetLastError();
			if(ret == WSAETIMEDOUT)
			{
				errType = PMT_ERRORSOCK;
				errCode = ERR_SENDTIMEOUT;
			}
			else
			{
				errType = PMT_ERRORSOCK;
				errCode = ERR_SENDFAIL;
			}
			fConnSvr = false;
			fStateDB = false;	// DB 상태 비정상
			return false;
		}
		idx += len;
		retryCount++;
		if(retryCount > 10) // 10번 이상시 Timeout으로 간주(by kks)
		{
			if(sendLen > MAX_SOCKETBUFSIZE) free(sendData);
			errType = PMT_ERRORSOCK;
			errCode = ERR_SENDTIMEOUT;
			fConnSvr = false;
			fStateDB = false;	// DB 상태 비정상
			return false; 
		}
	}
	if(sendLen > MAX_SOCKETBUFSIZE) free(sendData);
	return true;
}

bool CUDBClient::_RecvPacket(BYTE sendType, PacketItem *ppi)
{
	bool	retVal = true;
	long	recvLen = 0;
	long	len;
	BYTE*	recvData = NULL;
	BYTE    recvBuf[MAX_SOCKETBUFSIZE]={0,};
	
	recvData = recvBuf;
	
	// Packet Length 수신
	long	idx = 0;

	while(idx < 4)
	{
		len = Receive(&recvData[idx], 4 - idx);
		if(len == 0) // Socket Closed
		{
			errType = PMT_ERRORSOCK;
			errCode = ERR_RECVCLOSED;

			fConnSvr = false;
			fStateDB = false;	// DB 상태 비정상
			return false;
		}
		else if(len == SOCKET_ERROR) // Receive Error
		{
			DWORD ret = WSAGetLastError();
			if(ret == WSAETIMEDOUT)
			{
				errType = PMT_ERRORSOCK;
				errCode = ERR_RECVTIMEOUT;
			}
			else
			{
				errType = PMT_ERRORSOCK;
				errCode = ERR_RECVFAIL;
			}

			fConnSvr = false;
			fStateDB = false;	// DB 상태 비정상
			return false;
		}
		idx += len;
	}

	memcpy(&recvLen, &recvData[0], 4);

	if(recvLen > MAX_SOCKETBUFSIZE)
	{
		recvData = (BYTE*)malloc(recvLen);
		if(recvData) 
		{
			memcpy(recvData, &recvBuf[0], 4);
		}
		else
		{
			errType = PMT_ERRORSYS;
			errCode = ERR_MEMORY;
			memset(recvBuf, 0, sizeof(recvBuf));
			fConnSvr = false;
			fStateDB = false;	// DB 상태 비정상
			return false;
		}
	}

	// 나머지 Packet 수신
	while(idx < recvLen)
	{
		len = Receive(&recvData[idx], recvLen - idx);
		if(len == 0) // Socket Closed
		{
			if(recvLen > MAX_SOCKETBUFSIZE) free(recvData);
			errType = PMT_ERRORSOCK;
			errCode = ERR_RECVCLOSED;

			fConnSvr = false;
			fStateDB = false;	// DB 상태 비정상
			return false;
		}
		else if(len == SOCKET_ERROR) // Receive Error
		{
			if(recvLen > MAX_SOCKETBUFSIZE) free(recvData);
			DWORD ret = WSAGetLastError();
			if(ret == WSAETIMEDOUT)
			{
				errType = PMT_ERRORSOCK;
				errCode = ERR_RECVTIMEOUT;
			}
			else
			{
				errType = PMT_ERRORSOCK;
				errCode = ERR_RECVFAIL;
			}

			fConnSvr = false;
			fStateDB = false;	// DB 상태 비정상
			return false;
		}
		idx += len;
	}

	// Packet Data 생성
	idx = 4;
	ppi->type = recvData[idx]; idx += 1;  // Packet Type

	// Parameter List 생성
	ParamData *param = NULL;
	while(idx < recvLen)
	{
		param = (ParamData*)malloc(sizeof ParamData);
		param->type = recvData[idx]; idx += 1;
		memcpy(&param->len, &recvData[idx], 4); idx += 4;
		param->data = (BYTE*)malloc(param->len);
		memcpy(param->data, &recvData[idx], param->len); idx += param->len;
		ppi->paramList.AddTail(param);
	}

	if(recvLen > MAX_SOCKETBUFSIZE) free(recvData);

	// Error Code 처리
	if(ppi->type == RSP_ERROR)
	{
		if(ppi->paramList.GetCount()) // 2009.07.10 added by jwlee
		{
			param = (ParamData*)ppi->paramList.GetHead();
			errType = param->type;
			errCode = (char*)param->data;
		}
		else
		{
			errType = PMT_ERRORCMD;
			errCode = ERR_FORMAT;
			fConnSvr = false;
			fStateDB = false;	// DB 상태 비정상
			return false;
		}
	}
	return true;
}

CString CUDBClient::_GetLastErrorCode()
{
	CString str;
	DWORD err = GetLastError();
	str.Format("%d", err);
/*
	char *ptr = NULL;
	FormatMessage(
		FORMAT_MESSAGE_ALLOCATE_BUFFER |
		FORMAT_MESSAGE_FROM_SYSTEM,
		0,
		GetLastError(),
		0,
		(char *)&ptr,
		1024,
		NULL);

	AfxMessageBox(ptr);
	LocalFree(ptr);	
	*/

	return str;
}

// 미확인 ==> 개발자가 직접 확인바라며 정상 기능되면 이구문은 삭제해 주세용.(by kks)
// Procedure Query 완성하여 전달해야함 (sample: "{ call %s ( 'aaa' , 'bbb', 123 ) }  <== aaa, bbb는 Value임"
// count 는 수신받을 자료갯수임 ==> 자료형은 dbRecordRead 와 같은 형태임(단 Column이름은 제외)
// 호출예
// udb.dbCallProcDirect("{ call Procedure_Name ( 'AAA', 'BBB', 1234 ) }", 2,
//		COL_CHAR, szVal, sizeof(szVal), &dwLen,
//		COL_LONG, nVal, sizeof(nVal), &dwLen);
BYTE CUDBClient::dbCallProcDirect(LPCSTR procQuery, int count, ...)
{
	EnterCriticalSection(&m_cs);

	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}
	if(count <= 0)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_FORMAT;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}

	int		idx = 0;

	va_list	marker;
	va_start(marker, count);

	long colLen = 0;
	BYTE *colBuffer = NULL;
	while(true)
	{
		ColumnInfo *pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		pci->type = va_arg(marker, BYTE);
		pci->pBuf = va_arg(marker, void*);
		pci->size = va_arg(marker, int);
		pci->pLen = va_arg(marker, long *);

		if(colBuffer == NULL) colBuffer = (BYTE*)malloc(5);
		else colBuffer = (BYTE*)realloc(colBuffer, colLen + 5);
		colBuffer[colLen] = pci->type; colLen += 1;
		memcpy(&colBuffer[colLen], &pci->size, 4); colLen += 4;
		colList.AddTail(pci);
		idx++;
		if(idx >= count) break; // end
	}
	va_end(marker);

	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, strlen(procQuery), procQuery);
	_AddParamList(&spi, PMT_COLTYPE, colLen, colBuffer);
	free(colBuffer);

	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_CALLPROCDIRECT;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;

	if(retVal == RSP_OK)
	{
		retVal = rpi.type;
		if(retVal == RSP_OK)
		{
			// Parsing Column Data
			ParamData *ppd = (ParamData*)rpi.paramList.GetHead();
			idx = 0;
			POSITION pos = colList.GetHeadPosition();
			while(pos)
			{
				ColumnInfo *pci = (ColumnInfo*)colList.GetNext(pos);
				memcpy(pci->pLen, &ppd->data[idx], 4); idx += 4;
				memcpy(pci->pBuf, &ppd->data[idx], *pci->pLen); idx += *pci->pLen;
				// COL_CHAR, COL_VCHAR, COL_LVCHAR 타입은 String으로 간주 Null Terminate처리함.
				// 단 Buffer Size > data Length 경우만 처리함.
				if(pci->type == COL_CHAR || pci->type == COL_VCHAR || pci->type == COL_LVCHAR)
				{
					if(pci->size > *pci->pLen) ((char*)pci->pBuf)[*pci->pLen] = NULL;
				}
			}
		}
	}
	_RemoveColumnList(colList);
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	LeaveCriticalSection(&m_cs);
	return retVal;
}

// 미확인 ==> 개발자가 직접 확인바라며 정상 기능되면 이구문은 삭제해 주세용(by kks)
// Procedure Name만 전달함 (기타 입력, 출력 Param은 모두 설정하여 Binding 처리함
// 호출예
// udb.dbCallProcBinding("Procedure_Name", 2,
//		SQL_PARAM_INPUT, COL_CHAR, szVal, sizeof(szVal), &dwLen,
//		SQL_PARAM_OUTPUT, COL_LONG, nVal, sizeof(nVal), &dwLen);
BYTE CUDBClient::dbCallProcBinding(LPCSTR procName, int count, ...)
{
	EnterCriticalSection(&m_cs);
	
	if(!fConnSvr)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_SOCKCLOSED;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}
	if(count <= 0)
	{
		errType = PMT_ERRORETC;
		errCode = ERR_FORMAT;
		LeaveCriticalSection(&m_cs);
		return RSP_ERROR;
	}
	
	CString	query;
	query.Format("{ call %s (", procName);
	
	int		idx = 0;
	
	va_list	marker;
	va_start(marker, count);
	
	long bindLen = 0;
	BYTE *bindBuffer = NULL;
	while(true)
	{
		BindingInfo *pbi = (BindingInfo*)malloc(sizeof BindingInfo);
		pbi->ioType = va_arg(marker, short);
		pbi->valType = va_arg(marker, BYTE);
		pbi->pBuf = va_arg(marker, void*);
		pbi->size = va_arg(marker, int);
		pbi->pLen = va_arg(marker, long*);
		query += " ? "; // Insert Separate
		
		// Make Column Data
		if(bindBuffer == NULL) bindBuffer = (BYTE*)malloc(7 + pbi->size);
		else bindBuffer = (BYTE*)realloc(bindBuffer, bindLen + 7 + pbi->size);
		memcpy(&bindBuffer[bindLen], &pbi->ioType, 2); bindLen += 2;
		bindBuffer[bindLen] = pbi->valType; bindLen += 1;
		memcpy(&bindBuffer[bindLen], &pbi->size, 4); bindLen += 4;
		memcpy(&bindBuffer[bindLen], pbi->pBuf, pbi->size); bindLen += pbi->size;
		bindList.AddTail(pbi);
		idx++;
		if(idx >= count) break; // end
		query += " , ";
	}
	va_end(marker);
	query += " )};";
	
	// Create Packet Item
	_AddParamList(&spi, PMT_STRING, query.GetLength(), query.GetBuffer(0));
	_AddParamList(&spi, PMT_COLITEM, bindLen, bindBuffer);
	free(bindBuffer);
	
	// Send & Recv Packet
	BYTE retVal = RSP_OK;
	spi.type = CMD_CALLPROCBINDING;
	if(!_SendPacket(&spi)) retVal = RSP_ERROR;
	else if(!_RecvPacket(spi.type, &rpi)) retVal = RSP_ERROR;
	
	if(retVal == RSP_OK)
	{
		retVal = rpi.type;
		if(retVal == RSP_OK)
		{
			// Parsing Column Data
			ParamData *ppd = (ParamData*)rpi.paramList.GetHead();
			idx = 0;
			POSITION pos = bindList.GetHeadPosition();
			while(pos)
			{
				ColumnInfo *pci = (ColumnInfo*)bindList.GetNext(pos);
				memcpy(pci->pLen, &ppd->data[idx], 4); idx += 4;
				memcpy(pci->pBuf, &ppd->data[idx], *pci->pLen); idx += *pci->pLen;
				// COL_CHAR, COL_VCHAR, COL_LVCHAR 타입은 String으로 간주 Null Terminate처리함.
				// 단 Buffer Size > data Length 경우만 처리함.
				if(pci->type == COL_CHAR || pci->type == COL_VCHAR || pci->type == COL_LVCHAR)
				{
					if(pci->size > *pci->pLen) ((char*)pci->pBuf)[*pci->pLen] = NULL;
				}
			}
		}
	}
	
	_RemoveParamList(&spi);
	_RemoveParamList(&rpi);
	_RemoveBindingList(bindList);
	
	LeaveCriticalSection(&m_cs);
	return retVal;
}

bool CUDBClient::IsNeedReconnect()
{
	bool bReconnect = true;

	if(!strcmp(errCode, "S1010")) bReconnect = false; // Not Prepare Statement
	if(!strcmp(errCode, "23000")) bReconnect = false; // Violate Primary key

	// 그외 에러는 Reconnect 필요함(개발자분은 더 제외할 에러코드를 추가하여 주삼( by kks )
	return bReconnect;
}


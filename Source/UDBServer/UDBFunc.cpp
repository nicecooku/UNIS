#include "stdafx.h"
#include "UDBServer.h"

#include "UDBFunc.h"
#include "Util.h"
#include "shlwapi.h"

#include <ODBCINST.h>

#ifndef _WIN64
	#include <afxdao.h>
#endif

extern HENV	henv;
extern CPtrList	listSocket;
extern CPtrList	mdbList;

#pragma comment(lib, "shlwapi.lib")

SQLRETURN dbBindCol(HSTMT hStmt, short count, ColumnInfo *pci, long dbType)
{
	SQLSMALLINT	targerType;

	// Column Type Convert
	switch(pci->type)
	{
	case COL_CHAR:
		targerType = SQL_C_CHAR;
		break;
	case COL_VCHAR:
		targerType = SQL_C_CHAR;
		break;
	case COL_LVCHAR:
		targerType = SQL_C_CHAR;
		break;
	case COL_BINARY:
		targerType = SQL_C_BINARY;
		break;
	case COL_VBINARY:
		targerType = SQL_C_BINARY;
		break;
	case COL_LVBINARY:
		targerType = SQL_C_BINARY;
		break;
	case COL_BYTE:
		targerType = SQL_C_SHORT;
		break;
	case COL_SHORT:
		targerType = SQL_C_SHORT;
		break;
	case COL_LONG:
		targerType = SQL_C_LONG;
		break;
	case COL_DOUBLE:
		targerType = SQL_C_DOUBLE;
		break;
	case COL_TIMESTAMP:
		targerType = SQL_C_TIMESTAMP;
		break;
	default:
		targerType = SQL_C_DEFAULT;
		break;
	}
	return SQLBindCol(hStmt, count, targerType, pci->pBuf, pci->size, pci->pLen);
}

SQLRETURN dbBindParameter(HSTMT hStmt, short count, short ioType, ColumnInfo *pci, long dbType)
{
	SQLSMALLINT	valueType, paramType;

	// Column Type Convert
	switch(pci->type)
	{
	case COL_CHAR:
		valueType = SQL_C_CHAR;
		paramType = SQL_CHAR;
		break;
	case COL_VCHAR:
		valueType = SQL_C_CHAR;
		paramType = SQL_VARCHAR;
		break;
	case COL_LVCHAR:
		valueType = SQL_C_CHAR;
		paramType = SQL_LONGVARCHAR;
		break;
	case COL_BINARY:
		valueType = SQL_C_BINARY;
		paramType = SQL_BINARY;
		break;
	case COL_VBINARY:
		valueType = SQL_C_BINARY;
		paramType = SQL_VARBINARY;
		break;
	case COL_LVBINARY:
		valueType = SQL_C_BINARY;
		paramType = SQL_LONGVARBINARY;
		break;
	case COL_BYTE:
		valueType = SQL_C_SHORT;
		if(dbType >= DB_ORACLE) paramType = SQL_DECIMAL;
		else paramType = SQL_SMALLINT;
		break;
	case COL_SHORT:
		valueType = SQL_C_SHORT;
		if(dbType >= DB_ORACLE) paramType = SQL_DECIMAL;
		else paramType = SQL_SMALLINT;
		break;
	case COL_LONG:
		valueType = SQL_C_LONG;
		if(dbType >= DB_ORACLE) paramType = SQL_DECIMAL;
		else paramType = SQL_INTEGER;
		break;
	case COL_DOUBLE:
		valueType = SQL_C_DOUBLE;
		if(dbType >= DB_ORACLE) paramType = SQL_DOUBLE;
		else paramType = SQL_DOUBLE;
		break;
	case COL_TIMESTAMP:
		valueType = SQL_C_TIMESTAMP;
		paramType = SQL_TIMESTAMP;
		break;
	default:
		valueType = SQL_C_DEFAULT;
		paramType = SQL_DEFAULT;
		break;
	}
	return SQLBindParameter(hStmt, count, ioType, valueType, paramType, *pci->pLen, 0, pci->pBuf, 0, pci->pLen);
}

SQLRETURN dbBindParameter(HSTMT hStmt, short count, short ioType, BindingInfo *pbi, long dbType)
{
	SQLSMALLINT	valueType, paramType;

	// Column Type Convert
	switch(pbi->valType)
	{
	case COL_CHAR:
		valueType = SQL_C_CHAR;
		paramType = SQL_CHAR;
		break;
	case COL_VCHAR:
		valueType = SQL_C_CHAR;
		paramType = SQL_VARCHAR;
		break;
	case COL_LVCHAR:
		valueType = SQL_C_CHAR;
		paramType = SQL_LONGVARCHAR;
		break;
	case COL_BINARY:
		valueType = SQL_C_BINARY;
		paramType = SQL_BINARY;
		break;
	case COL_VBINARY:
		valueType = SQL_C_BINARY;
		paramType = SQL_VARBINARY;
		break;
	case COL_LVBINARY:
		valueType = SQL_C_BINARY;
		paramType = SQL_LONGVARBINARY;
		break;
	case COL_BYTE:
		valueType = SQL_C_SHORT;
		if(dbType >= DB_ORACLE) paramType = SQL_DECIMAL;
		else paramType = SQL_SMALLINT;
		break;
	case COL_SHORT:
		valueType = SQL_C_SHORT;
		if(dbType >= DB_ORACLE) paramType = SQL_DECIMAL;
		else paramType = SQL_SMALLINT;
		break;
	case COL_LONG:
		valueType = SQL_C_LONG;
		if(dbType >= DB_ORACLE) paramType = SQL_DECIMAL;
		else paramType = SQL_INTEGER;
		break;
	case COL_DOUBLE:
		valueType = SQL_C_DOUBLE;
		if(dbType >= DB_ORACLE) paramType = SQL_DOUBLE;
		else paramType = SQL_DOUBLE;
		break;
	case COL_TIMESTAMP:
		valueType = SQL_C_TIMESTAMP;
		paramType = SQL_TIMESTAMP;
		break;
	default:
		valueType = SQL_C_DEFAULT;
		paramType = SQL_DEFAULT;
		break;
	}
	return SQLBindParameter(hStmt, count, ioType, valueType, paramType, *pbi->pLen, 0, pbi->pBuf, 0, pbi->pLen);
}

long odbcGetSource(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	ParamData	*ppd;
	POSITION	pos; 
	char	dsnName[129], dsnId[129], dsnPwd[129];
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	memcpy(dsnName, ppd->data, ppd->len);
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	memcpy(dsnId, ppd->data, ppd->len);
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	memcpy(dsnPwd, ppd->data, ppd->len);

	const int	cbDsnMax  = 128;
	const int	cbDespMax = 128;
	BYTE		szDsn[cbDsnMax], szDesp[cbDespMax];
	short		cbDsn, cbDesp;
	RETCODE retCode = SQLDataSources(henv, SQL_FETCH_FIRST_SYSTEM, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);
	if(retCode != SQL_SUCCESS)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		if(!stricmp(dsnName, (char*)szDsn)) break;
		retCode = SQLDataSources(henv, SQL_FETCH_NEXT, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);
	}

	if(retCode == SQL_NO_DATA)  // not find
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NOSOURCE;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	CString	str = CString(szDesp);
	str.MakeLower();
	if(str.Find("access") != -1) pSock->dbType = DB_ACCESS;
	else if(str.Find("sql server") != -1) pSock->dbType = DB_MSSQL;
	else if(str.Find("oracle") != -1) pSock->dbType = DB_ORACLE;
	else if(str.Find("mysql") != -1) pSock->dbType = DB_MYSQL;
	else  pSock->dbType = DB_UNKNOWN; // Unknown DB

	// DB 종류 첨부
	AddParamList(&pSock->sPacket, PMT_VALUE4, 4, &pSock->dbType, pSock->csParam);
	// Make Packet Item for Description
	AddParamList(&pSock->sPacket, PMT_STRING, strlen((char*)szDesp)+1, szDesp, pSock->csParam);
	
	// Send Response Packet
	if(pSock->errType == PMT_NORMAL)
	{
		pSock->sPacket.type = RSP_OK;
	}
	else
	{
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	return 0;
}

long odbcSetEntry(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLHDBC;
	}

	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	CString	strDSN;
	long dbType;

	ParamData	*ppd;
	POSITION pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	strDSN = ppd->data;
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	memcpy(&dbType, ppd->data, ppd->len);
	if(dbType == DB_ACCESS)
	{
		CString strPath, strFile;
		ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
		strPath = ppd->data;
		ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
		strFile = ppd->data;

		if(strPath.IsEmpty()) // 기본값 적용
		{
			strPath = theApp.szInstallDir;
		}

		if(strFile.IsEmpty()) // 기본 파일 적용(DNS이름.mdb)
		{
			strFile = strDSN + CString(".mdb");
		}

		// 파일 체크
		OFSTRUCT ofs;
		CString sfile;
		sfile.Format("%s%s", strPath, strFile);

		HFILE	hFile = OpenFile(sfile, &ofs, OF_EXIST);
		if(hFile == HFILE_ERROR)
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = ERR_ERRORFILE;
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			return 0;
		}

		// ODBC Entry 등록
		CString sAttributes;
		sAttributes.Format("DSN=%s", strDSN);
		sAttributes += "*Description=" + strDSN;
		sAttributes += "*FileType=Access*DBQ=" + strFile;
		sAttributes += CString("*DefaultDir=") + strPath + "*";
		sAttributes.Replace('*', 0);
		
		BOOL fCreated = SQLConfigDataSource(NULL, ODBC_ADD_SYS_DSN, "Microsoft Access Driver (*.mdb)", sAttributes);
		if(!fCreated) fCreated = SQLConfigDataSource(NULL, ODBC_ADD_SYS_DSN, "Driver Do Microsoft Access (*.mdb)", sAttributes);

		if(fCreated)
		{
			pSock->sPacket.type = RSP_OK;
		}
		else
		{
			pSock->sPacket.type = RSP_ERROR;
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = ERR_SETENTRY;
			ErrorProcess(pSock->errType, pSock->errCode);
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		}
	}
	else if(dbType == DB_MSSQL)
	{
		pSock->sPacket.type = RSP_ERROR;
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_SETENTRY;
		ErrorProcess(pSock->errType, pSock->errCode);
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	else if(dbType >= DB_ORACLE)
	{
		pSock->sPacket.type = RSP_ERROR;
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_SETENTRY;
		ErrorProcess(pSock->errType, pSock->errCode);
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	else
	{
		pSock->sPacket.type = RSP_ERROR;
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_SETENTRY;
		ErrorProcess(pSock->errType, pSock->errCode);
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}

	return 0;
}

long udbConnectOption(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLHDBC;
	}
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	ParamData	*ppd;
	POSITION	pos; 
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	long	nIsolate;
	memcpy(&nIsolate, ppd->data, ppd->len);
	if(nIsolate == 0) pSock->fIsolate = false;
	else pSock->fIsolate = true;

	// Send Response Packet
	if(pSock->errType == PMT_NORMAL)
	{
		pSock->sPacket.type = RSP_OK;
	}
	else
	{
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	return 0;
}

long udbConnect(CClientSocket *pSock)
{
	if(theApp.bDebugDatabase) message_output("Start Connect");
	
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLHDBC;
	}
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	memset(pSock->dsnName, 0x00, sizeof pSock->dsnName);
	memset(pSock->dsnId, 0x00, sizeof pSock->dsnId);
	memset(pSock->dsnPwd, 0x00, sizeof pSock->dsnPwd);

	ParamData	*ppd;
	POSITION	pos; 
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	memcpy(pSock->dsnName, ppd->data, ppd->len);
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	memcpy(pSock->dsnId, ppd->data, ppd->len);
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	memcpy(pSock->dsnPwd, ppd->data, ppd->len);

	RETCODE	retCode;
	// ODBC 정보 얻기
	const int	cbDsnMax  = 128;
	const int	cbDespMax = 128;
	BYTE		szDsn[cbDsnMax], szDesp[cbDespMax];
	short		cbDsn, cbDesp;
	retCode = SQLDataSources(henv, SQL_FETCH_FIRST_SYSTEM, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);

	if(retCode != SQL_SUCCESS)
	{
		message_output("Error. ODBC Sources", retCode);
		
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		if(!stricmp(pSock->dsnName, (char*)szDsn)) break;
		retCode = SQLDataSources(henv, SQL_FETCH_NEXT, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);
	}

	if(retCode == SQL_NO_DATA)  // not find
	{
		message_output("No Data. ODBC Sources", retCode);

		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NOSOURCE;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	// DB Type 지정
	CString str = szDesp;
	str.MakeLower();
	if(str.Find("access") != -1) pSock->dbType = DB_ACCESS;
	else if(str.Find("sql server") != -1) pSock->dbType = DB_MSSQL;
	else if(str.Find("oracle") != -1) pSock->dbType = DB_ORACLE;
	else if (str.Find("mysql") != -1) pSock->dbType = DB_MYSQL;
	else// 알수없는 DB임 ==> Error 처리
	{
		pSock->dbType = DB_UNKNOWN;
		// 알수없는 DB 도 에러처리하지 않음 ===> by kks
	}

	if(theApp.bDebugDatabase)
	{
		str.Format("Try ODBC [%s/%s/%s]", pSock->dsnName, pSock->dsnId, pSock->dsnPwd);
		message_output(str);
	}

	// 실제 ODBC 연결
	// mdb 경우는 DB동기화 위해 동일한 HDBC 는 한개만 연결하여 공유함(단 fIsolate = 1이면 별도로 연결함)
	if(pSock->dbType == DB_ACCESS && pSock->fIsolate == false) // mdb중 연합 HDBC 사용시
	{
		mdbItem	*pItem;
		POSITION pos = mdbList.GetHeadPosition();
		while(pos)
		{
			pItem = (mdbItem*)mdbList.GetAt(pos);
			if(!stricmp(pItem->dsnName, pSock->dsnName)) // 동일한 DSN NAME(단 독립형에는 연결하지 않음)
			{
				pSock->hDbc = pItem->hDbc;
				pSock->pCS = &pItem->cs;
				if(theApp.bDebugDatabase) message_output("MDB Link OK");
				break;
			}
			mdbList.GetNext(pos);
		}
	}

	if(pSock->hDbc == NULL) // 기존 연결된것 없음 ==> 새로 연결함(연동형은 리스트에 등록함 ==> 다른 연동형 연결위해)
	{
		if(theApp.bDebugDatabase) message_output("Start Connect HDBC");

		/*
		int s = sizeof(int);
		s = sizeof(long);
		s = sizeof(DWORD);
		s = sizeof(WORD);
		s = sizeof(short);
		s = sizeof(float);
		s = sizeof(double);
		*/

		// 실제 ODBC 연결
		retCode = SQLAllocConnect(henv, &pSock->hDbc);
		if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
		{
			retCode = SQLConnect(pSock->hDbc, (SQLCHAR*)pSock->dsnName, SQL_NTS, 
											(SQLCHAR*)pSock->dsnId, SQL_NTS, 
											(SQLCHAR*)pSock->dsnPwd, SQL_NTS);
			if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
			{
				if(theApp.bDebugDatabase) message_output("DB Connect OK");
				if(pSock->dbType == DB_ACCESS) // MDB의 경우
				{
					if(pSock->fIsolate == false) // 연합 HDBC 옵션시 ==> 새로 연결된것 List에 추가함 ==> 향후 List에 따라 처리됨
					{
						mdbItem	*pItem;
						pItem = (mdbItem*)malloc(sizeof mdbItem);
						InitializeCriticalSection(&pItem->cs);
						pSock->pCS = &pItem->cs;
						pItem->hDbc = pSock->hDbc;
						strcpy(pItem->dsnName, pSock->dsnName);
						strcpy(pItem->dsnId, pSock->dsnId);
						strcpy(pItem->dsnPwd, pSock->dsnPwd);
						mdbList.AddTail(pItem);
					}
				}
			}
			else
			{
				LPTSTR lpszTemp = NULL;
				::FormatMessage(FORMAT_MESSAGE_ALLOCATE_BUFFER | FORMAT_MESSAGE_FROM_SYSTEM |FORMAT_MESSAGE_ARGUMENT_ARRAY,
					NULL,
					GetLastError(),
					LANG_NEUTRAL,
					(LPTSTR)&lpszTemp,
					0,
					NULL);

				message_output("DB Connect Error", retCode);

				pSock->errType = PMT_ERRORDB;
				pSock->errCode = ERR_DBCONNECT;
				ErrorProcess(pSock->errType, pSock->errCode);
				SQLFreeConnect(pSock->hDbc);
				pSock->hDbc = NULL;
			}
		}
		else
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = ERR_ALLOCHDBC;
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->hDbc = NULL;
		}
	}

	// Send Response Packet
	if(pSock->errType == PMT_NORMAL)
	{
		pSock->sPacket.type = RSP_OK;
	}
	else
	{
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	return 0;
}

long udbDisconnect(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}

	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	// Disconnect & Free ODBC
	if(pSock->hDbc) 
	{
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("[dbDisconnect] Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		// MDB 의 경우 연합 HDBC 경우는 List에는 살려놓고 소켓 hdbc만 초기화함 ==> 한번 연결된 mdb hdbc는 List에 계속 보존시킴
		if(pSock->dbType == DB_ACCESS && pSock->fIsolate == false)
		{
			pSock->pCS = NULL;
			pSock->hDbc = NULL;
		}
		else // 다른 DB는 연결을 해제함.(독립형 mdb도 포함)
		{
			SQLDisconnect(pSock->hDbc);
			SQLFreeConnect(pSock->hDbc);
			pSock->hDbc = NULL;
		}
	}

	// Send Response Packet
	if(pSock->errType == PMT_NORMAL)
	{
		pSock->sPacket.type = RSP_OK;
	}
	else
	{
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	return 0;
}

long udbGetMDBPath(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->dbType != DB_ACCESS) // mdb에 한하여 처리함.
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBTYPE;
	}
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB; 
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	// MDB : File Path 추가함
	CString str;
	CDatabase m_db;
	str.Format("ODBC;UID=%s;PWD=%s", pSock->dsnId, pSock->dsnPwd);
	m_db.Open(pSock->dsnName, FALSE, TRUE, str);
	str = m_db.GetDatabaseName();
	m_db.Close();
	str += ".mdb"; // MDB File 확장자 추가
	AddParamList(&pSock->sPacket, PMT_STRING, str, pSock->csParam);
	
	// Send Response Packet
	if(pSock->errType == PMT_NORMAL)
	{
		pSock->sPacket.type = RSP_OK;
	}
	else
	{
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	return 0;
}

long udbRecordRead(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	RETCODE	retCode;
	ParamData *ppd;
	POSITION pos;

	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	retCode = SQLExecDirect(pSock->hStmt, ppd->data, SQL_NTS);
	if(retCode != SQL_SUCCESS)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		return 0;
	}

	// Binding Column
	ColumnInfo	*pci;
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	short	count = 1;
	long	idx = 0;
	while(idx<ppd->len)
	{
		pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		pci->type = ppd->data[idx]; idx += 1;

		long size;
		memcpy(&size, &ppd->data[idx], 4); idx += 4;
		pci->size = size;

		pci->pBuf = (void*)malloc(pci->size);
		//pci->pLen = (long*)malloc(sizeof(long));
		pci->pLen = (SQLLEN*)malloc(sizeof(SQLLEN));
		pSock->colList.AddTail(pci);

		retCode = dbBindCol(pSock->hStmt, count, pci, pSock->dbType);
		if(retCode != SQL_SUCCESS)
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			if(pSock->hStmt)
			{
				if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
				pSock->hStmt = NULL;
			}
			RemoveColumnList(pSock->colList);
			return 0;
		}
		count ++; // Column Index ++;
	}
	
	retCode = SQLFetch(pSock->hStmt);
	if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		pSock->sPacket.type = RSP_OK;
	}
	else if(retCode == SQL_NO_DATA) // None Record With ID
	{
		pSock->sPacket.type = RSP_NODATA;
	}
	else 
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}

	if(pSock->hStmt)
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	
	if(pSock->sPacket.type == RSP_OK)
	{
		// Make Column Buffer
		BYTE	*buffer = NULL;
		long	len = 0;
		count = pSock->colList.GetCount();
		pos = pSock->colList.GetHeadPosition();
		while(pos != NULL)
		{
			pci = (ColumnInfo*)pSock->colList.GetNext(pos);
			if(*pci->pLen < 0) *pci->pLen = 0;

			if(len == 0) buffer = (BYTE*)malloc(4 + *pci->pLen);
			else buffer = (BYTE*)realloc(buffer, len + 4 + *pci->pLen);
			
			long _len = *pci->pLen;
			memcpy(&buffer[len],&_len, 4); len += 4;
			memcpy(&buffer[len], pci->pBuf, *pci->pLen); len += *pci->pLen;
		}
		AddParamList(&pSock->sPacket, PMT_COLDATA, len, buffer, pSock->csParam);
		free(buffer);
	}
	RemoveColumnList(pSock->colList);
	return 0;
}

long udbRecordWrite(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	
	RETCODE	retCode;
	CString	query;
	ParamData *ppd;
	POSITION pos;

	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	query = ppd->data;

	// BindParam Column
	ColumnInfo	*pci;
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	short	count = 1;
	long	idx = 0;
	while(idx<ppd->len)
	{
		pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		pci->type = ppd->data[idx]; idx += 1;
		
		long size;
		memcpy(&size, &ppd->data[idx], 4); idx += 4;
		pci->size = size;

		pci->pBuf = (void*)malloc(pci->size);
		memcpy(pci->pBuf, &ppd->data[idx], pci->size); idx += pci->size;
		//pci->pLen = (long*)malloc(sizeof(long));
		pci->pLen = (SQLLEN*)malloc(sizeof(SQLLEN));
		*pci->pLen = pci->size;
		pSock->colList.AddTail(pci);

		retCode = dbBindParameter(pSock->hStmt, count, SQL_PARAM_INPUT, pci, pSock->dbType);
		if(retCode != SQL_SUCCESS)
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			if(pSock->hStmt)
			{
				if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
				pSock->hStmt = NULL;
			}
			RemoveColumnList(pSock->colList);
			return 0;
		}
		count ++; // Column Index ++;
	}
	
	retCode = SQLExecDirect(pSock->hStmt, (UCHAR*)query.GetBuffer(0), SQL_NTS);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		pSock->sPacket.type = RSP_OK;
	}
	else 
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	if(pSock->hStmt)
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	RemoveColumnList(pSock->colList);
	return 0;
}

long udbRecordUpdate(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	
	RETCODE	retCode;
	CString	query;
	ParamData *ppd;
	POSITION pos;

	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	query = ppd->data;

	// BindParam Column
	ColumnInfo	*pci;
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	short	count = 1;
	long	idx = 0;
	while(idx<ppd->len)
	{
		pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		pci->type = ppd->data[idx]; idx += 1;

		long size;
		memcpy(&size, &ppd->data[idx], 4); idx += 4;
		pci->size = size;

		pci->pBuf = (void*)malloc(pci->size);
		memcpy(pci->pBuf, &ppd->data[idx], pci->size); idx += pci->size;
		//pci->pLen = (long*)malloc(sizeof(long));
		pci->pLen = (SQLLEN*)malloc(sizeof(SQLLEN));
		*pci->pLen = pci->size;
		pSock->colList.AddTail(pci);

		retCode = dbBindParameter(pSock->hStmt, count, SQL_PARAM_INPUT, pci, pSock->dbType);
		if(retCode != SQL_SUCCESS)
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			if(pSock->hStmt)
			{
				if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
				pSock->hStmt = NULL;
			}
			RemoveColumnList(pSock->colList);
			return 0;
		}
		count ++; // Column Index ++;
	}
	
	retCode = SQLExecDirect(pSock->hStmt, (UCHAR*)query.GetBuffer(0), SQL_NTS);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		pSock->sPacket.type = RSP_OK;
	}
	else 
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	if(pSock->hStmt) 
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	RemoveColumnList(pSock->colList);
	return 0;
}

long udbFetchBindCol(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	RETCODE	retCode;
	ParamData *ppd;
	POSITION pos;

	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	retCode = SQLExecDirect(pSock->hStmt, ppd->data, SQL_NTS);
	if(retCode != SQL_SUCCESS)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		return 0;
	}
	
	// Binding Column
	ColumnInfo	*pci;
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	short	count = 1;
	long	idx = 0;
	while(idx<ppd->len)
	{
		pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		pci->type = ppd->data[idx]; idx += 1;

		long size;
		memcpy(&size, &ppd->data[idx], 4); idx += 4;
		pci->size = size;

		pci->pBuf = (void*)malloc(pci->size);
		//pci->pLen = (long*)malloc(sizeof(long));
		pci->pLen = (SQLLEN*)malloc(sizeof(SQLLEN));
		pSock->colList.AddTail(pci);

		retCode = dbBindCol(pSock->hStmt, count, pci, pSock->dbType);
		if(retCode != SQL_SUCCESS)
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			if(pSock->hStmt)
			{
				if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
				pSock->hStmt = NULL;
			}
			RemoveColumnList(pSock->colList);
			return 0;
		}
		count ++; // Column Index ++;
	}
	
	pSock->sPacket.type = RSP_OK;
	return 0;
}

long udbFetchRead(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	RETCODE	retCode;
	ParamData *ppd;
	POSITION pos;

	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	retCode = SQLExecDirect(pSock->hStmt, ppd->data, SQL_NTS);
	if(retCode != SQL_SUCCESS)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		return 0;
	}
	
	// Binding Column
	ColumnInfo	*pci;
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	short	count = 1;
	long	idx = 0;
	while(idx<ppd->len)
	{
		pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		pci->type = ppd->data[idx]; idx += 1;

		long size;
		memcpy(&size, &ppd->data[idx], 4); idx += 4;
		pci->size = size;

		pci->pBuf = (void*)malloc(pci->size);
		//pci->pLen = (long*)malloc(sizeof(long));
		pci->pLen = (SQLLEN*)malloc(sizeof(SQLLEN));
		pSock->colList.AddTail(pci);

		retCode = dbBindCol(pSock->hStmt, count, pci, pSock->dbType);
		if(retCode != SQL_SUCCESS)
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			if(pSock->hStmt)
			{
				if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
				pSock->hStmt = NULL;
			}
			RemoveColumnList(pSock->colList);
			return 0;
		}
		count ++; // Column Index ++;
	}
	
	pSock->sPacket.type = RSP_OK;
	return 0;
}

long udbFetchGet(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt) 
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}

	RETCODE	retCode;
	POSITION pos;

	retCode = SQLFetch(pSock->hStmt);
	if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		pSock->sPacket.type = RSP_OK;
	}
	else if(retCode == SQL_NO_DATA) // None Record With ID
	{
		pSock->sPacket.type = RSP_NODATA;
	}
	else 
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}

	// Make Column Buffer
	if(pSock->sPacket.type == RSP_OK)
	{
		pSock->sPacket.type = RSP_OK;
		ColumnInfo	*pci;
		BYTE	*buffer = NULL;
		long	len = 0;
		pos = pSock->colList.GetHeadPosition();
		while(pos != NULL)
		{
			pci = (ColumnInfo*)pSock->colList.GetNext(pos);
			if(*pci->pLen < 0) *pci->pLen = 0;

			if(len == 0) buffer = (BYTE*)malloc(4 + *pci->pLen);
			else buffer = (BYTE*)realloc(buffer, len + 4 + *pci->pLen);
			
			long _len = *pci->pLen;
			memcpy(&buffer[len], &_len, 4); len += 4;
			memcpy(&buffer[len], pci->pBuf, *pci->pLen); len += *pci->pLen;
		}
		AddParamList(&pSock->sPacket, PMT_COLDATA, len, buffer, pSock->csParam);
		free(buffer);
	}
	else
	{
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
	}
	return 0;
}

long udbFetchWrite(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	RETCODE	retCode;
	CString	query;
	ParamData *ppd;
	POSITION pos;
	
	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	query = ppd->data;

	// Prepare Query
	retCode = SQLPrepare(pSock->hStmt, (BYTE*)query.GetBuffer(0), SQL_NTS);
	if(retCode != SQL_SUCCESS)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		return 0;
	}

	// BindParam Column
	ColumnInfo	*pci;
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	short	count = 1;
	long	idx = 0;
	while(idx<ppd->len)
	{
		pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		pci->type = ppd->data[idx]; idx += 1;

		long size;
		memcpy(&size, &ppd->data[idx], 4); idx += 4;
		pci->size = size;

		pci->pBuf = (void*)malloc(pci->size);
		//pci->pLen = (long*)malloc(sizeof(long));
		pci->pLen = (SQLLEN*)malloc(sizeof(SQLLEN));
		*pci->pLen = pci->size;
		pSock->colList.AddTail(pci);

		retCode = dbBindParameter(pSock->hStmt, count, SQL_PARAM_INPUT, pci, pSock->dbType);
		if(retCode != SQL_SUCCESS)
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			if(pSock->hStmt) 
			{
				if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
				pSock->hStmt = NULL;
			}
			RemoveColumnList(pSock->colList);
			return 0;
		}

		count ++; // Column Index ++;
	}
	pSock->sPacket.type = RSP_OK;
	return 0;
}

long udbFetchPut(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}

	RETCODE	retCode;
	ParamData *ppd;

	// Execute Query
	ppd = (ParamData*)pSock->rPacket.paramList.GetHead();

	// Match Column data
	ColumnInfo	*pci;
	long	idx = 0;
	POSITION pos = pSock->colList.GetHeadPosition();
	while(pos)
	{
		pci = (ColumnInfo*)pSock->colList.GetNext(pos);

		long len;
		memcpy(&len, &ppd->data[idx], 4); idx += 4;
		*pci->pLen = len;
		memcpy(pci->pBuf, &ppd->data[idx], *pci->pLen); idx += *pci->pLen;
	}

	retCode = SQLExecute(pSock->hStmt);
	if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		pSock->sPacket.type = RSP_OK;
	}
	else
	{
		pSock->sPacket.type = RSP_ERROR;
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
	}
	return 0;
}

long udbFetchEnd(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}
	
	if(pSock->hStmt)
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	RemoveColumnList(pSock->colList);
	pSock->sPacket.type = RSP_OK;
	return 0;
}

long udbSetTransactMode(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}

	RETCODE	retCode;
	long	mode;
	ParamData *ppd;
	POSITION pos;

	// SQLSetConnectAttr
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	mode = *(long*)ppd->data;
	if(mode == 0) retCode = SQLSetConnectAttr(pSock->hDbc, SQL_ATTR_AUTOCOMMIT, (void*)SQL_AUTOCOMMIT_OFF, 0);
	else retCode = SQLSetConnectAttr(pSock->hDbc, SQL_ATTR_AUTOCOMMIT, (void*)SQL_AUTOCOMMIT_ON, 0);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		pSock->sPacket.type = RSP_OK;
	}
	else 
	{
		pSock->sPacket.type = RSP_ERROR;
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	if(pSock->hStmt)
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	return 0;
}

long udbExecuteQuery(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}

	RETCODE	retCode;
	CString	query;
	ParamData *ppd;
	POSITION pos;

	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	query = ppd->data;
	retCode = SQLExecDirect(pSock->hStmt, (UCHAR*)query.GetBuffer(0), SQL_NTS);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		pSock->sPacket.type = RSP_OK;
	}
	else 
	{
		pSock->sPacket.type = RSP_ERROR;
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	if(pSock->hStmt) 
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	return 0;
}

long udbTestFunc(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}

	pSock->sPacket.type = RSP_OK;
	return 0;
}

long udbExecuteTransact(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}

	RETCODE	retCode;
	long	endTran;
	ParamData *ppd;
	POSITION pos;

	// SQLSetConnectAttr
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	endTran = *(long*)ppd->data;
	if(endTran == 0) retCode = SQLEndTran(SQL_HANDLE_DBC, pSock->hDbc, SQL_COMMIT);
	else retCode = SQLEndTran(SQL_HANDLE_DBC, pSock->hDbc, SQL_ROLLBACK);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		pSock->sPacket.type = RSP_OK;
	}
	else 
	{
		pSock->sPacket.type = RSP_ERROR;
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	if(pSock->hStmt)
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	return 0;
}

long udbGetRecordCount(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}

	RETCODE	retCode;
	CString	query;
	ParamData *ppd;
	POSITION pos;

	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	CString	sTable, sWhere;
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	sTable = (char*)ppd->data; // Table Name
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	sWhere = (char*)ppd->data; // Where 절

	query.Format("select count(*) from %s %s", sTable, sWhere);

	long	recordCount;
	SQLLEN  len;
	retCode = SQLExecDirect(pSock->hStmt, (UCHAR*)query.GetBuffer(0), SQL_NTS);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		retCode = SQLFetch(pSock->hStmt);

		if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
		{
			SQLGetData(pSock->hStmt, 1, SQL_C_LONG, &recordCount, 4, &len);
			
			pSock->sPacket.type = RSP_OK;
			AddParamList(&pSock->sPacket, PMT_VALUE4, 4, &recordCount, pSock->csParam);
		}
		else if(retCode == SQL_NO_DATA) // None Record With ID
		{
			recordCount = 0;
			pSock->sPacket.type = RSP_NODATA;
			AddParamList(&pSock->sPacket, PMT_VALUE4, 4, &recordCount, pSock->csParam);
		}
		else 
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		}
	}
	else 
	{
		pSock->sPacket.type = RSP_ERROR;
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	if(pSock->hStmt)
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	return 0;
}

long udbGetFieldLength(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}

	RETCODE	retCode;
	CString	query;
	ParamData *ppd;
	POSITION pos;

	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	CString	sTable, sField, sWhere;
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	sTable = (char*)ppd->data; // Table Name
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	sField = (char*)ppd->data; // Field Name
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	sWhere = (char*)ppd->data; // Where 절

	// DB 종유에 따라 차이있음
	if(pSock->dbType >= DB_ORACLE)
	{
		query.Format("select length(%s) from %s %s", sField, sTable, sWhere);
	}
	else
	{
		query.Format("select datalength(%s) from %s %s", sField, sTable, sWhere);
	}

	long	fieldLength;
	SQLLEN  len;
	retCode = SQLExecDirect(pSock->hStmt, (UCHAR*)query.GetBuffer(0), SQL_NTS);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		retCode = SQLFetch(pSock->hStmt);

		if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
		{
			SQLGetData(pSock->hStmt, 1, SQL_C_LONG, &fieldLength, 4, &len);
			
			pSock->sPacket.type = RSP_OK;
			AddParamList(&pSock->sPacket, PMT_VALUE4, 4, &fieldLength, pSock->csParam);
		}
		else if(retCode == SQL_NO_DATA) // None Record With ID
		{
			fieldLength = 0;
			pSock->sPacket.type = RSP_NODATA;
			AddParamList(&pSock->sPacket, PMT_VALUE4, 4, &fieldLength, pSock->csParam);
		}
		else 
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		}
	}
	else 
	{
		pSock->sPacket.type = RSP_ERROR;
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	if(pSock->hStmt)
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	return 0;
}

long udbBackupDatabase(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		RemoveColumnList(pSock->colList);
		return 0;
	}

	CString	strPath;
	if(pSock->dbType != DB_ACCESS) // 일단 MDB 만 처리함
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NOACCESSDB;
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	else // MDB면 일단 HDBC Disconnect 시킴 ==> 백업후 Connect 함
	{
		// MDB Path 얻음
		CDatabase m_db;
		CString str;
		str.Format("ODBC;UID=%s;PWD=%s", pSock->dsnId, pSock->dsnPwd);
		m_db.Open(pSock->dsnName, FALSE, TRUE, str);
		strPath = m_db.GetDatabaseName();
		m_db.Close();
	}
	
	CString sourFile, destFile, compressFile;
	sourFile.Format("%s.mdb", strPath);

	// 백업 파일 Path 받기
	ParamData	*ppd;
	POSITION	pos;
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	if(ppd->len < 5) // 기본 파일로 저장
	{
		char	date[26];
		COleDateTime tm = COleDateTime::GetCurrentTime();
		sprintf(date, "%04d%02d%02d%02d%02d%02d", tm.GetYear(), tm.GetMonth(), tm.GetDay(), tm.GetHour(), tm.GetMinute(), tm.GetSecond());
		destFile.Format("%s_%s.mdb", strPath, date);
		compressFile.Format("%s_cpr.mdb", strPath);
	}
	else
	{
		destFile = ppd->data;
	}

	// 일단 동일한 DSN 에 대해 모두 연결 짜르고 파일 처리함.
	// 우선 연동형 HDBC는 mdbList에서 짜름(hdbc유지 : 포인트로 연결되 있음)
	mdbItem	*pItem;
	pos = mdbList.GetHeadPosition();
	while(pos)
	{
		pItem = (mdbItem*)mdbList.GetAt(pos);
		if(!stricmp(pItem->dsnName, pSock->dsnName)) // 동일한 DSN NAME
		{
			EnterCriticalSection(&pItem->cs); // 다시 연결까지 사용못하게 막음(by kks)
			if(pSock->hStmt)
			{
				if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("[dbBackup] Fail FreeStmt.!!!");
				pSock->hStmt = NULL;
			}
			SQLDisconnect(pItem->hDbc);
		}
		mdbList.GetNext(pos);
	}
	// 독립형 HDBC는 직접 짜름
	CClientSocket *pSocket;
	pos = listSocket.GetHeadPosition();
	while(pos)
	{
		pSocket = (CClientSocket*)listSocket.GetAt(pos);
		if(pSocket->dbType == DB_ACCESS && pSocket->fIsolate == true)
		{
			if(!stricmp(pSocket->dsnName, pSock->dsnName)) // 동일한 DSN NAME
			{
				if(pSock->hStmt)
				{
					if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("[dbBackup] Fail FreeStmt.!!!");
					pSock->hStmt = NULL;
				}
				SQLDisconnect(pSocket->hDbc);
				SQLFreeConnect(pSocket->hDbc);
				pSocket->hDbc = NULL; // 다른곳의 사용을 막음
			}
		}
		listSocket.GetNext(pos);
	}

	// 백업 방식 바뀜 
	// 1. 원본파일 복사 -> 백업본
	// 2. 원본 압축 -> 압축본
	// 3. 압축 실패 하더라도 원본은 그대로 남아 있음 
	// 4. 압축 성공시 압축본 -> 원본파일로 바꿈
	// 5. 재 연결	
	DeleteFile(destFile);
	bool isSuccessFileCopy;
	isSuccessFileCopy = CopyFile(sourFile, destFile, true);  
	//MoveFile(sourFile, destFile);

	// 압축 진행(백업과 동시진행 : 백업파일로 변경 => 압축통한 원본재생성)
#ifndef _WIN64
	
	// Dao, Jet 데이터베이스는 64bit를 지원하지 않는다.
	bool bCompact;
	try
	{
		AfxGetModuleState()->m_dwVersion = 0x0601; // Use MFC in a Shared DLL 에서만 가능함.
		AfxDaoInit();
		// 임시파일로 압축저장
		CString	strPwd = "";
		if(strlen(pSock->dsnPwd) > 0) strPwd.Format(";PWD=%s", pSock->dsnPwd);
		//CDaoWorkspace::CompactDatabase(destFile, sourFile, dbLangGeneral, dbDecrypt, strPwd); // 백업 방식 바뀜 
		CDaoWorkspace::CompactDatabase(sourFile, compressFile, dbLangGeneral, dbDecrypt, strPwd);
		bCompact = true;
	}
	catch (CException* e)
	{
		//e->ReportError(MB_ICONEXCLAMATION);
		e->Delete();
		bCompact = false;
	}

	AfxDaoTerm();
	
	if(bCompact && isSuccessFileCopy &&PathFileExists(compressFile)) // 파일 권한으로 안될 수 있기에 CopyFile 이 정상적으로 되었는지 확인
	{
		DeleteFile(sourFile);
		MoveFile(compressFile, sourFile);
	}

#endif
	
	// 끊었던 ODBC 다시 연결함
	bool	bResult = true;
	RETCODE	retCode;
	pos = mdbList.GetHeadPosition();
	while(pos)
	{
		pItem = (mdbItem*)mdbList.GetAt(pos);
		if(!stricmp(pItem->dsnName, pSock->dsnName)) // 동일한 DSN NAME
		{
			retCode = SQLConnect(pItem->hDbc, (SQLCHAR*)pItem->dsnName, SQL_NTS, 
											(SQLCHAR*)pItem->dsnId, SQL_NTS, 
											(SQLCHAR*)pItem->dsnPwd, SQL_NTS);
			if(retCode != SQL_SUCCESS && retCode != SQL_SUCCESS_WITH_INFO)
			{
				bResult = false;
			}
		}
		LeaveCriticalSection(&pItem->cs); // 다시 사용가능(by kks)
		mdbList.GetNext(pos);
	}

	// 독립형 HDBC는 직접 연결
	pos = listSocket.GetHeadPosition();
	while(pos)
	{
		pSocket = (CClientSocket*)listSocket.GetAt(pos);
		if(pSocket->dbType == DB_ACCESS && pSocket->fIsolate == true)
		{
			if(!stricmp(pSocket->dsnName, pSock->dsnName))
			{
				SQLAllocConnect(henv, &pSocket->hDbc);
				retCode = SQLConnect(pSocket->hDbc, (SQLCHAR*)pSocket->dsnName, SQL_NTS, 
												(SQLCHAR*)pSocket->dsnId, SQL_NTS, 
												(SQLCHAR*)pSocket->dsnPwd, SQL_NTS);
				if(retCode != SQL_SUCCESS && retCode != SQL_SUCCESS_WITH_INFO)
				{
					bResult = false;
				}
			}
		}
		listSocket.GetNext(pos);
	}
	if(bResult == false)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_COMPACTRECONN;
	}

#ifndef _WIN64
	if(!bCompact)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ERRORCOMPACT;
	}
#endif

	// Send Response Packet
	if(pSock->errType == PMT_NORMAL)
	{
		pSock->sPacket.type = RSP_OK;
	}
	else
	{
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}
	return 0;
}

long udbCallProcDirect(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	RETCODE	retCode;
	ParamData *ppd;
	POSITION pos;

	// Execute Query
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}

	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	retCode = SQLExecDirect(pSock->hStmt, ppd->data, SQL_NTS);
	if(retCode != SQL_SUCCESS)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		if(pSock->hStmt)
		{
			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
			pSock->hStmt = NULL;
		}
		return 0;
	}

	// Binding Column
	ColumnInfo	*pci;
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	short	count = 1;
	long	idx = 0;
	while(idx<ppd->len)
	{
		pci = (ColumnInfo*)malloc(sizeof ColumnInfo);
		pci->type = ppd->data[idx]; idx += 1;

		long size;
		memcpy(&size, &ppd->data[idx], 4); idx += 4;
		pci->size = size;

		pci->pBuf = (void*)malloc(pci->size);
		//pci->pLen = (long*)malloc(sizeof(long));
		pci->pLen = (SQLLEN*)malloc(sizeof(SQLLEN));
		pSock->colList.AddTail(pci);

		retCode = dbBindCol(pSock->hStmt, count, pci, pSock->dbType);
		if(retCode != SQL_SUCCESS)
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			if(pSock->hStmt)
			{
				if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
				pSock->hStmt = NULL;
			}
			RemoveColumnList(pSock->colList);
			return 0;
		}
		count ++; // Column Index ++;
	}
	
	retCode = SQLFetch(pSock->hStmt);
	if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		pSock->sPacket.type = RSP_OK;
	}
	else if(retCode == SQL_NO_DATA) // None Record With ID
	{
		pSock->sPacket.type = RSP_NODATA;
	}
	else 
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}

	if(pSock->hStmt)
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}
	
	if(pSock->sPacket.type == RSP_OK)
	{
		// Make Column Buffer
		BYTE	*buffer = NULL;
		long	len = 0;
		count = pSock->colList.GetCount();
		pos = pSock->colList.GetHeadPosition();
		while(pos != NULL)
		{
			pci = (ColumnInfo*)pSock->colList.GetNext(pos);
			if(*pci->pLen < 0) *pci->pLen = 0;

			if(len == 0) buffer = (BYTE*)malloc(4 + *pci->pLen);
			else buffer = (BYTE*)realloc(buffer, len + 4 + *pci->pLen);
			
			long _len = *pci->pLen;
			memcpy(&buffer[len], &_len, 4); len += 4;
			memcpy(&buffer[len], pci->pBuf, *pci->pLen); len += *pci->pLen;
		}
		AddParamList(&pSock->sPacket, PMT_COLDATA, len, buffer, pSock->csParam);
		free(buffer);
	}
	RemoveColumnList(pSock->colList);
	return 0;
}

long udbCallProcBinding(CClientSocket *pSock)
{
	pSock->errType = PMT_NORMAL;
	if(henv == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_ALLOCHENV;
	}
	if(pSock->hDbc == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONEHDBC;
	}
	if(pSock->hStmt != NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_DBLSTMT;
	}
	
	if(pSock->errType != PMT_NORMAL)
	{
		pSock->errType = PMT_ERRORDB;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	
	RETCODE	retCode;
	CString	query;
	ParamData *ppd;
	POSITION pos;

	// Allocate statement handle.
	SQLAllocStmt(pSock->hDbc, &pSock->hStmt);
	if(pSock->hStmt == NULL)
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = ERR_NONESTMT;
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
		return 0;
	}
	
	// Pasing Parameter
	pos = pSock->rPacket.paramList.GetHeadPosition();
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	query = ppd->data;
	
	// Prepare Query
// 	retCode = SQLPrepare(pSock->hStmt, (BYTE*)query.GetBuffer(0), SQL_NTS);
// 	if(retCode != SQL_SUCCESS)
// 	{
// 		pSock->errType = PMT_ERRORDB;
// 		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
// 		ErrorProcess(pSock->errType, pSock->errCode);
// 		pSock->sPacket.type = RSP_ERROR;
// 		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
// 		if(pSock->hStmt)
// 		{
// 			if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
// 			pSock->hStmt = NULL;
// 		}
// 		return 0;
// 	}

	// Bind the parameter
	BindingInfo	*pbi;
	ppd = (ParamData*)pSock->rPacket.paramList.GetNext(pos);
	short	count = 1;
	long	idx = 0;
	while(idx<ppd->len)
	{
		pbi = (BindingInfo*)malloc(sizeof BindingInfo);
		memcpy(&pbi->ioType, &ppd->data[idx], 2); idx += 2;
		pbi->valType = ppd->data[idx]; idx += 1;

		long size;
		memcpy(&size, &ppd->data[idx], 4); idx += 4;
		pbi->size = size;

		pbi->pBuf = (void*)malloc(pbi->size);
		memcpy(pbi->pBuf, &ppd->data[idx], pbi->size); idx += pbi->size;
		//pbi->pLen = (long*)malloc(sizeof(long));
		pbi->pLen = (SQLLEN*)malloc(sizeof(SQLLEN));
		*pbi->pLen = pbi->size;
		pSock->bindList.AddTail(pbi);
		
		retCode = dbBindParameter(pSock->hStmt, count, pbi->ioType, pbi, pSock->dbType);
		if(retCode != SQL_SUCCESS)
		{
			pSock->errType = PMT_ERRORDB;
			pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
			ErrorProcess(pSock->errType, pSock->errCode);
			pSock->sPacket.type = RSP_ERROR;
			AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
			if(pSock->hStmt)
			{
				if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
				pSock->hStmt = NULL;
			}
			RemoveBindingList(pSock->bindList);
			return 0;
		}
		count ++; // Column Index ++;
	}

	// Execute command
	retCode = SQLExecDirect(pSock->hStmt, (UCHAR*)query.GetBuffer(0), SQL_NTS);
	if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		pSock->sPacket.type = RSP_OK;
	}
	else if(retCode == SQL_NO_DATA) // None Record
	{
		pSock->sPacket.type = RSP_NODATA;
	}
	else 
	{
		pSock->errType = PMT_ERRORDB;
		pSock->errCode = GetSqlErrorCode(henv, pSock->hDbc, pSock->hStmt);
		ErrorProcess(pSock->errType, pSock->errCode);
		pSock->sPacket.type = RSP_ERROR;
		AddParamList(&pSock->sPacket, pSock->errType, pSock->errCode, pSock->csParam);
	}

	while ((retCode = SQLMoreResults(pSock->hStmt)) != SQL_NO_DATA);

	if(pSock->hStmt)
	{
		if(SQLFreeStmt(pSock->hStmt, SQL_DROP) != SQL_SUCCESS) message_output("Fail FreeStmt.!!!");
		pSock->hStmt = NULL;
	}

	if(pSock->sPacket.type == RSP_OK)
	{
		// Make Column Buffer
		BYTE	*buffer = NULL;
		long	len = 0;
		count = pSock->bindList.GetCount();
		pos = pSock->bindList.GetHeadPosition();
		while(pos != NULL)
		{
			pbi = (BindingInfo*)pSock->bindList.GetNext(pos);
			if(*pbi->pLen < 0) *pbi->pLen = 0;
			
			if(len == 0) buffer = (BYTE*)malloc(4 + *pbi->pLen);
			else buffer = (BYTE*)realloc(buffer, len + 4 + *pbi->pLen);
			
			long _len = *pbi->pLen;
			memcpy(&buffer[len], &_len, 4); len += 4;
			memcpy(&buffer[len], pbi->pBuf, *pbi->pLen); len += *pbi->pLen;
		}
		AddParamList(&pSock->sPacket, PMT_COLDATA, len, buffer, pSock->csParam);
		free(buffer);
	}
	RemoveBindingList(pSock->bindList);
	return 0;
}


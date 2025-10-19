#include "stdafx.h"
#include "DBFunc.h"

HDBC	g_hdbc;
HENV	hEnv;
CRITICAL_SECTION g_dbcs;	

HDBC	g_hdbc_UNIS;
HENV	hEnv_UNIS;
CRITICAL_SECTION g_dbcs_UNIS;	

int _dberr = 0;
int dbType = 0;	// 0: Access, 1:SQL Server, 2:Oracle
//int dataType[3][8] =  {SQL_INTEGER, SQL_SMALLINT, SQL_CHAR, SQL_VARCHAR, SQL_LONGVARCHAR, SQL_BINARY, SQL_VARBINARY, SQL_LONGVARBINARY,  // Access 
//					        SQL_INTEGER, SQL_SMALLINT, SQL_CHAR, SQL_VARCHAR, SQL_LONGVARCHAR, SQL_BINARY, SQL_VARBINARY, SQL_LONGVARBINARY,  // SQL Server
//  				           SQL_DECIMAL, SQL_DECIMAL,  SQL_CHAR, SQL_VARCHAR, SQL_LONGVARCHAR, SQL_BINARY, SQL_VARBINARY, SQL_LONGVARBINARY}; // Oracle 

///////////////////////////////////////////////////////////////////////////////////////////////////////
// DB 연결해제
///////////////////////////////////////////////////////////////////////////////////////////////////////
bool DBConnect()
{
	
	RETCODE retCode;

	retCode = SQLAllocEnv( &hEnv );
	retCode = SQLAllocConnect(hEnv, &g_hdbc);

	if(!DBGetOdbcDataSource())
	{
		SQLDisconnect(g_hdbc);
		SQLFreeConnect(g_hdbc);
		SQLFreeEnv(hEnv);
		g_hdbc = NULL;
		hEnv = NULL;
		return FALSE;
	}

	retCode = SQLConnect( g_hdbc, 
						  (SQLCHAR *)"ACCESS", SQL_NTS,
						  (SQLCHAR *)"fdmsusr", SQL_NTS,  
						  (SQLCHAR *)"fdmsamho", SQL_NTS );

	if (retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		return TRUE;
	}

	SQLDisconnect(g_hdbc);
	SQLFreeConnect(g_hdbc);
	SQLFreeEnv(hEnv);
	g_hdbc = NULL;
	hEnv = NULL;

	return false;

}

bool DBConnect_UNIS()
{
	
	RETCODE retCode;

	retCode = SQLAllocEnv( &hEnv_UNIS );
	retCode = SQLAllocConnect(hEnv_UNIS, &g_hdbc_UNIS);

	if(!DBGetOdbcDataSource_UNIS())
	{
		SQLDisconnect(g_hdbc_UNIS);
		SQLFreeConnect(g_hdbc_UNIS);
		SQLFreeEnv(hEnv_UNIS);
		g_hdbc_UNIS = NULL;
		hEnv_UNIS = NULL;
		return FALSE;
	}

	retCode = SQLConnect( g_hdbc_UNIS, 
						  (SQLCHAR *)"UNIS", SQL_NTS,
						  (SQLCHAR *)"unisuser", SQL_NTS,  
						  (SQLCHAR *)"unisamho", SQL_NTS );

	if (retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		return TRUE;
	}

	SQLDisconnect(g_hdbc_UNIS);
	SQLFreeConnect(g_hdbc_UNIS);
	SQLFreeEnv(hEnv_UNIS);
	g_hdbc_UNIS = NULL;
	hEnv_UNIS = NULL;

	return false;

}

void DBDisConnect(void)
{
	// Disconnect Environment.
	//........................
	if(g_hdbc != NULL && hEnv != NULL)
	{
		SQLDisconnect( g_hdbc );

		// Free Connection and Environment.
		//.................................
		SQLFreeConnect( g_hdbc );
		SQLFreeEnv( hEnv );
		g_hdbc = NULL;
		hEnv = NULL;
	}
}

void DBDisConnect_UNIS(void)
{
	// Disconnect Environment.
	//........................
	if(g_hdbc_UNIS != NULL && hEnv_UNIS != NULL)
	{
		SQLDisconnect( g_hdbc_UNIS );

		// Free Connection and Environment.
		//.................................
		SQLFreeConnect( g_hdbc_UNIS );
		SQLFreeEnv( hEnv_UNIS );
		g_hdbc_UNIS = NULL;
		hEnv_UNIS = NULL;
	}
}

///////////////////////////////////////////////////////////////////////////////////////////////////////
// DB에 재연결
///////////////////////////////////////////////////////////////////////////////////////////////////////
bool DBReconnection(void)
{
	bool bResult;

	EnterCriticalSection(&g_dbcs);

	DBDisConnect();

	Sleep(1000);

	bResult = DBConnect();

	LeaveCriticalSection(&g_dbcs);

	return bResult;
}

bool DBReconnection_UNIS(void)
{
	bool bResult;

	EnterCriticalSection(&g_dbcs_UNIS);

	DBDisConnect_UNIS();

	Sleep(1000);

	bResult = DBConnect_UNIS();

	LeaveCriticalSection(&g_dbcs_UNIS);

	return bResult;
}


bool DBGetOdbcDataSource(void)
{
	RETCODE		retCode;
	const int	cbDsnMax  = 128;
	const int	cbDespMax = 128;
	BYTE		szDsn[cbDsnMax], szDesp[cbDespMax];
	short		cbDsn, cbDesp;

	retCode = SQLDataSources(hEnv, SQL_FETCH_FIRST_SYSTEM, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);

	if(retCode == SQL_ERROR)
		return FALSE;


	while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		if(strnicmp((const char *)szDsn, "ACCESS", 6) == 0 && strlen((char*)szDsn) == 6) break;
		retCode = SQLDataSources(hEnv, SQL_FETCH_NEXT, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);
	}

	if(strnicmp((const char *)szDsn, "ACCESS", 6) != 0 || strlen((char*)szDsn) != 6) 
	{
		dbType = 99;
		return FALSE;
	}

	CString str = szDesp;

	if(str.Find("Access") != -1)
		dbType = 0;
	if(str.Find("SQL Server") != -1)
		dbType = 1;
	if(str.Find("Oracle") != -1)
		dbType = 2;
	if(str.Find("UniSQL") != -1)
		dbType = 3;

	return TRUE;

}

bool DBGetOdbcDataSource_UNIS(void)
{
	RETCODE		retCode;
	const int	cbDsnMax  = 128;
	const int	cbDespMax = 128;
	BYTE		szDsn[cbDsnMax], szDesp[cbDespMax];
	short		cbDsn, cbDesp;

	retCode = SQLDataSources(hEnv_UNIS, SQL_FETCH_FIRST_SYSTEM, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);

	if(retCode == SQL_ERROR)
		return FALSE;


	while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		if(strnicmp((const char *)szDsn, "UNIS", 4) == 0 && strlen((char*)szDsn) == 4) break;
		retCode = SQLDataSources(hEnv_UNIS, SQL_FETCH_NEXT, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);
	}

	if(strnicmp((const char *)szDsn, "UNIS", 4) != 0 || strlen((char*)szDsn) != 4) 
	{
		dbType = 99;
		return FALSE;
	}

/*
	CString str = szDesp;

	if(str.Find("Access") != -1)
		dbType = 0;
	if(str.Find("SQL Server") != -1)
		dbType = 1;
	if(str.Find("Oracle") != -1)
		dbType = 2;
	if(str.Find("UniSQL") != -1)
		dbType = 3;*/


	return TRUE;

}

int DBGetErrorCode(HSTMT hStmt)
{
	char  pszError[1024];
	UCHAR szState[6];
	LONG  lNativeError;
	SHORT nMsgLen, nMaxLen = 1024;

	SQLError(hEnv, g_hdbc, hStmt, &szState[0], &lNativeError, (UCHAR FAR*)pszError, nMaxLen, &nMsgLen);

	TCHAR szClass[3]; ZeroMemory(szClass, sizeof szClass);
	TCHAR szSubClass[4]; ZeroMemory(szSubClass, sizeof szSubClass);
	CopyMemory(szClass, szState, 2);
	CopyMemory(szSubClass, &szState[2], 3);

	if(!strcmp(szClass, "08"))
		_dberr = 2; // DBERR_CONNECT
	else if(!strcmp(szClass, "23") && !strcmp(szSubClass, "000"))
		_dberr = 3; // DBERR_EXISTS
	else if(!strcmp(szClass, "28"))
		_dberr = 4; // DBERR_INVACCESS;
	else if(!strcmp(szClass, "S1"))
	{
		if(!strcmp(szSubClass, "001"))
			_dberr = 5; // DBERR_NOMEMORY
		else if(!strcmp(szSubClass, "T00"))
			_dberr = 6; // // DBERR_TIMEOUT
		else  if(!strcmp(szSubClass, "000"))
			_dberr = 2; // DBERR_NETWORK
		else  
			_dberr = 1; // DBERR_GENERAL
	}
	else if(!strcmp(szClass, "IM"))
	{
		if(!strcmp(szSubClass, "001"))
			_dberr = 7; // DBERR_DRVFUNCTION
		else
			_dberr = 8; // DBERR_DRVFAIL
	}
	else if(!strcmp(szClass, "01"))
		_dberr = 1; // DBERR_GENERAL
	else if(!strcmp(szClass, "00"))
		_dberr = 0; // DBERR_NONE
//	else 
//		_dberr = 2;

	if(nMsgLen == 0) _dberr = 0;

	return _dberr;
}


////////////////////////////////////////////////////////////////////////////////////
//  sqlQuery 실행
bool DBExecuteSql(LPTSTR sqlQuery)
{
	if(_dberr == 2) return false;

	HSTMT   hStmt;
	RETCODE retCode;
	bool	bResult = FALSE;

	EnterCriticalSection(&g_dbcs);

	SQLAllocStmt(g_hdbc, &hStmt);
	retCode = SQLPrepare(hStmt, (UCHAR*)sqlQuery, SQL_NTS);

	if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		retCode = SQLExecute( hStmt );
		if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
		{
			SQLTransact(SQL_NULL_HENV, g_hdbc,SQL_COMMIT);
			bResult = true;
		}
		else
		{
			SQLTransact(SQL_NULL_HENV, g_hdbc, SQL_ROLLBACK);
			bResult = false; 
		}
	}
	
	_dberr = DBGetErrorCode(hStmt);
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);

	if(bResult == FALSE) 
	{
	}

	return bResult;
}


int DBGetDataWithByteBinding(char *query, BYTE *buff, int buffSize)
{
	if(_dberr == 2) return false;

	HSTMT   hStmt;
	RETCODE	retCode;
	SDWORD  dwbyteLen;
	int     sqlLen, retLen;

	sqlLen = strlen(query);
	dwbyteLen = buffSize;
	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);
	retCode = SQLExecDirect(hStmt, (UCHAR*)query, sqlLen+1);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		retCode = SQLFetch( hStmt );
		if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			retCode = SQLGetData( hStmt, 1, SQL_C_CHAR, buff, buffSize, &dwbyteLen);
			if(retCode == SQL_SUCCESS) 
				retLen = dwbyteLen;
			else 
				retLen = 0;
		}
		else 
			retLen = 0;
	}
	else 
		retLen = 0;;

	_dberr = DBGetErrorCode(hStmt);
    SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);

	return (retLen);
}

// Record Get (0:Error, 1:OK, 2:None)
BYTE DBRecordGetWithId(char *tName, int id, int pr1, ...)
{
	if(_dberr == 2) return false;

	BYTE	bResult;
	HSTMT   hStmt;
	RETCODE	retCode;
	char	q[4096];
	int		qLen;
	char	*fieldName;
	int		targetType;
	void	*targetPoint;
	int		targetLen;
	long	*lpLen;
	int		columnNum = 1;
	int		count;

	va_list	marker;

	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);

	sprintf(q, "select ");
	count = pr1;
	va_start(marker, pr1);
	while(true)
	{
		fieldName = va_arg(marker, char*);
		strcat(q, fieldName);
		targetType = va_arg(marker, int);
		targetPoint = va_arg(marker, void*);
		targetLen = va_arg(marker, int);
		lpLen = va_arg(marker, long *);
		SQLBindCol(hStmt, columnNum, targetType, targetPoint, targetLen, lpLen);
		columnNum++;
		if(columnNum > count) break; // end
		strcat(q, ", "); // Insert Separate
	}
	va_end(marker);

	qLen = strlen(q);
	sprintf(&q[qLen], " from %s where id=%d", tName, id); // Add Condition
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, strlen(q));
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		retCode = SQLFetch( hStmt );
		if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO) 
			bResult = 1;
		else if(retCode == SQL_NO_DATA) // None Record With ID
			bResult = 2;
		else 
			bResult = 0;
	}
	else
		bResult = 0; // Error

	_dberr = DBGetErrorCode(hStmt);
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);

	// Get Data Reset NULL
	if(bResult == 1)
	{
		columnNum = 1;
		va_start(marker, pr1);
		while(true)
		{
			fieldName = va_arg(marker, char*);
			targetType = va_arg(marker, int);
			targetPoint = va_arg(marker, void*);
			targetLen = va_arg(marker, int);
			lpLen = va_arg(marker, long *);
			if(targetType == SQL_C_CHAR && *lpLen == -1)
			{
				// No Column Data
				sprintf((char*)targetPoint, ""); // NULL String
				*lpLen = 0;
			}
			columnNum++;
			if(columnNum > count) break; // end
		}
		va_end(marker);
	}

	if(bResult == FALSE) 
	{
	}

	return bResult;
}

// Record Get (0:Error, 1:OK, 2:None)
BYTE DBOneRecordGet(char *tName, char *wherequery, int pr1, ...)
{
	if(_dberr == 2) return false;

	BYTE	bResult;
	HSTMT   hStmt;
	RETCODE	retCode;
	char	q[4096];
	int		qLen;
	char	*fieldName;
	int		targetType;
	void	*targetPoint;
	int		targetLen;
	long	*lpLen;
	int		columnNum = 1;
	int		count;

	va_list	marker;

	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);

	sprintf(q, "SELECT ");
	count = pr1;
	va_start(marker, pr1);
	while(true)
	{
		fieldName = va_arg(marker, char*);
		strcat(q, fieldName);
		targetType = va_arg(marker, int);
		targetPoint = va_arg(marker, void*);
		targetLen = va_arg(marker, int);
		lpLen = va_arg(marker, long *);
		SQLBindCol(hStmt, columnNum, targetType, targetPoint, targetLen, lpLen);
		columnNum++;
		if(columnNum > count) break; // end
		strcat(q, ", "); // Insert Separate
	}
	va_end(marker);

	qLen = strlen(q);
	sprintf(&q[qLen], " from %s where '%s'", tName, wherequery); // Add Condition
	retCode = SQLExecDirect(hStmt, (UCHAR*)q, strlen(q));
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		retCode = SQLFetch( hStmt );
		if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO) 
			bResult = 1;
		else if(retCode == SQL_NO_DATA) // None Record With ID
			bResult = 2;
		else 
			bResult = 0;
	}
	else
		bResult = 0; // Error

	_dberr = DBGetErrorCode(hStmt);
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);

	// Get Data Reset NULL
	if(bResult == 1)
	{
		columnNum = 1;
		va_start(marker, pr1);
		while(true)
		{
			fieldName = va_arg(marker, char*);
			targetType = va_arg(marker, int);
			targetPoint = va_arg(marker, void*);
			targetLen = va_arg(marker, int);
			lpLen = va_arg(marker, long *);
			if(targetType == SQL_C_CHAR && *lpLen == -1)
			{
				// No Column Data
				sprintf((char*)targetPoint, ""); // NULL String
				*lpLen = 0;
			}
			columnNum++;
			if(columnNum > count) break; // end
		}
		va_end(marker);
	}

	if(bResult == FALSE) 
	{
	}

	return bResult;
}

// Record Insert (0:Error, 1:OK)
BYTE DBRecordInsertWithData(char *tName, int pr1, ...)
{
	if(_dberr == 2) return false;

	BYTE	bResult;
	HSTMT   hStmt;
	RETCODE	retCode;
	char	q[4096];
	char	*fieldName;
	int		valType;
	int		paraType;
	void	*dataPoint;
	long	*lpLen;
	int		columnNum = 1;
	int		count;

	va_list	marker;
	EnterCriticalSection(&g_dbcs_UNIS);
	SQLAllocStmt(g_hdbc_UNIS, &hStmt);

	sprintf(q, "insert into %s(", tName);
	count = pr1;
	va_start(marker, pr1);
	while(true)
	{
		fieldName = va_arg(marker, char*);
		strcat(q, fieldName);
		valType = va_arg(marker, int);
		paraType = va_arg(marker, int);
		dataPoint = va_arg(marker, void*);
		lpLen = va_arg(marker, long *);
		SQLBindParameter(hStmt, columnNum, SQL_PARAM_INPUT, valType, paraType, *lpLen, 0, dataPoint, 0, lpLen);
		columnNum++;
		if(columnNum > count) break; // end
		strcat(q, ", "); // Insert Separate
	}
	va_end(marker);

	strcat(q, ") values (");
	for(columnNum=1; columnNum < count; columnNum++) strcat(q, "?, ");
	strcat(q, "?)");

	retCode = SQLPrepare(hStmt, (UCHAR*)q, SQL_NTS);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		retCode = SQLExecute(hStmt);
		if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
			bResult = 1;
		else 
			bResult = 0;
	}
	else bResult = 0;

	_dberr = DBGetErrorCode(hStmt);
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs_UNIS);

	if(bResult == FALSE) 
	{
	}

	return bResult;
}

// Record Update (0:Error, 1:OK)
BYTE DBRecordUpdateWithId(char *tName, char *id, int pr1, ...)
{
	if(_dberr == 2) return false;

	bool	bResult = false;
	HSTMT   hStmt;
	RETCODE	retCode;
	char	q[4096];
	int		qLen;
	char	*fieldName;
	int		valType;
	int		paraType;
	void	*dataPoint;
	long	*lpLen;
	int		columnNum = 1;
	int		count;

	va_list	marker;

	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt(g_hdbc, &hStmt);

	sprintf(q, "UPDATE %s SET ", tName);
	count = pr1;
	va_start(marker, pr1);
	while(true)
	{
		fieldName = va_arg(marker, char*);
		strcat(q, fieldName);
		valType = va_arg(marker, int);
		paraType = va_arg(marker, int);
		dataPoint = va_arg(marker, void*);
		lpLen = va_arg(marker, long *);
		SQLBindParameter(hStmt, columnNum, SQL_PARAM_INPUT, valType, paraType, *lpLen, 0, dataPoint, 0, lpLen);
		columnNum++;
		if(columnNum > count) break; // end
		strcat(q, "=?, "); // Insert Separate
	}
	va_end(marker);

	qLen = strlen(q);
	sprintf(&q[qLen], "=? WHERE userno='%s'", id); // Add Condition
	retCode = SQLPrepare(hStmt, (UCHAR*)q, SQL_NTS);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		retCode = SQLExecute(hStmt);
		if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
			bResult = 1;
		else
			bResult = 0;
	}
	else bResult = 0;

	_dberr = DBGetErrorCode(hStmt);
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);

	if(bResult == FALSE) 
	{
	}

	return bResult;
}

BYTE DBRecordDeleteWithField(LPTSTR table, LPTSTR field, char *id)
{
	if(_dberr == 2) return false;

	HSTMT   hStmt;
	UCHAR	q[1024];
	RETCODE retCode;
	BYTE	bResult;

	wsprintf((char*)q, "delete from %s where %s='%s'",table, field, id);

	EnterCriticalSection(&g_dbcs);
	SQLAllocStmt( g_hdbc, &hStmt );
	retCode = SQLExecDirect(hStmt, q, SQL_NTS);
	if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
	{
		bResult = 1;
	}
	else
	{
		bResult = 0; 
	}

	_dberr = DBGetErrorCode(hStmt);
	SQLFreeStmt( hStmt, SQL_DROP );
	LeaveCriticalSection(&g_dbcs);

	if(bResult == FALSE) 
	{
	}

	return bResult;
}


#include "stdafx.h"
#include "ACServer.h"
#include "MainFrame.h"
#include "OdbcObject.h"

SQLRETURN dbBindCol(HSTMT hStmt, short columnNum, long colType, void *colData, long colSize, long *pLen, long dbType)
{
	SQLSMALLINT	targerType;

	// Column Type Convert
	switch(colType)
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
	default:
		targerType = SQL_C_DEFAULT;
		break;
	}
	return SQLBindCol(hStmt, columnNum, targerType, colData, colSize, pLen);
}

SQLRETURN dbBindParameter(HSTMT hStmt, short columnNum, short ioType, short colType, void *colData, long *pLen, long dbType)
{
	SQLSMALLINT	valueType, paramType;

	// Column Type Convert
	switch(colType)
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
		if(dbType == DB_ORACLE) paramType = SQL_DECIMAL;
		else paramType = SQL_SMALLINT;
		break;
	case COL_SHORT:
		valueType = SQL_C_SHORT;
		if(dbType == DB_ORACLE) paramType = SQL_DECIMAL;
		else paramType = SQL_SMALLINT;
		break;
	case COL_LONG:
		valueType = SQL_C_LONG;
		if(dbType == DB_ORACLE) paramType = SQL_DECIMAL;
		else paramType = SQL_INTEGER;
		break;
	case COL_DOUBLE:
		valueType = SQL_C_DOUBLE;
		if(dbType == DB_ORACLE) paramType = SQL_DOUBLE;
		else paramType = SQL_DOUBLE;
		break;
	default:
		valueType = SQL_C_DEFAULT;
		paramType = SQL_DEFAULT;
		break;
	}
	return SQLBindParameter(hStmt, columnNum, ioType, valueType, paramType, *pLen, 0, colData, *pLen, pLen);
}

// HENV Allocation해서 계속 사용하면 성능 떨어지고 메모리 늘어남.(연속 Connect/Disconnect 할 경우)
// Disconnect시에 SQLFreeEnv()해서 해제시키고 연결시 다시 SQLAllocEnv()함.

COdbcObject::COdbcObject()
{
	hEnv = NULL;
	hDbc = NULL;

	regState = 0; // 미확인, 1:등록확인, 2:미등록
	fStateDB = false;
	
	errMsg = "";

	dbError = 0;

	InitializeCriticalSection(&m_cs);
}

COdbcObject::~COdbcObject()
{
	if(hDbc)
	{
		SQLDisconnect(hDbc);
		SQLFreeConnect(hDbc);
		hDbc = NULL;
	}
	if(hEnv)
	{
		SQLFreeEnv(hEnv);
		hEnv = NULL;
	}
	fStateDB = false;
	DeleteCriticalSection(&m_cs);
}

BYTE COdbcObject::GetOdbcEntry(LPCSTR pDSN)
{
	regState = 0; //미확인

	RETCODE		retCode;
	const int	cbDsnMax  = 128;
	const int	cbDespMax = 128;
	BYTE		szDsn[cbDsnMax], szDesp[cbDespMax];
	short		cbDsn, cbDesp;

	if(hEnv == NULL)
	{
		SQLAllocEnv( &hEnv );
		if(hEnv == NULL)
		{
			errMsg = "Fail to SQLAllocEnv().!!!";
			return RSP_ERROR;
		}
	}

	retCode = SQLDataSources(hEnv, SQL_FETCH_FIRST_SYSTEM, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);
	if(retCode == SQL_ERROR)
	{
		errMsg = "Fail to SQLDataSources().!!!";
		return RSP_ERROR;
	}

	while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		if(!stricmp(pDSN, (char*)szDsn)) 
		{
			regState = 1; // 등록확인
			break;
		}
		retCode = SQLDataSources(hEnv, SQL_FETCH_NEXT, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);
	}

	if(regState != 1) // ODBC Entry 존재하지 않음
	{
		regState = 2; // 미등록확인
		dbType = DB_UNKNOWN;
		errMsg = "None match Data Sources.!!!";
		return RSP_ERROR;
	}

	CString str = CString(szDesp);
	str.MakeLower();

	if(str.Find("access") != -1)			dbType = DB_ACCESS;
	else if(str.Find("sql server") != -1)	dbType = DB_MSSQL;
	else if(str.Find("oracle") != -1)		dbType = DB_ORACLE;
	else if(str.Find("unisql") != -1)		dbType = DB_UNISQL;
	else if(str.Find("tibero") != -1)		dbType = DB_ORACLE;
	else									dbType = DB_UNKNOWN; // Unknown DB
	return RSP_OK;
}

BYTE COdbcObject::SetOdbcEntryForMDB(LPCSTR pDSN, LPCSTR pPath, LPCSTR pFile)
{
	regState = 0;	// 미확인
	
	if(hEnv == NULL)
	{
		SQLAllocEnv( &hEnv );
		if(hEnv == NULL)
		{
			errMsg = "Fail to SQLAllocEnv().!!!";
			return RSP_ERROR;
		}
	}

	// ODBC Entry 체크
	RETCODE		retCode;
	const int	cbDsnMax  = 128;
	const int	cbDespMax = 128;
	BYTE		szDsn[cbDsnMax], szDesp[cbDespMax];
	short		cbDsn, cbDesp;
	
	retCode = SQLDataSources(hEnv, SQL_FETCH_FIRST_SYSTEM, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);
	if(retCode == SQL_ERROR)
	{
		errMsg = "Fail to SQLDataSources().!!!";
		return RSP_ERROR;
	}

	while(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
	{
		if(!stricmp(pDSN, (char*)szDsn))
		{
			regState = 1; // 등록 확인
			break;
		}
		retCode = SQLDataSources(hEnv, SQL_FETCH_NEXT, szDsn, cbDsnMax, &cbDsn, szDesp, cbDespMax, &cbDesp);
	}

	if(regState != 1) regState = 2; // 미등록 확인

	if(regState == 1) // 등록시만 체크
	{
		CString str = szDesp;
		str.MakeLower();

		if(str.Find("access") != -1)			dbType = DB_ACCESS;
		else if(str.Find("sql server") != -1)	dbType = DB_MSSQL;
		else if(str.Find("oracle") != -1)		dbType = DB_ORACLE;
		else if(str.Find("unisql") != -1)		dbType = DB_UNISQL;
		else if(str.Find("tibero") != -1)		dbType = DB_ORACLE;
		else									dbType = DB_UNKNOWN; // Unknown DB
		return RSP_OK;
	}
	else // 미등록시 ==> 생성함
	{
		// 지정 파일 Entry 생성
		OFSTRUCT ofs;
		CString strFullName;
		strFullName.Format("%s%s",pPath, pFile);
		HFILE	hFile = OpenFile(strFullName, &ofs, OF_EXIST);
		if(hFile == HFILE_ERROR) return RSP_ERROR;

		CString sAttributes;
		sAttributes.Format("DSN=%s", pDSN);
		sAttributes += "*Description=Fingerprint Identification System";
		sAttributes += "*FIL=MS Access;";	//	insert by cider								
		//ODBC 관리자에서 저장시 HKEY_CURRENT_USER ODBC.INI 로 이동이 되어 서비스 구동시 계정지정을 해야만 됨
		sAttributes += "*FileType=Access*DBQ=" + CString(pFile);
		sAttributes += CString("*DefaultDir=") + pPath + "*";
		sAttributes.Replace('*', 0);
		BOOL bCreated = SQLConfigDataSource(NULL, ODBC_ADD_SYS_DSN, "Microsoft Access Driver (*.mdb)", sAttributes);
		if(!bCreated) bCreated = SQLConfigDataSource(NULL, ODBC_ADD_SYS_DSN, "Driver Do Microsoft Access (*.mdb)", sAttributes);

		if(bCreated)
		{
			regState = 1; // 등록확인
			dbType = 0;
			return RSP_OK;
		}
		else
		{
			regState = 2; // 미등록임
			errMsg = "Fail to SQLConfigDataSources().!!!";
			dbType = DB_UNKNOWN; // 생성 실패
			return RSP_ERROR;
		}
	}
}

BYTE COdbcObject::dbConnect(LPCSTR odbcName, LPCSTR odbcId, LPCSTR odbcPwd)
{
	if(hDbc != NULL)
	{
		errMsg = "Already connected.!!!";
		return RSP_ERROR; // 이미 연결되어 있음
	}

	GetOdbcEntry(odbcName);
	
	if(regState != 1) // 미확인, 미등록
	{
		errMsg = "Fail to get Odbc Entry Info.!!!";
		return RSP_ERROR; // odbc 존재할때만 연결
	}
	
	if(hEnv == NULL)
	{
		SQLAllocEnv( &hEnv );
		if(hEnv == NULL)
		{
			errMsg = "Fail to SQLAllocEnv().!!!";
			return RSP_ERROR;
		}
	}

	EnterCriticalSection(&m_cs);

	RETCODE retCode;
	BYTE bResult;
	retCode = SQLAllocConnect( hEnv, &hDbc );
	if(hDbc == NULL)
	{
		if(hEnv)
		{
			SQLFreeEnv(hEnv);
			hEnv = NULL;
		}
		errMsg = "Fail to SQLAllocConnect().!!!";
		bResult = RSP_ERROR;
	}
	else
	{
		retCode = SQLConnect( hDbc, 
							  (unsigned char*)odbcName, SQL_NTS,
							  (unsigned char*)odbcId, SQL_NTS,  
							  (unsigned char*)odbcPwd, SQL_NTS );
		if (retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			fStateDB = true;
			bResult = RSP_OK;
		}
		else
		{
			SQLDisconnect(hDbc);
			SQLFreeConnect(hDbc);
			hDbc = NULL;
			if(hEnv)
			{
				SQLFreeEnv(hEnv);
				hEnv = NULL;
			}
			errMsg = "Fail to SQLConnect().!!!";
			bResult = RSP_ERROR;
		}
	}
	LeaveCriticalSection(&m_cs);
	return bResult;
}

void COdbcObject::dbDisConnect()
{
	EnterCriticalSection(&m_cs);
	
	fStateDB = false;

	if(hDbc)
	{
		SQLDisconnect( hDbc);
		SQLFreeConnect( hDbc);
		hDbc = NULL;
	}
	if(hEnv)
	{
		SQLFreeEnv(hEnv);
		hEnv = NULL;
	}
	LeaveCriticalSection(&m_cs);
}

// Record Read (RSP_OK, RSP_NODATA, RSP_ERROR)
BYTE COdbcObject::dbRecordRead(LPCSTR tName, int cnt, LPCSTR strWhere, ...)
{
	BYTE	bResult;
	HSTMT   hStmt = NULL;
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

	__try
	{
		EnterCriticalSection(&m_cs);

		if((retCode=SQLAllocStmt(hDbc, &hStmt)) == SQL_INVALID_HANDLE)
		{
			errMsg = "Fail to SQLAllocStmt().!!!";
			return RSP_ERROR;
		}

		sprintf(q, "select ");
		count = cnt;

		va_start(marker, strWhere);

		while(true)
		{
			fieldName = va_arg(marker, char*);
			strcat(q, fieldName);
			targetType = va_arg(marker, int);
			targetPoint = va_arg(marker, void*);
			targetLen = va_arg(marker, int);
			lpLen = va_arg(marker, long *);

			dbBindCol(hStmt, columnNum, targetType, targetPoint, targetLen, lpLen, dbType);

			columnNum++;
			if(columnNum > count) break; // end
			strcat(q, ", "); // Insert Separate
		}

		va_end(marker);

		qLen = strlen(q);

		sprintf(&q[qLen], " from %s %s", tName, strWhere); // Add Condition

		retCode = SQLExecDirect(hStmt, (UCHAR*)q, strlen(q));
		if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)	
		{
			retCode = SQLFetch( hStmt );
			if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO) 
				bResult = RSP_OK;
			else if(retCode == SQL_NO_DATA) // None Record With ID
				bResult = RSP_NODATA;
			else 
				bResult = RSP_ERROR;
		}
		else
		{
			bResult = RSP_ERROR; // Error
		}
	}
	__finally
	{
		dbGetErrorCode(hStmt);
		SQLFreeStmt( hStmt, SQL_DROP );
		LeaveCriticalSection(&m_cs);
	}
	return bResult;
}

// Record Insert (RSP_OK, RSP_ERROR)
BYTE COdbcObject::dbRecordWrite(LPCSTR tName, int cnt, ...)
{
	BYTE	bResult;
	HSTMT   hStmt = NULL;
	RETCODE	retCode;
	char	q[4096];
	char	*fieldName;
	int		colType;
	void	*dataPoint;
	int		columnNum = 1;
	int		count;
	long	lpLen[512];

	if(cnt > 512)
	{
		errMsg = "Too many parameter.!!!";
		return RSP_ERROR;
	}

	va_list	marker;

	__try
	{
		EnterCriticalSection(&m_cs);

		if((retCode=SQLAllocStmt(hDbc, &hStmt)) == SQL_INVALID_HANDLE)
		{
			errMsg = "Fail to SQLAllocStmt().!!!";
			return RSP_ERROR;
		}

		sprintf(q, "insert into %s (", tName);
		count = cnt;
		va_start(marker, cnt);

		while(true)
		{
			fieldName = va_arg(marker, char*);
			strcat(q, fieldName);
			colType = va_arg(marker, int);
			dataPoint = va_arg(marker, void*);
			lpLen[columnNum-1] = va_arg(marker, long);

			dbBindParameter(hStmt, columnNum, SQL_PARAM_INPUT, colType, dataPoint, &lpLen[columnNum-1], dbType);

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
				bResult = RSP_OK;
			else 
				bResult = RSP_ERROR;

		}
		else bResult = RSP_ERROR;
	}
	__finally
	{
		dbGetErrorCode(hStmt);
		SQLFreeStmt( hStmt, SQL_DROP );
		LeaveCriticalSection(&m_cs);
	}
	return bResult;
}

// Record Update (RSP_OK, RSP_ERROR)
BYTE COdbcObject::dbRecordUpdate(LPCSTR tName, int cnt, LPCSTR strWhere, ...)
{
	BOOL	bResult = FALSE;
	HSTMT   hStmt = NULL;
	RETCODE	retCode;
	char	q[4096];
	char	*fieldName;
	int		colType;
	void	*dataPoint;
	long	lpLen[512];
	int		columnNum = 1;
	int		count;

	if(cnt > 512)
	{
		errMsg = "Too many parameter.!!!";
		return RSP_ERROR;
	}

	va_list	marker;
	__try
	{
		EnterCriticalSection(&m_cs);

		if((retCode=SQLAllocStmt(hDbc, &hStmt)) == SQL_INVALID_HANDLE)
		{
			errMsg = "Fail to SQLAllocStmt().!!!";
			return RSP_ERROR;
		}

		sprintf(q, "update %s set ", tName);

		count = cnt;
		va_start(marker, strWhere);

		while(true)
		{
			fieldName = va_arg(marker, char*);
			strcat(q, fieldName);
			colType = va_arg(marker, int);
			dataPoint = va_arg(marker, void*);
			lpLen[columnNum-1] = va_arg(marker, long);
			dbBindParameter(hStmt, columnNum, SQL_PARAM_INPUT, colType, dataPoint, &lpLen[columnNum-1], dbType);
			columnNum++;
			strcat(q, "=? ");
			if(columnNum > count) break; // end

			strcat(q, ","); // Insert Separate
		}

		va_end(marker);

		strcat(q, strWhere);

		retCode = SQLPrepare(hStmt, (UCHAR*)q, SQL_NTS);
		if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			retCode = SQLExecute(hStmt);
			if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
				bResult = RSP_OK;
			else 
				bResult = RSP_ERROR;
		}
		else bResult = RSP_ERROR;
	}
	__finally
	{
		dbGetErrorCode(hStmt);
		SQLFreeStmt( hStmt, SQL_DROP );
		LeaveCriticalSection(&m_cs);
	}
	return bResult;
}

// DB Record Delete(RSP_OK, RSP_ERROR)
BYTE COdbcObject::DBRecordDelete(LPCSTR tName, LPCSTR strWhere)
{
	HSTMT   hStmt = NULL;
	RETCODE retCode;
	BYTE	bResult;
	char	q[4096];

	sprintf(q, "delete from %s ", tName);
	strcat(q, strWhere);

	__try
	{
		EnterCriticalSection(&m_cs);

		if((retCode=SQLAllocStmt(hDbc, &hStmt)) == SQL_INVALID_HANDLE)
		{
			errMsg = "Fail to SQLAllocStmt().!!!";
			return RSP_ERROR;
		}

		retCode = SQLPrepare(hStmt, (UCHAR*)q, SQL_NTS);

		if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
		{
			retCode = SQLExecute( hStmt );
			if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
			{
				SQLTransact(SQL_NULL_HENV, hDbc, SQL_COMMIT);
				bResult = RSP_OK;
			}
			else
			{
				SQLTransact(SQL_NULL_HENV, hDbc, SQL_ROLLBACK);
				bResult = RSP_ERROR; 
			}
		}
		else bResult = RSP_ERROR;
	}
	__finally
	{
		dbGetErrorCode(hStmt);
		SQLFreeStmt( hStmt, SQL_DROP );
		LeaveCriticalSection(&m_cs);
	}
	return bResult;
}

// DB Execute Sql Query(RSP_OK, RSP_ERROR)
BYTE COdbcObject::dbExecuteQuery(LPCSTR strQuery)
{
	BYTE	bResult;
	HSTMT   hStmt = NULL;
	RETCODE retCode;

	__try
	{
		EnterCriticalSection(&m_cs);
		if((retCode=SQLAllocStmt(hDbc, &hStmt)) == SQL_INVALID_HANDLE)
		{
			return 0;
		}

		retCode = SQLExecDirect( hStmt, (SQLCHAR*)strQuery, SQL_NTS );
		if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
		{
			SQLTransact(SQL_NULL_HENV, hDbc, SQL_COMMIT);
			bResult = RSP_OK;
		}
		else
		{
			SQLTransact(SQL_NULL_HENV, hDbc, SQL_ROLLBACK);
			bResult = RSP_ERROR; 
		}

	}
	__finally
	{
		dbGetErrorCode(hStmt);
		SQLFreeStmt( hStmt, SQL_DROP );
		LeaveCriticalSection(&m_cs);
	}
	return bResult;
}

// Transact 관련 테스트 필요함
BYTE COdbcObject::dbSetTransactMode(long mode)
{
	BYTE	bResult;
	RETCODE retCode;
	__try
	{
		EnterCriticalSection(&m_cs);

		if(mode == 0) retCode = SQLSetConnectAttr(hDbc, SQL_ATTR_AUTOCOMMIT, (void*)SQL_AUTOCOMMIT_OFF, 0);
		else retCode = SQLSetConnectAttr(hDbc, SQL_ATTR_AUTOCOMMIT, (void*)SQL_AUTOCOMMIT_ON, 0);

		if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
		{
			bResult = RSP_OK;
		}
		else
		{
			bResult = RSP_ERROR; 
		}
	}
	__finally
	{
		LeaveCriticalSection(&m_cs);
	}
	return bResult;
}

// Transact 관련 테스트 필요함
BYTE COdbcObject::dbExecuteTransact(long endTran)
{
	BYTE	bResult;
	RETCODE retCode;
	__try
	{
		EnterCriticalSection(&m_cs);

		if(endTran == 0) retCode = SQLEndTran(SQL_HANDLE_DBC, hDbc, SQL_COMMIT);
		else retCode = SQLEndTran(SQL_HANDLE_DBC, hDbc, SQL_ROLLBACK);

		if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
		{
			bResult = RSP_OK;
		}
		else
		{
			bResult = RSP_ERROR; 
		}
	}
	__finally
	{
		LeaveCriticalSection(&m_cs);
	}
	return bResult;
}

BYTE COdbcObject::dbCallProcedure(LPCSTR procName, int cnt, ...)
{
	BYTE	bResult;
	HSTMT   hStmt = NULL;
	RETCODE	retCode;
	char	q[4096];
	int		ioType;
	int		colType;
	void	*dataPoint;
	int		columnNum = 1;
	int		count;
	long	lpLen[512];

	if(cnt > 512)
	{
		errMsg = "Too many parameter.!!!";
		return RSP_ERROR;
	}

	va_list	marker;

	__try
	{
		EnterCriticalSection(&m_cs);

		if((retCode=SQLAllocStmt(hDbc, &hStmt)) == SQL_INVALID_HANDLE)
		{
			errMsg = "Fail to SQLAllocStmt().!!!";
			return RSP_ERROR;
		}

		sprintf(q, "{ call %s (", procName);
		count = cnt;
		va_start(marker, cnt);

		while(true)
		{
			strcat(q, "? "); // Insert Separate
			ioType = va_arg(marker, int);
			colType = va_arg(marker, int);
			dataPoint = va_arg(marker, void*);
			lpLen[columnNum-1] = va_arg(marker, long);

			dbBindParameter(hStmt, columnNum, ioType, colType, dataPoint, &lpLen[columnNum-1], dbType);

			columnNum++;
			if(columnNum > count) break; // end
			strcat(q, ", "); // Insert Separate
		}
		va_end(marker);

		strcat(q, ") }");

		retCode = SQLPrepare(hStmt, (UCHAR*)q, SQL_NTS);
		if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
		{
			retCode = SQLExecute(hStmt);
			if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
				bResult = RSP_OK;
			else 
				bResult = RSP_ERROR;

		}
		else bResult = RSP_ERROR;
	}
	__finally
	{
		dbGetErrorCode(hStmt);
		SQLFreeStmt( hStmt, SQL_DROP );
		LeaveCriticalSection(&m_cs);
	}
	return bResult;
}

BYTE COdbcObject::dbCallProcedure_sds(char* pProcedureName, char* pKeyValue, char* pEmployeeName, char* pEmployeeNo, char* pDepartmentName)
{
	BYTE	bResult;
	HSTMT   hStmt = NULL;
	RETCODE	retCode;
	char	q[4096];
	long	len1, len2, len3;

	__try
	{
		EnterCriticalSection(&m_cs);

		if((retCode=SQLAllocStmt(hDbc, &hStmt)) == SQL_INVALID_HANDLE)
		{
			errMsg = "Fail to SQLAllocStmt().!!!";
			message_output("프로시져 콜 Stmt 에러");
			return RSP_ERROR;
		}

		sprintf(q, "{ call %s ( '%s' ) }", pProcedureName, pKeyValue);

		retCode = SQLExecDirect(hStmt, (UCHAR*)q, SQL_NTS);
		if( retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO )
		{
#ifdef _DEBUG
			message_output("프로시져 콜 Exec 성공");
#endif
			retCode = SQLFetch( hStmt );
			if(retCode == SQL_SUCCESS || retCode == SQL_SUCCESS_WITH_INFO)
			{
				SQLGetData( hStmt, 1, SQL_C_CHAR, pEmployeeName, 50, &len1);
				SQLGetData( hStmt, 2, SQL_C_CHAR, pEmployeeNo, 20, &len2);
				SQLGetData( hStmt, 3, SQL_C_CHAR, pDepartmentName, 50, &len3);
			 
#ifdef _DEBUG
				char szMsg[1024];
				sprintf(szMsg, "프로시져콜 결과 %s(%d), %s(%d), %s(%d)", pEmployeeName, len1, pEmployeeNo, len2, pDepartmentName, len3); message_output(szMsg);
#endif
				retCode = RSP_OK;
			}
			else if(retCode == SQL_NO_DATA)
			{
#ifdef _DEBUG
				message_output("프로시져 콜 No Data");
#endif
				retCode = RSP_NODATA;
			}

		}
		else 
		{
			message_output("프로시져 Exec 실패");
			bResult = RSP_ERROR;
		}
	}

	__finally
	{
		dbGetErrorCode(hStmt);
		SQLFreeStmt( hStmt, SQL_DROP );
		LeaveCriticalSection(&m_cs);
	}
	return bResult;
}

int COdbcObject::dbGetErrorCode(HSTMT hStmt)
{
	if(hEnv == NULL || hDbc == NULL)
	{
		dbError = 2;
		return dbError;
	}

	char  pszError[1024]; memset(pszError, 0, sizeof pszError);
	UCHAR szState[6]; memset(szState, 0, sizeof szState);
	LONG  lNativeError;
	SHORT nMsgLen, nMaxLen = 1024;

	SQLError(hEnv, hDbc, hStmt, &szState[0], &lNativeError, (UCHAR FAR*)pszError, nMaxLen, &nMsgLen);

	TCHAR szClass[3]; memset(szClass, 0, sizeof szClass);
	TCHAR szSubClass[4]; memset(szSubClass, 0, sizeof szSubClass);
	memcpy(szClass, szState, 2);
	memcpy(szSubClass, &szState[2], 3);

	if(!strcmp(szClass, "08"))
		dbError = 2; // DBERR_CONNECT
	else if(!strcmp(szClass, "23") && !strcmp(szSubClass, "000"))
		dbError = 3; // DBERR_EXISTS
	else if(!strcmp(szClass, "28"))
		dbError = 4; // DBERR_INVACCESS;
	else if(!strcmp(szClass, "S1"))
	{
		if(!strcmp(szSubClass, "001"))
			dbError = 5; // DBERR_NOMEMORY
		else if(!strcmp(szSubClass, "T00"))
			dbError = 6; // // DBERR_TIMEOUT
		else  if(!strcmp(szSubClass, "000"))
			dbError = 2; // DBERR_NETWORK
		else
			dbError = 1; // DBERR_GENERAL
	}
	else if(!strcmp(szClass, "IM"))
	{
		if(!strcmp(szSubClass, "001"))
			dbError = 7; // DBERR_DRVFUNCTION
		else
			dbError = 8; // DBERR_DRVFAIL
	}
	else if(!strcmp(szClass, "01"))
		dbError = 1; // DBERR_GENERAL
	else if(!strcmp(szClass, "00"))
		dbError = 0; // DBERR_NONE
	else 
		dbError = 2;

	if(nMsgLen == 0) dbError = 0;

	return dbError;
}


#ifndef ODBCFUNC_H_HEADER
#define ODBCFUNC_H_HEADER

#include <odbcinst.h>
#include "Predefine.h"

class COdbcObject
{
public:
	COdbcObject();
	virtual ~COdbcObject();

	CRITICAL_SECTION	m_cs;

	HENV	hEnv;
	HDBC	hDbc;
	long	regState;	// ODBC 등록상태 ==> 0:미확인(확인필요), 1:등록확인(Entry에 있음), 2:미등록확인(Entry에 없음) * 최초 1회만 체크함
	bool	fStateDB;	// F:비정상==>재접속필요, T:정상
	int		dbType, dbError;
	CString	errMsg;

	BYTE GetOdbcEntry(LPCSTR pDSN);
	BYTE SetOdbcEntryForMDB(LPCSTR pDSN, LPCSTR pPath, LPCSTR pFile);
	BYTE dbConnect(LPCSTR odbcName, LPCSTR odbcId, LPCSTR odbcPwd);
	// Transact 관련 테스트 필요함
	BYTE dbSetTransactMode(long mode);
	BYTE dbExecuteTransact(long endTran);

	void dbDisConnect();
	// Record Read (RSP_OK, RSP_NODATA, RSP_ERROR)
	BYTE dbRecordRead(LPCSTR tName, int cnt, LPCSTR strWhere, ...);
	// Record Insert (RSP_OK, RSP_ERROR)
	BYTE dbRecordWrite(LPCSTR tName, int cnt, ...);
	// Record Update (RSP_OK, RSP_ERROR)
	BYTE dbRecordUpdate(LPCSTR tName, int cnt, LPCSTR strWhere, ...);
	// DB Record Delete(RSP_OK, RSP_ERROR)
	BYTE DBRecordDelete(LPCSTR tName, LPCSTR strWhere);
	// DB Execute Sql Query(RSP_OK, RSP_ERROR)
	BYTE dbExecuteQuery(LPCSTR strQuery);
	// Call Procedure (RSP_OK, RSP_ERROR)
	BYTE dbCallProcedure(LPCSTR procName, int cnt, ...);
	
	BYTE dbCallProcedure_sds(char* pProcedureName, char* pKeyValue, char* EmployeeName, char* EmployeeNo, char* DepartmentName);

	int dbGetErrorCode(HSTMT hStmt);

private:

};
#endif
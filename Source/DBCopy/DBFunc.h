/////////////////////////////////////////////////////////////////////////
// DBFunc.h
// ODBC Connection
// ODBC DATA TYPE
#include <sqlext.h>
#include <odbcinst.h>

#define TM_COUNT  1
#define TM_SUBCOUNT	2
#define WM_THREAD_REQUEST  WM_USER+1

bool DBConnect();
bool DBConnect_UNIS();
void DBDisConnect_Source();
void DBDisConnect_Dest();
bool DBReconnection();
bool DBReconnection_UNIS();
bool DBGetOdbcDataSource(void);
bool DBGetOdbcDataSource_UNIS(void);
int  DBGetErrorCode(HSTMT hStmt);

bool DBExecuteSql(LPTSTR sqlQuery);
int  DBGetDataWithByteBinding(char *query, BYTE *buff, int buffSize);

BYTE DBRecordGetWithIdFromCurUnis(char *tName, int id, int pr1, ...);
BYTE DBRecordGetWithDataFromCurUnis(char *tName, int id, int pr1, LPCSTR wq, ...);

 BYTE DBRecordInsertWithData(char *tName, int pr1, ...);


BYTE DBRecordUpdateWithId(char *tName, char *id, int pr1, ...);
BYTE DBOneRecordGet(char *tName, char *wherequery, int pr1, ...);
BYTE DBRecordDeleteWithField(LPTSTR table, LPTSTR field, char *id);
BYTE DBRecordUpdateWithData(char *tName, char *where, int pr1, ...);


struct COPYINFO
{
	long id;
	long nCount;
	long fCount;
	bool bFlag; 
};


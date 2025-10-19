/////////////////////////////////////////////////////////////////////////
// DBFunc.h
// ODBC Connection
// ODBC DATA TYPE
#include <sqlext.h>
#include <odbcinst.h>

bool DBConnect();
bool DBConnect_UNIS();
void DBDisConnect();
void DBDisConnect_UNIS();
bool DBReconnection();
bool DBReconnection_UNIS();
bool DBGetOdbcDataSource(void);
bool DBGetOdbcDataSource_UNIS(void);
int  DBGetErrorCode(HSTMT hStmt);

bool DBExecuteSql(LPTSTR sqlQuery);
int  DBGetDataWithByteBinding(char *query, BYTE *buff, int buffSize);

BYTE DBRecordGetWithId(char *tName, int id, int pr1, ...);
BYTE DBRecordInsertWithData(char *tName, int pr1, ...);
BYTE DBRecordUpdateWithId(char *tName, char *id, int pr1, ...);
BYTE DBOneRecordGet(char *tName, char *wherequery, int pr1, ...);
BYTE DBRecordDeleteWithField(LPTSTR table, LPTSTR field, char *id);





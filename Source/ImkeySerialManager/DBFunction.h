#ifndef DBFUNC_H_HEADER
#define DBFUNC_H_HEADER

// Main Database
BOOL DBCheckOdbcEntry_Main();
BOOL CheckDatabaseConnection_Main();
BOOL DBConnect_Main();
void DBDisconnect_Main();
BOOL DBReconnect_Main();


BOOL DBConnect_Export(long nIndex);
void DBDisconnect_Export(long nIndex);
BOOL DBReconnect_Export(long nIndex);
BOOL CheckDatabaseConnection_Export(long nIndex);
BOOL DBCheckOdbcEntry_Export(long nIndex);

#endif //
#ifndef DBFUNC_H_HEADER
#define DBFUNC_H_HEADER

// Main Database
BOOL DBCheckOdbcEntry_Main();
BOOL CheckDatabaseConnection_Main();
BOOL DBConnect_Main();
void DBDisconnect_Main();
BOOL DBReconnect_Main();

BOOL DBCheckOdbcEntry_Sub();
BOOL CheckDatabaseConnection_Sub();
BOOL DBConnect_Sub();
void DBDisconnect_Sub();
BOOL DBReconnect_Sub();


#endif //
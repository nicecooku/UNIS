#ifndef DBFUNC_H_HEADER
#define DBFUNC_H_HEADER

#define SYNCH_ERR_NONE			0
#define SYNCH_ERR_USERID		1
#define SYNCH_ERR_UNIQUE		2
#define SYNCH_ERR_CARDNUM		3


void DBChangeDatabaseLayout();

// Main Database
BOOL DBCheckOdbcEntry_Main();
BOOL DBConnect_Main();
void DBDisconnect_Main();
BOOL DBReconnect_Main();

BOOL DBCheckOdbcEntry_Temp();
BOOL DBConnect_Temp();
void DBDisconnect_Temp();
BOOL DBReconnect_Temp();

BOOL DBCheckOdbcEntry_Enter();
BOOL DBConnect_Enter();
void DBDisconnect_Enter();
BOOL DBReconnect_Enter();

BOOL DBCheckOdbcEntry_Trans();
BOOL DBConnect_Trans();
void DBDisconnect_Trans();
BOOL DBReconnect_Trans();

//2015-12-10	È²´öÇÏ
BOOL CheckDatabaseConnection_Worker();
BOOL DBCheckOdbcEntry_Worker();
BOOL DBConnect_Worker();
void DBDisconnect_Worker();
BOOL DBReconnect_Worker();

BOOL CheckDatabaseConnection_Main();
BOOL CheckDatabaseConnection_Temp();
BOOL CheckDatabaseConnection_Enter();
BOOL CheckDatabaseConnection_Trans();
BOOL CheckDatabaseConnection_Alias();

BOOL DBCheckOdbcEntry_Log();
BOOL CheckDatabaseConnection_Log();
BOOL DBConnect_Log();
void DBDisconnect_Log();
BOOL DBReconnect_Log();
BOOL DBCheckOdbcEntry_Cmd();
BOOL CheckDatabaseConnection_Cmd();
BOOL DBConnect_Cmd();
void DBDisconnect_Cmd();
BOOL DBReconnect_Cmd();
BOOL DBCheckOdbcEntry_Synch();
BOOL CheckDatabaseConnection_Synch();
BOOL DBConnect_Synch();
void DBDisconnect_Synch();
BOOL DBReconnect_Synch();

// Alias Database
BOOL DBConnect_Alias();
void DBDisconnect_Alias();
BOOL DBReconnect_Alias();

// Export Database
BOOL DBConnect_Export(long nIndex);
void DBDisconnect_Export(long nIndex);
BOOL DBReconnect_Export(long nIndex);

BOOL CheckDatabaseConnection_Export(long nIndex);
BOOL CheckDatabaseConnection_Procedure(long nIndex);
BOOL DBCheckOdbcEntry_Export(long nIndex);

bool DBSaveTerminalStatus(long tid, long newStatus);

bool DBInsertConnectSystem();
bool DBDeleteConnectSystem();

bool InsertSynchInfo(long jobClass, long jobProc, long uid, LPCSTR name, LPCSTR unique, LPCSTR cardnum, LPCSTR updt, long result, LPCSTR remark);
#endif
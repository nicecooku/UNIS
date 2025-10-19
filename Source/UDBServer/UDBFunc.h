
#include "ClientSocket.h"

////////////////////////////////////////////////////////////////////////////////////
//  Database Function
long odbcGetSource(CClientSocket *pSock);
long odbcSetEntry(CClientSocket *pSock);
long udbConnectOption(CClientSocket *pSock);
long udbConnect(CClientSocket *pSock);
long udbDisconnect(CClientSocket *pSock);
long udbRecordRead(CClientSocket *pSock);
long udbRecordWrite(CClientSocket *pSock);
long udbFetchRead(CClientSocket *pSock);
long udbFetchGet(CClientSocket *pSock);
long udbFetchWrite(CClientSocket *pSock);
long udbFetchPut(CClientSocket *pSock);
long udbFetchEnd(CClientSocket *pSock);
long udbRecordUpdate(CClientSocket *pSock);
long udbSetTransactMode(CClientSocket *pSock);
long udbGetRecordCount(CClientSocket *pSock);
long udbGetFieldLength(CClientSocket *pSock);
long udbExecuteQuery(CClientSocket *pSock);
long udbExecuteTransact(CClientSocket *pSock);
long udbBackupDatabase(CClientSocket *pSock);
long udbFetchBindCol(CClientSocket *pSock);
long udbGetMDBPath(CClientSocket *pSock);
long udbTestFunc(CClientSocket *pSock);
long udbCallProcDirect(CClientSocket *pSock);
long udbCallProcBinding(CClientSocket *pSock);

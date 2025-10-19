#include "StdAfx.h"
#include "DBFunction.h"
#include "CmdProcess.h"
#include "Util.h"
#include "Predefine.h"



BOOL DBCheckOdbcEntry_Main()
{
	BYTE retVal;

	retVal = theApp.udbMain.svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
	if(retVal != RSP_OK)
	{
		message_output("[UNIS_Main] Fail to connect UDB Server.!!!!");
		return FALSE;
	}
	
	retVal = theApp.udbMain.dbGetSource(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
	if(retVal != RSP_OK) // ODBC 미등록시 엔트리 추가(기본 MDB에 한하여
	{
		//retVal = theApp.udbMain.dbSetEntry(theApp.dbMainInfo.OdbcName, DB_ACCESS, "", "unis.mdb");
		//if(retVal != RSP_OK)
		{
			message_output("[UNIS_Main] Fail to set ODBC Entry.!!!!");
		}
	}

	theApp.udbMain.svrDisconnect();

	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL CheckDatabaseConnection_Main()
{
	if(!theApp.udbMain.fConnSvr) return FALSE;
	if(!theApp.udbMain.fStateDB) return FALSE;

	BYTE retVal = theApp.udbMain.dbExecuteQuery("select L_Status from tStatusCheck");
	if(retVal == RSP_OK) return TRUE;
	else
	{
		theApp.udbMain.fStateDB = false; // 장애상태
		message_output(theApp.udbMain.ErrorString("[UNIS_Main] Check Database is Error.!!!"));
		return FALSE;
	}
}

BOOL DBConnect_Main()
{
	CString strOut;

	if(theApp.udbMain.regState == 0) // 미확인시 처음 한번은 확인함
	{
		if(DBCheckOdbcEntry_Main() == FALSE) return FALSE;
	}

	BOOL	bResult = TRUE;
	DWORD	retVal;

	if(theApp.m_bDebugMessage) message_output("[UNIS_Main] DBConnect Try...");
	// Create database object
	retVal = theApp.udbMain.svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
	if(RSP_OK == retVal)
	{
		retVal = theApp.udbMain.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
		if(RSP_OK == retVal)
		{
			message_output("[UNIS_Main] DBConnect Ok");
		}
		else
		{
			bResult = FALSE;
			strOut.Format("[UNIS_Main] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
			message_output(strOut);
		}
	}
	else
	{
		bResult = FALSE;
		strOut.Format("[UNIS_Main] svrConnect Failed(IP:%s, Port:%d)", theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
		message_output(strOut);
	}

	if(bResult == FALSE)
	{
		DBDisconnect_Main(); // 모든 DB 연결 해제
		if(theApp.m_bDebugMessage) message_output("[UNIS_Main] DBConnect Fail...");
	}
	
	return bResult;
}

void DBDisconnect_Main()
{
	theApp.udbMain.dbDisconnect();
	theApp.udbMain.svrDisconnect();
	if(theApp.m_bDebugMessage) message_output("[UNIS_Main] DBDisConnect....");
}

BOOL DBReconnect_Main()
{
	DBDisconnect_Main();

	message_output("[UNIS_Main] Reconnecting...");
	BOOL retVal = DBConnect_Main();
	return retVal;
}

BOOL DBCheckOdbcEntry_Sub()
{
	BYTE retVal;

	retVal = theApp.udbSub.svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
	if (retVal != RSP_OK)
	{
		message_output("[UNIS_Sub] Fail to connect UDB Server.!!!!");
		return FALSE;
	}

	retVal = theApp.udbSub.dbGetSource(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
	if (retVal != RSP_OK) // ODBC 미등록시 엔트리 추가(기본 MDB에 한하여
	{
		//retVal = theApp.udbMain.dbSetEntry(theApp.dbMainInfo.OdbcName, DB_ACCESS, "", "unis.mdb");
		//if(retVal != RSP_OK)
		{
			message_output("[UNIS_Sub] Fail to set ODBC Entry.!!!!");
		}
	}

	theApp.udbSub.svrDisconnect();

	if (retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL CheckDatabaseConnection_Sub()
{
	if (!theApp.udbSub.fConnSvr) return FALSE;
	if (!theApp.udbSub.fStateDB) return FALSE;

	BYTE retVal = theApp.udbSub.dbExecuteQuery("select L_Status from tStatusCheck");
	if (retVal == RSP_OK) return TRUE;
	else
	{
		theApp.udbSub.fStateDB = false; // 장애상태
		message_output(theApp.udbSub.ErrorString("[UNIS_Sub] Check Database is Error.!!!"));
		return FALSE;
	}
}

BOOL DBConnect_Sub()
{
	CString strOut;

	if (theApp.udbSub.regState == 0) // 미확인시 처음 한번은 확인함
	{
		if (DBCheckOdbcEntry_Sub() == FALSE) return FALSE;
	}

	BOOL	bResult = TRUE;
	DWORD	retVal;

	if (theApp.m_bDebugMessage) message_output("[UNIS_Sub] DBConnect Try...");
	// Create database object
	retVal = theApp.udbSub.svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
	if (RSP_OK == retVal)
	{
		retVal = theApp.udbSub.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
		if (RSP_OK == retVal)
		{
			message_output("[UNIS_Sub] DBConnect Ok");
		}
		else
		{
			bResult = FALSE;
			strOut.Format("[UNIS_Sub] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
			message_output(strOut);
		}
	}
	else
	{
		bResult = FALSE;
		strOut.Format("[UNIS_Sub] svrConnect Failed(IP:%s, Port:%d)", theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
		message_output(strOut);
	}

	if (bResult == FALSE)
	{
		DBDisconnect_Sub(); // 모든 DB 연결 해제
		if (theApp.m_bDebugMessage) message_output("[UNIS_Sub] DBConnect Fail...");
	}

	return bResult;
}

void DBDisconnect_Sub()
{
	theApp.udbSub.dbDisconnect();
	theApp.udbSub.svrDisconnect();
	if (theApp.m_bDebugMessage) message_output("[UNIS_Sub] DBDisConnect....");
}

BOOL DBReconnect_Sub()
{
	DBDisconnect_Sub();

	message_output("[UNIS_Sub] Reconnecting...");
	BOOL retVal = DBConnect_Sub();
	return retVal;
}
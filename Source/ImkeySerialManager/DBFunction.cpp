#include "StdAfx.h"
#include "DBFunction.h"
#include "ImkeySerialManager.h"
#include "Util.h"
#include "Predefine.h"



BOOL DBCheckOdbcEntry_Main()
{
	BYTE retVal;

	retVal = theApp.udbMain.svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
	if(retVal != RSP_OK)
	{
		message_output("[BARCODE_MAIN] Fail to connect UDB Server.!!!!");
		return FALSE;
	}
	
	retVal = theApp.udbMain.dbGetSource(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
	if(retVal != RSP_OK) // ODBC 미등록시 엔트리 추가(기본 MDB에 한하여
	{
		message_output("[BARCODE_MAIN] Fail to dbGetSource.!!!!");
	}

	theApp.udbMain.svrDisconnect();

	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}

BOOL CheckDatabaseConnection_Main()
{
	if(!theApp.udbMain.fConnSvr) return FALSE;
	if(!theApp.udbMain.fStateDB) return FALSE;

	BYTE retVal = theApp.udbMain.dbExecuteQuery("select C_Version from FileVersion");
	if(retVal == RSP_OK) return TRUE;
	else
	{
		theApp.udbMain.fStateDB = false; // 장애상태
		message_output(theApp.udbMain.ErrorString("[BARCODE_MAIN] Check Database is Error.!!!"));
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


	// Create database object
	retVal = theApp.udbMain.svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
	if(RSP_OK == retVal)
	{
		retVal = theApp.udbMain.dbConnect(theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
		if(RSP_OK == retVal)
		{
			message_output("[BARCODE_MAIN] DBConnect Ok");
		}
		else
		{
			bResult = FALSE;
			strOut.Format("[BARCODE_MAIN] dbConnect Failed(DSN:%s,ID:%s,PWD:%s)", theApp.dbMainInfo.OdbcName, theApp.dbMainInfo.LogonID, theApp.dbMainInfo.LogonPW);
			message_output(strOut);
		}
	}
	else
	{
		bResult = FALSE;
		strOut.Format("[BARCODE_MAIN] svrConnect Failed(IP:%s, Port:%d)", theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
		message_output(strOut);
	}

	if(bResult == FALSE)
	{
		DBDisconnect_Main(); // 모든 DB 연결 해제
	}
	
	return bResult;
}

void DBDisconnect_Main()
{
	theApp.udbMain.dbDisconnect();
	theApp.udbMain.svrDisconnect();
}

BOOL DBReconnect_Main()
{
	DBDisconnect_Main();

	message_output("[BARCODE_MAIN] Reconnecting...");
	BOOL retVal = DBConnect_Main();
	return retVal;
}


BOOL DBConnect_Export(long nIndex)
{
	CString strOut;

	if(theApp.m_ExportDbInfo.udb[nIndex].regState == 0)
	{
		if(!DBCheckOdbcEntry_Export(nIndex)) return FALSE;
	}

	DWORD ret = 0;

	message_output("DBConnect_Export(Try)", nIndex);

	ret = theApp.m_ExportDbInfo.udb[nIndex].svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
	if(RSP_OK == ret)
	{ 
		if(strcmp(strupr(theApp.m_ExportDbInfo.info[nIndex].SiteName),"S1")==0) //SAMSUNG_SDS S1 Procedure database Connection
		{		

		}
		else
		{	
			ret = theApp.m_ExportDbInfo.udb[nIndex].dbConnectOption(1);
			ret = theApp.m_ExportDbInfo.udb[nIndex].dbConnect(theApp.m_ExportDbInfo.info[nIndex].OdbcName, theApp.m_ExportDbInfo.info[nIndex].LogonID, theApp.m_ExportDbInfo.info[nIndex].LogonPW);
			if(RSP_OK == ret)
			{
				return TRUE;
			}
		}
	}
	strOut.Format("DBConnect_Export[%d]-Conn FAIL : %s", nIndex, theApp.m_ExportDbInfo.info[nIndex].SiteName); message_output(strOut);
	theApp.m_ExportDbInfo.udb[nIndex].dbDisconnect();
	theApp.m_ExportDbInfo.udb[nIndex].svrDisconnect();
	return FALSE;
}

void DBDisconnect_Export(long nIndex)
{
	CString strOut;

	theApp.m_ExportDbInfo.udb[nIndex].dbDisconnect();
	theApp.m_ExportDbInfo.udb[nIndex].svrDisconnect();

	strOut.Format("DBDisConnect_Export[%d] : %s", nIndex, theApp.m_ExportDbInfo.info[nIndex].SiteName); 
	message_output(strOut);
}

BOOL DBReconnect_Export(long nIndex)
{
	CString strOut;

	//strOut.Format("DBReConnect_Export[%d]-try : %s", nIndex, theApp.m_ExportDbInfo.Info[nIndex].SiteName); message_output(strOut);
	BOOL ret = FALSE;
	DBDisconnect_Export(nIndex);
	ret = DBConnect_Export(nIndex);
	return ret;
}

BOOL CheckDatabaseConnection_Export(long nIndex)
{
	if(!theApp.m_ExportDbInfo.udb[nIndex].fConnSvr) return FALSE;
	if(!theApp.m_ExportDbInfo.udb[nIndex].fStateDB) return FALSE;

	CString strQ;
	if(strlen(theApp.m_ExportDbInfo.info[nIndex].QueryForCheck) > 0)
	{
		strQ = theApp.m_ExportDbInfo.info[nIndex].QueryForCheck;
	}
	else
	{
		if(theApp.m_ExportDbInfo.udb[nIndex].dbType == DB_ACCESS)
		{
			strQ = "Select 1";
		}
		else if(theApp.m_ExportDbInfo.udb[nIndex].dbType == DB_MSSQL)
		{
			strQ = "Select 1";
		}
		else if(theApp.m_ExportDbInfo.udb[nIndex].dbType == DB_ORACLE)
		{
			strQ = "Select 1 from dual";
		}
		else // 체크 불가
		{
			theApp.m_ExportDbInfo.udb[nIndex].fStateDB = true; // 상태확인
		}
	}
	BOOL bRet = TRUE;
	if(strQ.GetLength() > 0)
	{
		BYTE retVal = theApp.m_ExportDbInfo.udb[nIndex].dbExecuteQuery(strQ);
		if(retVal == RSP_OK)
		{
			theApp.m_ExportDbInfo.udb[nIndex].fStateDB = true; // 상태확인
			bRet = TRUE;
		}
		else
		{
			theApp.m_ExportDbInfo.udb[nIndex].fStateDB = false; // 장애확인
			message_output("<<<<<<<<<<<   Export DB Connect Fail   >>>>>>>>>>>>");
			bRet = FALSE;
		}
	}
	else // Check 불가
	{
		bRet = TRUE;
	}

	return bRet;
}

BOOL DBCheckOdbcEntry_Export(long nIndex)
{
	BYTE retVal;

	retVal = theApp.m_ExportDbInfo.udb[nIndex].svrConnect(theApp.m_szUDBServerIP, atoi(theApp.m_UDBServerPort));
	if(retVal == RSP_OK)
	{
		retVal = theApp.m_ExportDbInfo.udb[nIndex].dbGetSource(theApp.m_ExportDbInfo.info[nIndex].OdbcName, theApp.m_ExportDbInfo.info[nIndex].LogonID, theApp.m_ExportDbInfo.info[nIndex].LogonPW);
	}
	else
	{
		message_output("[UNIS_Export] Fail to connect UDB Server.!!!!", nIndex);
	}
	theApp.m_ExportDbInfo.udb[nIndex].svrDisconnect();
	if(retVal == RSP_OK) return TRUE;
	else return FALSE;
}
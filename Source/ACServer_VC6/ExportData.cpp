#include "stdafx.h"
#include "ExportData.h"
#include "Util.h"
#include "ACServer.h"

#include <sqlext.h>

extern CPtrList			g_ExportList;		// 인증기록 가져오기에 대한 list

void ExportDataFromList(void)
{
	CString strOut;

	if(g_ExportList.GetCount() > 0)
	{
		CString m_strMsg;
		POSITION	pos = NULL, npos = NULL; 
		strOut.Format("Remained export list count : %d", g_ExportList.GetCount()); message_output(strOut);

		for(pos = g_ExportList.GetHeadPosition(); pos != NULL && !g_ExportList.IsEmpty();)
		{
			EXPORT_DATA* pData = (EXPORT_DATA*)g_ExportList.GetAt(pos);
			if(pData)
			{
				BOOL bResult = FALSE;
				if(strcmp(pData->SiteName, "LgFashion") == 0)
				{
					bResult = ExportDataFromList_LgFashion(&pData->Data.LgFasion);
				}
				// 사이트 추가 시 여기에 추가.
				//else if(..)

				if(bResult == TRUE)
				{
					// 정상 처리 후 List에서 삭제
					strOut.Format("Insert OK from export list[%s]", pData->SiteName); message_output(strOut);
					npos = pos;
					g_ExportList.GetNext(npos);
					g_ExportList.RemoveAt(pos);
					delete pData;
					pData = NULL;
					pos = npos;
				}
			}

			g_ExportList.GetNext(pos);
		}
	}
}

BOOL ExportData(long TerminalID, BASIC_LOG_DATA* pBasicData)
{
	BOOL bResult = FALSE;
	
	ExportDataFromList(); // 못 보낸 데이터가 있으면 전송한다.

	int nIndex = 0;
	if((nIndex = FindExportDatabaseIndexWithSiteName("LgFashion")) != -1)
	{
		// LgFashion Export
		sprintf(pBasicData->SiteName, "%s", "LgFashion");
		bResult = ExportData_LgFashion(TerminalID, pBasicData);
		if(bResult == FALSE) DBReconnect_Export(nIndex);
	}
	if((nIndex = FindExportDatabaseIndexWithSiteName("VISUALIZE")) != -1)
	{
		if(theApp.udbMain.fStateDB != true) return false;
		if(theApp.dbExportInfo.udb[nIndex].fStateDB != true) return false; // Synch DB 장애 ==> 패스

		bResult = ExportData_Visualize(nIndex, TerminalID, pBasicData);
	}

	return bResult;
}

BOOL ExportData_LgFashion(long TerminalID, BASIC_LOG_DATA* pBasicData)
{
	CString strOut;
	BOOL bResult = FALSE;
	
	LGFASHION_EXPORT_DATA ExportData; memset(&ExportData, 0, sizeof(LGFASHION_EXPORT_DATA));

	char	d_Date[SIZE_DATEONLY+1]={0,};
	char	d_Time[SIZE_TIMEONLY+1]={0,};
	long	d_Zone;
	long    d_InTotalCount = 0, d_OutTotalCount = 0;
	long	d_InCount = 0, d_OutCount = 0;
	char	d_office[SIZE_OFFICE_CODE+1]={0,};			long l_office = 0;
	DWORD   dwLen;
	long	longlen = sizeof(LONG);
	
	char szQuery[1024] = {0,};
	d_InCount = pBasicData->LogData.InCount;
	d_OutCount = pBasicData->LogData.OutCount;

	if(pBasicData->LogData.TimeInfo.hour > 24)
	{
		// 근무 종료시간이 익일인경우 처리
		pBasicData->LogData.TimeInfo.hour = pBasicData->LogData.TimeInfo.hour - 24;
		CTime Today(pBasicData->LogData.TimeInfo.year, pBasicData->LogData.TimeInfo.mon, pBasicData->LogData.TimeInfo.day, 0, 0, 0);
		CTimeSpan TimeSpan(1, 0, 0, 0);
		CTime PreDay;
		PreDay = Today - TimeSpan;
		sprintf(d_Date, "%04d%02d%02d", PreDay.GetYear(), PreDay.GetMonth(), PreDay.GetDay());
		sprintf(d_Time, "%02d%02d%02d", pBasicData->LogData.TimeInfo.hour, pBasicData->LogData.TimeInfo.min, pBasicData->LogData.TimeInfo.sec);
	}
	else
	{
		sprintf(d_Date, "%04d%02d%02d", pBasicData->LogData.TimeInfo.year, pBasicData->LogData.TimeInfo.mon, pBasicData->LogData.TimeInfo.day);
		sprintf(d_Time, "%02d%02d%02d", pBasicData->LogData.TimeInfo.hour, pBasicData->LogData.TimeInfo.min, pBasicData->LogData.TimeInfo.sec);
	}

	ExportData.l_PC10_DATE = sprintf(ExportData.d_PC10_DATE, "%s", d_Date);
	ExportData.l_PC10_TIME = sprintf(ExportData.d_PC10_TIME, "%s", d_Time);
	ExportData.l_PC10_MJCD = sprintf(ExportData.d_PC10_MJCD, "%s", pBasicData->Reserved1); // 사업장 코드
	ExportData.d_PC10_TERM = TerminalID;
	ExportData.d_PC10_ZONE = pBasicData->LogData.Zone;
	ExportData.d_PC10_ICNT = pBasicData->LogData.InCount;
	ExportData.d_PC10_OCNT = pBasicData->LogData.OutCount;
	/*
	CTime SysTime = CTime::GetCurrentTime();
	ExportData.d_PC10_ENDT.year	= (SQLSMALLINT)SysTime.GetYear();
	ExportData.d_PC10_ENDT.month	= (SQLSMALLINT)SysTime.GetMonth();
	ExportData.d_PC10_ENDT.day	= (SQLSMALLINT)SysTime.GetDay();
	ExportData.d_PC10_ENDT.hour	= (SQLSMALLINT)SysTime.GetHour();
	ExportData.d_PC10_ENDT.minute	= (SQLSMALLINT)SysTime.GetMinute();
	ExportData.d_PC10_ENDT.second	= (SQLSMALLINT)SysTime.GetSecond();
	ExportData.d_PC10_ENDT.fraction = 0;
	ExportData.l_PC10_ENDT = sizeof(TIMESTAMP_STRUCT);
	*/
	
	sprintf(szQuery, "where pc10_date = '%s' and pc10_time = '%s' and pc10_term = %d and pc10_zone = %d", d_Date, d_Time, TerminalID, pBasicData->LogData.Zone);

	CUDBClient* udb = FindExportDatabaseObjectWithSiteName("LgFashion");
	if(udb == NULL) return FALSE;

	DWORD dwError = udb->dbRecordRead("TB_PPCNT10", 1, szQuery, "pc10_zone", COL_LONG, &d_Zone, sizeof LONG, &dwLen);
	if(RSP_NODATA == dwError)
	{
		d_Zone = pBasicData->LogData.Zone;

		/*
		dwError = theApp.udb_exp.dbRecordWrite("TB_PPCNT10", 11,
			"PC10_DATE", COL_VCHAR,			ExportData.d_PC10_DATE,	ExportData.l_PC10_DATE,
			"PC10_TIME", COL_VCHAR,			ExportData.d_PC10_TIME,	ExportData.l_PC10_TIME,
			"PC10_MJCD", COL_VCHAR,			ExportData.d_PC10_MJCD,	ExportData.l_PC10_MJCD,
			"PC10_TERM", COL_LONG,			&ExportData.d_PC10_TERM,	longlen,
			"PC10_ZONE", COL_LONG,			&ExportData.d_PC10_ZONE,	longlen,
			"PC10_ICNT", COL_LONG,			&ExportData.d_PC10_ICNT,	longlen,
			"PC10_OCNT", COL_LONG,			&ExportData.d_PC10_OCNT,	longlen,
			"PC10_ENDT", SQL_C_TIMESTAMP,	&ExportData.d_PC10_ENDT,	ExportData.l_PC10_ENDT,
			"PC10_ENID", COL_VCHAR,			ExportData.d_PC10_MJCD,	ExportData.l_PC10_MJCD,
			"PC10_UPDT", SQL_C_TIMESTAMP,	&ExportData.d_PC10_ENDT,	ExportData.l_PC10_ENDT,
			"PC10_UPID", COL_VCHAR,			ExportData.d_PC10_MJCD,	ExportData.l_PC10_MJCD);	
		*/
		dwError = udb->dbRecordWrite("TB_PPCNT10", 9,
			"PC10_DATE", COL_VCHAR,			ExportData.d_PC10_DATE,	ExportData.l_PC10_DATE,
			"PC10_TIME", COL_VCHAR,			ExportData.d_PC10_TIME,	ExportData.l_PC10_TIME,
			"PC10_MJCD", COL_VCHAR,			ExportData.d_PC10_MJCD,	ExportData.l_PC10_MJCD,
			"PC10_TERM", COL_LONG,			&ExportData.d_PC10_TERM,	longlen,
			"PC10_ZONE", COL_LONG,			&ExportData.d_PC10_ZONE,	longlen,
			"PC10_ICNT", COL_LONG,			&ExportData.d_PC10_ICNT,	longlen,
			"PC10_OCNT", COL_LONG,			&ExportData.d_PC10_OCNT,	longlen,
			"PC10_ENID", COL_VCHAR,			ExportData.d_PC10_MJCD,	ExportData.l_PC10_MJCD,
			"PC10_UPID", COL_VCHAR,			ExportData.d_PC10_MJCD,	ExportData.l_PC10_MJCD);	

		if(RSP_OK == dwError) bResult = TRUE;
	}
	else if(RSP_OK == dwError)
	{
		bResult = TRUE;
	}

	if(bResult == FALSE)
	{
		char	sErrCode[256];
		// 실패한 데이터를 다시 보내려면 g_ExportData에 다음과 같이 Insert 한다.
		udb->GetErrorCode(sErrCode);

		EXPORT_DATA* pExportData = new EXPORT_DATA; memset(pExportData, 0, sizeof(EXPORT_DATA));
		sprintf(pExportData->SiteName, "%s", "LgFasion");
		memcpy(&pExportData->Data.LgFasion, &ExportData, sizeof(LGFASHION_EXPORT_DATA));
		pExportData->Data.LgFasion.TerminalID = TerminalID;
		g_ExportList.AddHead(pExportData);
		bResult = FALSE;
		strOut.Format("Insert to export list. err:%s, failed list:%d", sErrCode, g_ExportList.GetCount()); message_output(strOut);
		strOut.Format("-->Failed query : %s", szQuery); message_output(strOut);
	}

	return bResult;
}

BOOL ExportData_Visualize(int exportDBIndex, long terminalID, BASIC_LOG_DATA* pBasicData)
{
	/*
	char	d_Date[SIZE_DATEONLY+1]={0,};
	char	d_Time[SIZE_TIMEONLY+1]={0,};
	char	d_branchCode[SIZE_OFFICE_CODE+1]={0,};			long l_officeCode = 0;
	char	d_branchName[SIZE_OFFICE_NAME+1]={0,};			long l_officeName = 0;
	long	d_InCount = 0, d_OutCount = 0;
	long    d_InTotalCount = 0, d_OutTotalCount = 0;

	if(pBasicData->LogData.Reserved1 == 1)//0=Today, 1=Previous day for people count) 
	{
		CTime Today(pBasicData->LogData.TimeInfo.year, pBasicData->LogData.TimeInfo.mon, pBasicData->LogData.TimeInfo.day, 0, 0, 0);
		CTimeSpan TimeSpan(1, 0, 0, 0);
		CTime PreDay;
		PreDay = Today - TimeSpan;
		sprintf(d_Date, "%04d%02d%02d", PreDay.GetYear(), PreDay.GetMonth(), PreDay.GetDay());
		sprintf(d_Time, "%02d%02d%02d", pBasicData->LogData.TimeInfo.hour+24, pBasicData->LogData.TimeInfo.min, pBasicData->LogData.TimeInfo.sec);
	}
	else
	{
		sprintf(d_Date, "%04d%02d%02d", pBasicData->LogData.TimeInfo.year, pBasicData->LogData.TimeInfo.mon, pBasicData->LogData.TimeInfo.day);
		sprintf(d_Time, "%02d%02d%02d", pBasicData->LogData.TimeInfo.hour, pBasicData->LogData.TimeInfo.min, pBasicData->LogData.TimeInfo.sec);
	}
	
	long	d_Zone;
	DWORD   dwLen;

	char	d_branch[SIZE_OFFICE_NAME+1]={0,};		
	char	szQuery[1024] = {0,};

	// 사업장 코드, 이름을 얻어온다.
	sprintf(szQuery, "left outer join (select C_Office,L_ID from tTerminal) as t on(b.c_code=t.c_office) where l_id=%d", terminalID);
	BYTE dwError = theApp.udbMain.dbRecordRead("cOffice as b ", 2, szQuery, 
		"C_Code", COL_VCHAR, d_branchCode, sizeof d_branchCode, &l_officeCode,
		"C_Name", COL_VCHAR, d_branchName, sizeof d_branchName, &l_officeName);

	sprintf(szQuery, "where C_Date = '%s' and C_Time = '%s' and C_Branch = '%s'", d_Date, d_Time, d_branchName);
	dwError = theApp.dbExportInfo.info[exportDBIndex].udb.dbRecordRead("tPeopleEnter", 1, szQuery, 
		"C_Branch", COL_VCHAR, d_branch, sizeof d_branch, &dwLen);
	if(RSP_NODATA == dwError)
	{
		d_InCount = pBasicData->LogData.InCount;
		d_OutCount = pBasicData->LogData.OutCount;

		BYTE retVal = theApp.dbExportInfo.info[exportDBIndex].udb.dbRecordWrite("tPeopleEnter", 5,
			"C_Date", COL_CHAR, d_Date, strlen(d_Date),
			"C_Time", COL_CHAR, d_Time, strlen(d_Time),
			"C_Branch", COL_VCHAR, d_branchName, strlen(d_branchName),
			"L_InCount", COL_LONG, &d_InCount, sizeof LONG,
			"L_OutCount", COL_LONG, &d_OutCount, sizeof LONG);

		if(retVal == RSP_OK)	
		{
			// 저장 성공
		}
		else
		{
			return FALSE;	// 저장 실패
		}

	}

	sprintf(szQuery, "where C_Date = '%s' and C_Branch='%s'", d_Date, d_branchName);
	
	dwError = theApp.dbExportInfo.info[exportDBIndex].udb.dbRecordRead("tDailyCount", 2, szQuery, 
		"L_InCount", COL_LONG, &d_InTotalCount, sizeof LONG, &dwLen,
		"L_OutCount", COL_LONG, &d_OutTotalCount, sizeof LONG, &dwLen);
	if(RSP_NODATA == dwError)
	{
		// Insert
		d_Zone = pBasicData->LogData.Zone;
		d_InTotalCount = pBasicData->LogData.InTotalCount;
		d_OutTotalCount = pBasicData->LogData.OutTotalCount;
		dwError = theApp.dbExportInfo.info[exportDBIndex].udb.dbRecordWrite("tDailyCount", 4,
			"C_Date", COL_CHAR, d_Date, strlen(d_Date),
			"C_Branch", COL_VCHAR, d_branchName, strlen(d_branchName),
			"L_InCount", COL_LONG, &d_InTotalCount, sizeof LONG,
			"L_OutCount", COL_LONG, &d_OutTotalCount, sizeof LONG);
		if(dwError == RSP_OK)
		{
			// 저장 성공
		}
		else
		{
			return FALSE;	// 저장 실패
		}
	}
	else if(RSP_OK == dwError)
	{
		// Update
		if(pBasicData->LogData.InTotalCount > d_InTotalCount || pBasicData->LogData.OutTotalCount > d_OutTotalCount)
		{
			// 로그 수동 또는 자동 업로드 시 최신 기록 유지를 위하여 Count 체크.
			d_Zone = pBasicData->LogData.Zone;
			d_InTotalCount = pBasicData->LogData.InTotalCount;
			d_OutTotalCount = pBasicData->LogData.OutTotalCount;
			
			sprintf(szQuery, "where C_Date = '%s' and C_Branch='%s'", d_Date, d_branchName);
			dwError = theApp.dbExportInfo.info[exportDBIndex].udb.dbRecordUpdate("tDailyCount", 2, szQuery, 
				"L_InCount", COL_LONG, &pBasicData->LogData.InTotalCount, sizeof(LONG),
				"L_OutCount", COL_LONG, &pBasicData->LogData.OutTotalCount, sizeof(LONG));
			if(dwError == RSP_OK)	
			{
				// 저장 성공
			}
			else
			{
				return FALSE;	// 저장 실패
			}
		}
	}
	*/
return TRUE;
}

BOOL ExportDataFromList_LgFashion(LGFASHION_EXPORT_DATA *pExportData)
{
	CString strOut;
	int nIndex = FindExportDatabaseIndexWithSiteName("LgFashion");
	if(nIndex == -1) return TRUE;
	
	BOOL bResult = FALSE;

	long	d_Zone;
	DWORD   dwLen;
	long	longlen = sizeof(LONG);
	char	szQuery[1024] = {0,};

	sprintf(szQuery, "where PC10_DATE = '%s' and PC10_TIME = '%s' and PC10_TERM = %d and PC10_ZONE = %d", 
		pExportData->d_PC10_DATE, pExportData->d_PC10_TIME, pExportData->TerminalID, pExportData->d_PC10_ZONE);

	if(strlen(pExportData->d_PC10_DATE) != SIZE_DATEONLY)
	{
		message_output("Invalid date of export data from list. so return");
		return TRUE;
	}
	CUDBClient* udb = FindExportDatabaseObjectWithSiteName("LgFashion");
	if(udb == NULL) return FALSE;
	
	DWORD dwError = udb->dbRecordRead("TB_PPCNT10", 1, szQuery, "pc10_zone", COL_LONG, &d_Zone, sizeof LONG, &dwLen);
	
	if(RSP_NODATA == dwError)
	{
		/*
		dwError = theApp.udb_exp.dbRecordWrite("TB_PPCNT10", 11,
			"PC10_DATE", COL_VCHAR,			pExportData->d_PC10_DATE,	pExportData->l_PC10_DATE,
			"PC10_TIME", COL_VCHAR,			pExportData->d_PC10_TIME,	pExportData->l_PC10_TIME,
			"PC10_MJCD", COL_VCHAR,			pExportData->d_PC10_MJCD,	pExportData->l_PC10_MJCD,
			"PC10_TERM", COL_LONG,			&pExportData->d_PC10_TERM,	longlen,
			"PC10_ZONE", COL_LONG,			&pExportData->d_PC10_ZONE,	longlen,
			"PC10_ICNT", COL_LONG,			&pExportData->d_PC10_ICNT,	longlen,
			"PC10_OCNT", COL_LONG,			&pExportData->d_PC10_OCNT,	longlen,
			"PC10_ENDT", SQL_C_TIMESTAMP,	&pExportData.d_PC10_ENDT,	pExportData.l_PC10_ENDT,
			"PC10_ENID", COL_VCHAR,			pExportData->d_PC10_MJCD,	pExportData->l_PC10_MJCD,
			"PC10_UPDT", SQL_C_TIMESTAMP,	&pExportData.d_PC10_ENDT,	pExportData.l_PC10_ENDT,
			"PC10_UPID", COL_VCHAR,			pExportData->d_PC10_MJCD,	pExportData->l_PC10_MJCD);	
		*/
		dwError = udb->dbRecordWrite("TB_PPCNT10", 9,
			"PC10_DATE", COL_VCHAR,			pExportData->d_PC10_DATE,	pExportData->l_PC10_DATE,
			"PC10_TIME", COL_VCHAR,			pExportData->d_PC10_TIME,	pExportData->l_PC10_TIME,
			"PC10_MJCD", COL_VCHAR,			pExportData->d_PC10_MJCD,	pExportData->l_PC10_MJCD,
			"PC10_TERM", COL_LONG,			&pExportData->d_PC10_TERM,	longlen,
			"PC10_ZONE", COL_LONG,			&pExportData->d_PC10_ZONE,	longlen,
			"PC10_ICNT", COL_LONG,			&pExportData->d_PC10_ICNT,	longlen,
			"PC10_OCNT", COL_LONG,			&pExportData->d_PC10_OCNT,	longlen,
			"PC10_ENID", COL_VCHAR,			pExportData->d_PC10_MJCD,	pExportData->l_PC10_MJCD,
			"PC10_UPID", COL_VCHAR,			pExportData->d_PC10_MJCD,	pExportData->l_PC10_MJCD);	

		if(RSP_OK == dwError)
		{
			strOut.Format("Insert ExportDataFromList_LgFashion Ok"); message_output(strOut);
			strOut.Format("-->Ok Query : %s", szQuery); message_output(strOut);
			bResult = TRUE;
		}
	}
	else if(RSP_OK == dwError)
	{
		strOut.Format("Insert ExportDataFromList_LgFashion Pass"); message_output(strOut);
		strOut.Format("-->Ok Query : %s", szQuery); message_output(strOut);
		bResult = TRUE;
	}

	if(bResult == FALSE)
	{
		strOut.Format("ExportDataFromList_LgFashion Failed"); message_output(strOut);
		strOut.Format("-->Failed Query : %s", szQuery); message_output(strOut);
	}
	return bResult;
}
#include "stdafx.h"
#include APP_HEADER_FILE
#include "../../Inc/PeopleCountDefine.h"
#include "Util_PeopleCount.h"

extern DB_WORKING_TIME wti;

long GetDayOfWeek(long Year, long Month, long Day)
{
	CTime time = CTime(Year, Month, Day, 0, 0, 0);
	return time.GetDayOfWeek();
}

long GetDayOfWeek(char* pszDate)
{
	CString strDate = pszDate;

	CTime time = CTime(atoi(strDate.Mid(0, 4)), atoi(strDate.Mid(4, 2)), atoi(strDate.Mid(6, 2)), 0, 0, 0);
	return time.GetDayOfWeek();
}

long GetPeopleCountOfHour(CString strTable, CString strBranchCode, char* pszDate, long Hour, long * pCount)
{	
	CString strQuery;
	long d_Count[2] = {0,}; 

	CString sDate;
	sDate.Format("%s", pszDate);
	
	CTime Today = CTime( atoi(sDate.Mid(0,4)), atoi(sDate.Mid(4,2)), atoi(sDate.Mid(6,2)) ,0,0,0);	
	/*
	if(Hour >= 24)
	{
		Today = Today + CTimeSpan(1,0,0,0);
		Hour = Hour - 24;
	}
	*/

	CString strToday;
	strToday.Format("%04d%02d%02d", Today.GetYear(), Today.GetMonth(), Today.GetDay());	
	
	if(strTable == "tHourlyCount")
	{
		strQuery.Format("where C_Office='%s' and C_Date='%s' and L_Time=%d", 
			strBranchCode, strToday, Hour);
	}
	else
	{
		/*
		strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and C_Date+C_Time between '%s%02d0000' and '%s%02d0000'", 
			strBranchCode, strToday, Hour, strToday, Hour+1);
		*/
		if(theApp.udb.dbType == DB_ORACLE)
		{
			strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and (C_Date||C_Time >= '%s%02d0000' and C_Date||C_Time < '%s%02d0000')", 
			strBranchCode, strToday, Hour, strToday, Hour+1);
		}
		else
		{
			strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and (C_Date+C_Time >= '%s%02d0000' and C_Date+C_Time < '%s%02d0000')", 
			strBranchCode, strToday, Hour, strToday, Hour+1);
		}
	}

	DWORD dwLen = 0;
	DWORD dwError = theApp.udb.dbRecordRead(strTable, 2, strQuery,  
		"sum(L_InCount)", COL_LONG, &d_Count[0], sizeof(LONG), &dwLen,
		"sum(L_OutCount)", COL_LONG, &d_Count[1], sizeof(LONG), &dwLen);	
		
	long PeopleCount = 0;
	switch(sc.PeopleCount.DataProcess)
	{
		case 0:
			PeopleCount = d_Count[0];
			break;
		case 1:
			PeopleCount = d_Count[1];
			break;
		case 2:
			PeopleCount = d_Count[0] + d_Count[1];
			if(PeopleCount) PeopleCount = PeopleCount / 2;
			break;
	}

	if(pCount)
	{
		memcpy(pCount, d_Count, sizeof d_Count);
	}
	return PeopleCount;
}



long GetPeopleCountOfHourWithZone(CString strTable, CString strBranchCode, long ZoneID, char* pszDate, long Hour, long * pCount)
{	
	CString strQuery;
	long d_Count[2] = {0,}; 

	CString sDate;
	sDate.Format("%s", pszDate);
	
	CTime Today = CTime( atoi(sDate.Mid(0,4)), atoi(sDate.Mid(4,2)), atoi(sDate.Mid(6,2)) ,0,0,0);	
	/*
	if(Hour >= 24)
	{
		Today = Today + CTimeSpan(1,0,0,0);
		Hour = Hour - 24;
	}
	*/

	CString strToday;
	strToday.Format("%04d%02d%02d", Today.GetYear(), Today.GetMonth(), Today.GetDay());	

	if(strTable == "tHourlyCount")
	{
		strQuery.Format("where C_Office = '%s' and L_Zone = %d and C_Date='%s' and L_Time=%d", 
			strBranchCode, ZoneID, strToday, Hour);
	}
	else
	{
		/*
		strQuery.Format("where tt.C_Office = '%s' and L_Zone = %d and l_tid = tt.l_id and C_Date+C_Time between '%s%02d0000' and '%s%02d0000'", 
			strBranchCode, ZoneID, strToday, Hour, strToday, Hour+1);
		*/
		if(theApp.udb.dbType == DB_ORACLE)
		{
			strQuery.Format("where tt.C_Office = '%s' and L_Zone = %d and l_tid = tt.l_id and (C_Date||C_Time >= '%s%02d0000' and C_Date||C_Time < '%s%02d0000')", 
				strBranchCode, ZoneID, strToday, Hour, strToday, Hour+1);
		}
		else
		{
// 기존 소스 실시간 일주일치 가져옴
// 			strQuery.Format("where tt.C_Office = '%s' and L_Zone = %d and l_tid = tt.l_id and (C_Date+C_Time >= '%s%02d0000' and C_Date+C_Time < '%s%02d0000')", 
// 				strBranchCode, ZoneID, strToday, Hour, strToday, Hour+1);
// 2012-05-03 kyc 수정 속도 개선			
			strQuery.Format("where tt.C_Office = '%s' and L_Zone = %d and l_tid = tt.l_id and C_Date ='%s' and C_Time >= '%02d0000' and C_Time < '%02d0000'", 
				strBranchCode, ZoneID, strToday, Hour,  Hour+1);
		}
	}

	DWORD dwLen = 0;
	DWORD dwError = theApp.udb.dbRecordRead(strTable, 2, strQuery,  
		"sum(L_InCount)", COL_LONG, &d_Count[0], sizeof(LONG), &dwLen,
		"sum(L_OutCount)", COL_LONG, &d_Count[1], sizeof(LONG), &dwLen);	
		
	long PeopleCount = 0;
	switch(sc.PeopleCount.DataProcess)
	{
		case 0:
			PeopleCount = d_Count[0];
			break;
		case 1:
			PeopleCount = d_Count[1];
			break;
		case 2:
			PeopleCount = d_Count[0] + d_Count[1];
			if(PeopleCount) PeopleCount = PeopleCount / 2;
			break;
	}

	if(pCount)
	{
		memcpy(pCount, d_Count, sizeof d_Count);
	}
	return PeopleCount;
}


long GetPeopleCountOfToday(CString strBranchCode, char* pszDate, long OpenTime, long CloseTime)
{
	CString strQuery;
	long d_Count[2] = {0,}; 
	
	CString sDate;
	sDate.Format("%s", pszDate);

	CTime Today = CTime( atoi(sDate.Mid(0,4)), atoi(sDate.Mid(4,2)), atoi(sDate.Mid(6,2)) ,0,0,0);	

	if(CloseTime >= 24)
	{
		Today = Today + CTimeSpan(1,0,0,0);
		CloseTime = CloseTime - 24;
	}
	
	CString strTable;	
	CString strToday;	
#ifdef _FROM_PEOPLE_ENTER
	strTable = "tPeopleEnter, tTerminal tt";
	strToday.Format("%04d%02d%02d", Today.GetYear(), Today.GetMonth(), Today.GetDay());					
	/*
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and C_Date+C_Time between '%s%02d0000' and '%s%02d0000'", 
		strBranchCode, pszDate, OpenTime, strToday, CloseTime);
	*/
	if(theApp.udb.dbType == DB_ORACLE)
	{
		strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and (C_Date||C_Time >= '%s%02d0000' and C_Date||C_Time < '%s%02d0000')", 
			strBranchCode, pszDate, OpenTime, strToday, CloseTime);
	}
	else
	{
		strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and (C_Date+C_Time >= '%s%02d0000' and C_Date+C_Time < '%s%02d0000')", 
			strBranchCode, pszDate, OpenTime, strToday, CloseTime);
	}

#else
	strTable = "tDailyCount, tTerminal tt";
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and C_Date = '%s'", strBranchCode, pszDate);
#endif
	
	DWORD dwLen = 0;
	DWORD dwError = theApp.udb.dbRecordRead(strTable, 2, strQuery,  
		"sum(L_InCount)", COL_LONG, &d_Count[0], sizeof(LONG), &dwLen,
		"sum(L_OutCount)", COL_LONG, &d_Count[1], sizeof(LONG), &dwLen);	

	long PeopleCount = 0;
	switch(sc.PeopleCount.DataProcess)
	{
		case 0:
			PeopleCount = d_Count[0];
			break;
		case 1:
			PeopleCount = d_Count[1];
			break;
		case 2:
			PeopleCount = d_Count[0] + d_Count[1];
			if(PeopleCount) PeopleCount = PeopleCount / 2;
			break;

	}
	return PeopleCount;
}

long GetPeopleCountOfMonth(CString strBranchCode, long Year, long Month, long Day, long FirstOpenTime, long LastCloseTime)
{
	CString strQuery;
	long d_Count[2] = {0,};

	CTime LastDay = CTime( Year, Month, Day, 0,0,0);	
	
	if(LastCloseTime >= 24)
	{
		LastDay = LastDay + CTimeSpan(1,0,0,0);
		LastCloseTime = LastCloseTime - 24;
	}
	
	CString strLastDay;	
	CString strTable;
#ifdef _FROM_PEOPLE_ENTER
	strTable = "tPeopleEnter, tTerminal tt";
	strLastDay.Format("%04d%02d%02d", LastDay.GetYear(), LastDay.GetMonth(), LastDay.GetDay());	
	/*
	strQuery.Format("where l_tid = tt.l_id and tt.C_Office = '%s' and C_Date+C_Time between '%04d%02d01%02d0000' and '%s%02d0000'", 
		strBranchCode, Year, Month, FirstOpenTime, strLastDay, LastCloseTime);
	*/
	if(theApp.udb.dbType == DB_ORACLE)
	{
		strQuery.Format("where l_tid = tt.l_id and tt.C_Office = '%s' and (C_Date||C_Time >= '%04d%02d01%02d0000' and C_Date||C_Time < '%s%02d0000')", 
			strBranchCode, Year, Month, FirstOpenTime, strLastDay, LastCloseTime);
	}
	else
	{
		strQuery.Format("where l_tid = tt.l_id and tt.C_Office = '%s' and (C_Date+C_Time >= '%04d%02d01%02d0000' and C_Date+C_Time < '%s%02d0000')", 
			strBranchCode, Year, Month, FirstOpenTime, strLastDay, LastCloseTime);
	}
#else
	strTable = "tDailyCount, tTerminal tt";
	/*
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and C_Date between '%04d%02d01' and '%04d%02d%02d'", 
		strBranchCode, Year, Month, Year, Month, Day);
	*/
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and (C_Date >= '%04d%02d01' and C_Date <= '%04d%02d%02d')", 
		strBranchCode, Year, Month, Year, Month, Day);

#endif
	
	DWORD dwLen = 0;
	DWORD dwError = theApp.udb.dbRecordRead(strTable, 2, strQuery,  
		"sum(L_InCount)", COL_LONG, &d_Count[0], sizeof(LONG), &dwLen,
		"sum(L_OutCount)", COL_LONG, &d_Count[1], sizeof(LONG), &dwLen);		

	long PeopleCount = 0;
	switch(sc.PeopleCount.DataProcess)
	{
		case 0:
			PeopleCount = d_Count[0];
			break;
		case 1:
			PeopleCount = d_Count[1];
			break;
		case 2:
			PeopleCount = d_Count[0] + d_Count[1];
			if(PeopleCount) PeopleCount = PeopleCount / 2;
			break;

	}

	return PeopleCount;
}


/*
long GetPeopleCountOfPeriod(CString strBranchCode, CTime& StartDate, CTime& EndDate)
{
	CString strQuery;
	long d_Count[2] = {0,};

	for(int i = 0; i < 2; i ++)
	{
		strQuery.Format("where L_TID=%d and L_Mode=%d and C_Date between '%04d%02d%02d' and '%04d%02d%02d'",
			TerminalID, i+1, StartDate.GetYear(), StartDate.GetMonth(), StartDate.GetDay(), EndDate.GetYear(), EndDate.GetMonth(), EndDate.GetDay());
		DWORD dwLen = 0;
		DWORD dwError = theApp.udb.dbRecordRead("tPeopleEnter", 1, strQuery, "Count(*)", COL_LONG, &d_Count[i], sizeof(LONG), &dwLen);
	}

	long PeopleCount = 0;
	switch(sc.PeopleCount.DataProcess)
	{
		case 0:
			PeopleCount = d_Count[0];
			break;
		case 1:
			PeopleCount = d_Count[1];
			break;
		case 2:
			PeopleCount = d_Count[0] + d_Count[1];
			if(PeopleCount) PeopleCount = PeopleCount / 2;
			break;

	}

	return PeopleCount;
}
*/
long GetPeopleCountOfPeriodWithZone(CString strBranchCode, long Zone, CString SDateTime, CString EDateTime)
{
	CString strQuery;
	long d_Count[2] = {0,}; 	
	
	CString strTable;
#ifdef _FROM_PEOPLE_ENTER
	strTable = "tPeopleEnter, tTerminal tt";
	/*
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and C_Date+C_Time between '%s' and '%s'", 
		strBranchCode, Zone, SDateTime, EDateTime);
	*/
	if(theApp.udb.dbType == DB_ORACLE)
	{
		strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and (C_Date||C_Time >= '%s' and C_Date||C_Time < '%s')", 
			strBranchCode, Zone, SDateTime, EDateTime);
	}
	else
	{
		strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and (C_Date+C_Time >= '%s' and C_Date+C_Time < '%s')", 
			strBranchCode, Zone, SDateTime, EDateTime);
	}

#else
	strTable = "tDailyCount, tTerminal tt";
	/*
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and C_Date between '%s' and '%s'", 
		strBranchCode, Zone, SDateTime.Left(8), EDateTime.Left(8));
	*/
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and (C_Date >= '%s' and C_Date <= '%s')", 
		strBranchCode, Zone, SDateTime.Left(8), EDateTime.Left(8));

#endif
	
	DWORD dwLen = 0;
	DWORD dwError = theApp.udb.dbRecordRead(strTable, 2, strQuery,  
		"sum(L_InCount)", COL_LONG, &d_Count[0], sizeof(LONG), &dwLen,
		"sum(L_OutCount)", COL_LONG, &d_Count[1], sizeof(LONG), &dwLen);
	
	long PeopleCount = 0;
	switch(sc.PeopleCount.DataProcess)
	{
		case 0:
			PeopleCount = d_Count[0];
			break;
		case 1:
			PeopleCount = d_Count[1];
			break;
		case 2:
			PeopleCount = d_Count[0] + d_Count[1];
			if(PeopleCount) PeopleCount = PeopleCount / 2;
			break;

	}

	return PeopleCount;

}

long GetPeopleCountOfPeriodWithOffice(CString strBranchCode, CString SDateTime, CString EDateTime)
{
	CString strQuery;
	long d_Count[2] = {0,}; 	

	CString strTable;
#ifdef _FROM_PEOPLE_ENTER
	strTable = "tPeopleEnter, tTerminal tt";	
	/*
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and C_Date+C_Time between '%s' and '%s'", 
		strBranchCode, SDateTime, EDateTime);
	*/
	if(theApp.udb.dbType == DB_ORACLE)
	{
		strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and (C_Date||C_Time >= '%s' and C_Date||C_Time <= '%s')", 
			strBranchCode, SDateTime, EDateTime);
	}
	else
	{
		strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and (C_Date+C_Time >= '%s' and C_Date+C_Time <= '%s')", 
			strBranchCode, SDateTime, EDateTime);
	}

#else
	strTable = "tDailyCount, tTerminal tt";
	//strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and C_Date between '%s' and '%s'", strBranchCode, SDateTime.Left(8), EDateTime.Left(8));
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and (C_Date >= '%s' and C_Date <= '%s')", strBranchCode, SDateTime.Left(8), EDateTime.Left(8));
#endif
	
	DWORD dwLen = 0;
	DWORD dwError = theApp.udb.dbRecordRead(strTable, 2, strQuery,  
		"sum(L_InCount)", COL_LONG, &d_Count[0], sizeof(LONG), &dwLen,
		"sum(L_OutCount)", COL_LONG, &d_Count[1], sizeof(LONG), &dwLen);		
	
	
	
	long PeopleCount = 0;
	switch(sc.PeopleCount.DataProcess)
	{
	case 0:
		PeopleCount = d_Count[0];
		break;
	case 1:
		PeopleCount = d_Count[1];
		break;
	case 2:
		PeopleCount = d_Count[0] + d_Count[1];
		if(PeopleCount) PeopleCount = PeopleCount / 2;
		break;		
	}
	
	return PeopleCount;
	
}

long GetPeopleCountOfPeriodByZone(CString strBranchCode, long ZoneID, CString SDateTime, CString EDateTime, long * pCount)
{
	CString strQuery;
	CString sReturn;
	long d_Count[2] = {0,}; 	

	CString strTable;
#ifdef _FROM_PEOPLE_ENTER
	strTable = "tPeopleEnter, tTerminal tt";	
	/*
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and C_Date+C_Time between '%s' and '%s'", 
		strBranchCode, ZoneID, SDateTime, EDateTime);
	*/
	if(theApp.udb.dbType == DB_ORACLE)
	{
		strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and (C_Date||C_Time >= '%s' and C_Date||C_Time < '%s')", 
			strBranchCode, ZoneID, SDateTime, EDateTime);
	}
	else
	{
		strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and (C_Date+C_Time >= '%s' and C_Date+C_Time < '%s')", 
			strBranchCode, ZoneID, SDateTime, EDateTime);
	}

#else
	strTable = "tDailyCount, tTerminal tt";
	/*
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and C_Date between '%s' and '%s'", 
		strBranchCode, ZoneID, SDateTime.Left(8), EDateTime.Left(8));
	*/
	strQuery.Format("where tt.C_Office = '%s' and l_tid = tt.l_id and L_Zone = %d and (C_Date >= '%s' and C_Date <= '%s')", 
		strBranchCode, ZoneID, SDateTime.Left(8), EDateTime.Left(8));

#endif
	DWORD dwLen = 0;
	DWORD dwError = theApp.udb.dbRecordRead(strTable, 2, strQuery,  
		"sum(L_InCount)", COL_LONG, &d_Count[0], sizeof(LONG), &dwLen,
		"sum(L_OutCount)", COL_LONG, &d_Count[1], sizeof(LONG), &dwLen);
	
	memcpy(pCount, d_Count, sizeof d_Count);
	return 0;	
}



long GetTickLimit(double nMaxCount, long* nMaxTick, long* nTickStep)
{
	CString str;
	double t = 1.0L;
	int d = 1;
	if(nMaxCount >= 1.0L)
	{
		str.Format("%.0f",nMaxCount);
		for(int i = 0; i<str.GetLength()-1; i++) 
			d*=10; 
		t = max((((double)str.GetAt(0)-48)+1)*d,nMaxCount);
	}

	*nMaxTick = t;
//	if(d >= 100) d = d / 2;
	*nTickStep = d;

	return 0;
}

int GetLastDay(long Year, long Month)
{
	int nday[13] = { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 }; 
	int lday[13] = { 0, 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 }; //윤년
//	int y = atoi(strDate.Mid(0,4));
//	int m = atoi(strDate.Mid(4,2));

	if( (Year % 4)==0 && ( (Year % 100)!=0 || (Year % 400)==0 ) ) //윤년일 경우
		return lday[Month];
	else
		return nday[Month];
}

long GetWeekNumberOfMonth(long Year, long Month)
{
	CTime BaseDate(Year, Month, 1, 0, 0, 0);
	int nDayOfWeek = BaseDate.GetDayOfWeek();
	int nLastDay = GetLastDay(Year, Month);
	int nWeekNumber = 0;
	if(nDayOfWeek > 2) nWeekNumber++;

	for(int i = 0; i < nLastDay; i ++)
	{
		if(nDayOfWeek == 2) // 월요일
			nWeekNumber ++;
		else if(nDayOfWeek == 7)
			nDayOfWeek = 0; // 초기화

		nDayOfWeek++;
	}

	return nWeekNumber;
}

long GetWeekNumberOfYear(long Year)
{
	int nWeekNumber = 0;

	for(int i = 0; i < 12; i++)
	{
		nWeekNumber += GetWeekNumberOfMonth(Year, i+1);
	}

	return nWeekNumber;
}

long GetWorkingDayCountOfYear(long Year)
{
	long nWorkingDay = 0;
	DWORD dwLen = 0;
	CString strQuery;
	char d_date[SIZE_DATEONLY+1]={0,};
	strQuery.Format("where C_Date like '%04d%%' group by C_Date", Year);
	DWORD dwError = theApp.udb.dbFetchRead("tPeopleEnter", 1, strQuery, "C_Date", COL_CHAR, d_date, sizeof d_date, &dwLen);
	
	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			nWorkingDay ++;
		}
	}
	theApp.udb.dbFetchEnd();

	return nWorkingDay;
}

long GetColumnIDWithZoneID(long ZoneID)
{
	DWORD	dwLen, dwError;
	char	d_Code[SIZE_CODE4+1]={0,};
	char	d_Name[SIZE_NAME+1]={0,};
	int		nCount = 0;

	CString strQuery;
	strQuery.Format("where C_Code <> '****' order by C_Code", NONE_DEFINED);
	dwError = theApp.udb.dbFetchRead("cPassback", 2, strQuery,
		"C_Code", COL_CHAR, d_Code, sizeof d_Code, &dwLen,
		"C_Name", COL_VCHAR, d_Name, sizeof d_Name, &dwLen);
	
	if(RSP_OK == dwError)
	{
		while(theApp.udb.dbFetchGet() == RSP_OK)
		{
			if(ZoneID == atoi(d_Code))
			{
				break;
			}
			nCount ++;
		}
	}
	theApp.udb.dbFetchEnd();

	return nCount + 3;	
}

BOOL GetWorkingTimeWithBranchCode(CString strCode, DB_WORKING_TIME* pWorkTime)
{
	CString strQuery;
	DWORD dwLen = 0, retVal = 0;
	strQuery.Format("where c_code = '%s'", strCode);		

	memset(pWorkTime, 0, sizeof DB_WORKING_TIME);
	retVal = theApp.udb.dbRecordRead("iWorkTime", 7, strQuery,
		"C_Mon",	COL_CHAR,  pWorkTime->WorkTime[INDEX_MON].Period,	sizeof(pWorkTime->WorkTime[INDEX_MON].Period), &dwLen,
		"C_Tue",	COL_CHAR,  pWorkTime->WorkTime[INDEX_TUE].Period,	sizeof(pWorkTime->WorkTime[INDEX_MON].Period), &dwLen,
		"C_Wed",	COL_CHAR,  pWorkTime->WorkTime[INDEX_WED].Period,	sizeof(pWorkTime->WorkTime[INDEX_MON].Period), &dwLen,
		"C_Thu",	COL_CHAR,  pWorkTime->WorkTime[INDEX_THU].Period,	sizeof(pWorkTime->WorkTime[INDEX_MON].Period), &dwLen,
		"C_Fri",	COL_CHAR,  pWorkTime->WorkTime[INDEX_FRI].Period,	sizeof(pWorkTime->WorkTime[INDEX_MON].Period), &dwLen,
		"C_Sat",	COL_CHAR,  pWorkTime->WorkTime[INDEX_SAT].Period,	sizeof(pWorkTime->WorkTime[INDEX_MON].Period), &dwLen,
		"C_Sun",	COL_CHAR,  pWorkTime->WorkTime[INDEX_SUN].Period,	sizeof(pWorkTime->WorkTime[INDEX_MON].Period), &dwLen);

	if(retVal != RSP_OK)
	{
		for(int i = 0; i < 7; i ++) sprintf(pWorkTime->WorkTime[i].Period, "00000000");
	}
	
	return TRUE;
}

void DBGetWorkingTime(CString strBranchCode)
{	
	char	q[1024];
	DWORD dwLen = 0, retVal = 0;
	sprintf(q, "where c_code = '%s'", strBranchCode);		
	
	memset(&wti, 0, sizeof DB_WORKING_TIME);
	retVal = theApp.udb.dbRecordRead("iWorkTime", 7, q,		
		"C_Mon",	COL_CHAR,  wti.WorkTime[INDEX_MON].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Tue",	COL_CHAR,  wti.WorkTime[INDEX_TUE].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Wed",	COL_CHAR,  wti.WorkTime[INDEX_WED].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Thu",	COL_CHAR,  wti.WorkTime[INDEX_THU].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Fri",	COL_CHAR,  wti.WorkTime[INDEX_FRI].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Sat",	COL_CHAR,  wti.WorkTime[INDEX_SAT].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen,
		"C_Sun",	COL_CHAR,  wti.WorkTime[INDEX_SUN].Period,	sizeof(wti.WorkTime[INDEX_MON].Period), &dwLen);	
	
	if(retVal != RSP_OK)
	{
		for(int i = 0; i < 7; i ++) sprintf(wti.WorkTime[i].Period, "00000000");
	}
/*
	for(int i = 0; i < 7; i ++)
	{
		GetOpenCloseTime(wti.WorkTime[i].Period, &wti.WorkTime[i].Period[4]);		
	}
*/
}

void GetWorkingTimeWithWeek(long DayOfWeek, int* OpenTime, int* CloseTime)
{
	CString strPeriod;
	strPeriod = wti.WorkTime[DayOfWeek-1].Period;
	
	if(strPeriod.GetLength() == 0) return;
	
	*OpenTime = atoi(strPeriod.Mid(0,2));
	*CloseTime = atoi(strPeriod.Mid(4,2));
	if(atoi(strPeriod.Mid(6,2)) > 0) *CloseTime += 1;
	//*CloseTime += 1;
}


POINT MakePoint(LONG lParam)
{
	POINT pt;
	pt.x = (short)LOWORD(lParam);
	pt.y = (short)HIWORD(lParam);

	return pt;
}

CString GetBranchCodeWithTerminalID(long TerminalID)
{
	CString strCode;
	CString strQuery;
	strQuery.Format("where L_ID=%d", TerminalID);
	DWORD dwLen = 0;
	char d_Office[SIZE_OFFICE_CODE+1]={0,};
	DWORD dwError = theApp.udb.dbRecordRead("tTerminal", 1, strQuery, "C_Office", COL_VCHAR, d_Office, sizeof(d_Office), &dwLen);
	if(dwError == RSP_OK)
	{
		strCode = d_Office;
	}

	return strCode;

}

CString GetBranchNameFromBranchCode(CString branchCode)
{
	CString strName;
	CString strQuery;
	strQuery.Format("where C_Code='%s'", branchCode);
	DWORD dwLen = 0;
	char d_Office[SIZE_OFFICE_NAME+1]={0,};
	DWORD dwError = theApp.udb.dbRecordRead("cOffice", 1, strQuery, "C_Name", COL_VCHAR, d_Office, sizeof(d_Office), &dwLen);
	if(dwError == RSP_OK)
	{
		strName = d_Office;
	}

	return strName;

}
#ifndef _UTIL_PEOPLECOUNT
#define _UTIL_PEOPLECOUNT

#include "../../Inc/PeopleCountDefine.h"

// People Count Start
int GetLastDay(long Year, long Month);
long GetDayOfWeek(long Year, long Month, long Day);
long GetDayOfWeek(char* pszDate);
long GetPeopleCountOfHour(CString strTable, CString strBranchCode, char* pszDate, long Hour, long * pCount = NULL);
long GetPeopleCountOfHourWithZone(CString strTable, CString strBranchCode, long ZoneID, char* pszDate, long Hour, long * pCount);
long GetPeopleCountOfToday(CString strBranchCode, char* pszDate, long OpenTime, long CloseTime);
long GetPeopleCountOfMonth(CString strBranchCode, long Year, long Month, long Day, long FirstOpenTime, long LastCloseTime);
long GetPeopleCountOfPeriodByZone(CString strBranchCode, long ZoneID, CString SDateTime, CString EDateTime, long* pCount);
long GetPeopleCountOfPeriodWithZone(CString strBranchCode, long Zone, CString SDateTime, CString EDateTime);
long GetPeopleCountOfPeriodWithOffice(CString strBranchCode, CString SDateTime, CString EDateTime);
long GetWeekNumberOfMonth(long Year, long Month);
long GetWeekNumberOfYear(long Year);
long GetWorkingDayCountOfYear(long Year);
long GetTickLimit(double nMaxCount, long* nMaxTick, long* nTickStep);
POINT MakePoint(LONG lParam);
CString GetBranchCodeWithTerminalID(long TerminalID);
CString GetBranchNameFromBranchCode(CString branchCode);

long GetColumnIDWithZoneID(long ZoneID);
BOOL GetWorkingTimeWithBranchCode(CString strCode, DB_WORKING_TIME* pWorkTime);
void GetWorkingTimeWithWeek(long DayOfWeek, int* OpenTime, int* CloseTime);
void DBGetWorkingTime(CString strBranchCode);
// People Count End

#endif
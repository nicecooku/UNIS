
#ifndef _ACCESS_CONTROL_H

#define _FORMAT_VER 1 // For Software
//#define _FORMAT_VER 2	// For Firmware

#define MAX_ACCESSTIME	4
#define MAX_ACCESSAREA	64
#define MAX_TERMINAL	100
#define MAX_HOLIDAYS	32

typedef short	TIMEZONE_CODE;
typedef short	HOLIDAY_CODE;
typedef short	ACCESSTIME_CODE;
typedef short	ACCESSAREA_CODE;
typedef short	ACCESSGROUP_CODE;
typedef long	TERMINAL_ID;


typedef struct time_term
{
	short Start;
	short End;
} TIME_TERM;

#if (_FORMAT_VER == 1)

typedef struct timezone
{
	TIMEZONE_CODE	TimezoneCode;
	short			IsActive;
	TIME_TERM		Term[12];
} TIMEZONE;

typedef struct holiday
{
	short Holiday;
} HOLIDAY;

typedef struct holidays
{
	HOLIDAY_CODE	HolidayCode;
	short			IsActive;
	TIMEZONE_CODE	TimezoneCode;
	HOLIDAY			Holidays[MAX_HOLIDAYS];
} HOLIDAYS;

typedef struct access_time
{
	ACCESSTIME_CODE	AccessTimeCode;
	short			IsActive;
	TIMEZONE_CODE	Sun;
	TIMEZONE_CODE	Mon;
	TIMEZONE_CODE	Tue;
	TIMEZONE_CODE	Wed;
	TIMEZONE_CODE	Thu;
	TIMEZONE_CODE	Fri;
	TIMEZONE_CODE	Sat;
	HOLIDAY_CODE	Hol;
} ACCESS_TIME;

typedef struct access_area
{
	ACCESSAREA_CODE	AccessAreaCode;
	short			IsActive;
	TERMINAL_ID		TerminalID[MAX_TERMINAL];
} ACCESS_AREA;

typedef struct access_group
{
	ACCESSGROUP_CODE	AccessGroupCode;
	short				IsActive;
	ACCESSTIME_CODE		AccessTime[MAX_ACCESSTIME];
	ACCESSAREA_CODE		AccessArea[MAX_ACCESSAREA];
} ACCESS_GROUP;

#elif  (_FORMAT_VER == 2)

typedef struct timezone
{
	TIMEZONE_CODE	TimezoneCode;
	TIME_TERM		Term[12];
	BYTE			Reserved[2];
} TIMEZONE;

typedef struct holiday
{
	short Holiday;
} HOLIDAY;

typedef struct holidays
{
	HOLIDAY_CODE	HolidayCode;
	TIMEZONE_CODE	TimezoneCode;
	HOLIDAY			Holidays[MAX_HOLIDAYS];
} HOLIDAYS;

typedef struct access_time
{
	ACCESSTIME_CODE	AccessTimeCode;
	TIMEZONE_CODE	Sun;
	TIMEZONE_CODE	Mon;
	TIMEZONE_CODE	Tue;
	TIMEZONE_CODE	Wed;
	TIMEZONE_CODE	Thu;
	TIMEZONE_CODE	Fri;
	TIMEZONE_CODE	Sat;
	HOLIDAY_CODE	Hol;
	BYTE			Reserved[2];
} ACCESS_TIME;

typedef struct access_group
{
	ACCESSGROUP_CODE	AccessGroupCode;
	ACCESSTIME_CODE		AccessTime[MAX_ACCESSTIME];
	BYTE				Reserved[2];
} ACCESS_GROUP; 

#endif

#endif //_ACCESS_CONTROL_H

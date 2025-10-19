// TimeZoneInformation.h: interface for the CTimeZoneInformation class.
//
//////////////////////////////////////////////////////////////////////

#if !defined(AFX_TIMEZONEINFORMATION_H__0E932394_C936_47A1_A4F6_B9D3CD0E0C72__INCLUDED_)
#define AFX_TIMEZONEINFORMATION_H__0E932394_C936_47A1_A4F6_B9D3CD0E0C72__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000
#include <list>
#include <vector>
#include <algorithm>
using namespace std;

#pragma warning(disable:4172)

struct TZI
{
	int Bias;
	int StandardBias;
	int DaylightBias;
	SYSTEMTIME StandardDate;
	SYSTEMTIME DaylightDate;
};

typedef struct timezoneinfo
{
	TZI tzi;
	char szName[128];
	char szDisplayName[128];
	DWORD index;
	char szStandardName[128];
	char szDaylightName[128];
	
	TIME_ZONE_INFORMATION& TziNative()
	{
		TIME_ZONE_INFORMATION TziNative; memset(&TziNative, 0 ,sizeof(TIME_ZONE_INFORMATION));
		TziNative.Bias = tzi.Bias;
		memcpy(&TziNative.StandardDate, &tzi.StandardDate, sizeof(SYSTEMTIME));
		TziNative.StandardBias = tzi.StandardBias;
		memcpy(&TziNative.DaylightDate, &tzi.DaylightDate, sizeof(SYSTEMTIME));
		TziNative.DaylightBias = tzi.DaylightBias;
		MultiByteToWideChar(CP_ACP, 0, szStandardName, -1, TziNative.StandardName, sizeof(TziNative.StandardName));
		MultiByteToWideChar(CP_ACP, 0, szDaylightName, -1, TziNative.DaylightName, sizeof(TziNative.DaylightName));
		return TziNative;
	};
} TimeZoneInfo;

class CTimeZoneInformation  
{
public:
	long EnumZones(); // 레지스트리로부터 Time Zone 정보를 얻어온다.
	CTimeZoneInformation();
	virtual ~CTimeZoneInformation();
	BOOL GetCurrentTimeZone(OUT TimeZoneInfo& tziNative); // 내 PC의 Time Zone 정보를 얻는다.
	DWORD GetCurrentTimeZone(OUT TIME_ZONE_INFORMATION& tziNative); // 내 PC의 Time Zone 정보를 얻는다.
	BOOL FindTimeZoneFromDisplayName(IN char* pDisplayName, OUT TimeZoneInfo& tziNative); // Time Zone 정보들로 부터 현지의 Time Zone 정보를 얻어돈다.
	//BOOL FindTimeZoneFromIndex(IN DWORD dwIndex, IN int Bias, OUT TimeZoneInfo& tziNative); // Time Zone 정보들로 부터 현지의 Time Zone 정보를 얻어돈다.
	BOOL FindTimeZoneFromKeyName(char *pKeyName, int Bias, TimeZoneInfo& tziNative);
	void SetTimeZoneToCombo(CWnd *pWnd);
	static bool Compare(IN const TimeZoneInfo& zone1, IN const TimeZoneInfo& zone2); // Vector 저장된 구조체 리스트를 Sort하기위해 사용된다.

	vector<TimeZoneInfo> m_vctZones; // Time Zone 정보들을 담고있는 구조체에 대한 리스트
	
};

#endif // !defined(AFX_TIMEZONEINFORMATION_H__0E932394_C936_47A1_A4F6_B9D3CD0E0C72__INCLUDED_)

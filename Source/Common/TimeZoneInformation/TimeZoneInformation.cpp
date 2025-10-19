// TimeZoneInformation.cpp: implementation of the CTimeZoneInformation class.
//
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "TimeZoneInformation.h"

#ifdef _DEBUG
#undef THIS_FILE
static char THIS_FILE[]=__FILE__;
#define new DEBUG_NEW
#endif

//////////////////////////////////////////////////////////////////////
// Construction/Destruction
//////////////////////////////////////////////////////////////////////

void system_message11(LPCSTR msg, long val)
{
	SYSTEMTIME st;
	GetLocalTime(&st);
	
	CString strDir;
	strDir.Format("c:\\UNIS_Server_Message.txt");
      
	char		sline[1024];
	FILE *		fplog;

	if((fplog = fopen( strDir, "a+b")) == NULL ) return;
	long len = sprintf(sline, "%04d-%02d-%02d %02d:%02d:%02d %s(%d)\r\n", st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, msg, val);
	fwrite(sline, len, 1, fplog);
	fclose( fplog );
}
CTimeZoneInformation::CTimeZoneInformation()
{
}

CTimeZoneInformation::~CTimeZoneInformation()
{
	m_vctZones.clear();
}

bool CTimeZoneInformation::Compare(const TimeZoneInfo& zone1, const TimeZoneInfo& zone2)
{
	//return zone1.index < zone2.index ? true : false;
	if(zone1.tzi.Bias != zone2.tzi.Bias)
		return zone1.tzi.Bias*-1 < zone2.tzi.Bias*-1 ? true : false;

	CString str1, str2;
	str1 = zone1.szDisplayName;
	str2 = zone2.szDisplayName;
	return str1 < str2 ? true : false;
}

long CTimeZoneInformation::EnumZones()
{
	// Initailize zones
	HKEY hRegKey;
	CString strRootKey;
	strRootKey = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Time Zones\\";
	LONG retVal = RegOpenKeyEx(HKEY_LOCAL_MACHINE, strRootKey, 0, KEY_QUERY_VALUE | KEY_ENUMERATE_SUB_KEYS, &hRegKey);
	if(retVal == ERROR_SUCCESS)
	{
		int index = 0;
		char buff[100]={0,};
		DWORD bufflen = sizeof(buff);
		CString strKey;
		DWORD dwSubKeyNumber;

		// Sub Key의 개수를 구한다.
		retVal = RegQueryInfoKey(hRegKey, NULL, 0, 0, &dwSubKeyNumber, NULL, NULL, NULL, NULL, NULL, NULL, NULL);

		while(RegEnumKeyEx(hRegKey, index, buff, &bufflen, NULL, NULL, 0, NULL) == ERROR_SUCCESS)
		{
			if(buff[0] != 0) strKey = buff;
			index++;
			bufflen = sizeof(buff);

			HKEY hSubKey;
			retVal = RegOpenKeyEx(HKEY_LOCAL_MACHINE, strRootKey+strKey, 0, KEY_QUERY_VALUE, &hSubKey);
			if(retVal == ERROR_SUCCESS)
			{
				BYTE szTemp[100]={0,};
				DWORD dwType=0;
				DWORD dwSize = 128;
				TIME_ZONE_INFORMATION tzi; memset(&tzi, 0, sizeof(TIME_ZONE_INFORMATION));
				TimeZoneInfo zone; memset(&zone, 0, sizeof(TimeZoneInfo));

				sprintf(zone.szName, "%s", buff);

				dwSize = sizeof(zone.szDisplayName);
				retVal = RegQueryValueEx(hSubKey, "Display", NULL, &dwType, (BYTE*)zone.szDisplayName, &dwSize);

				dwSize = sizeof(zone.szStandardName);
				retVal = RegQueryValueEx(hSubKey, "Std", NULL, &dwType, (BYTE*)zone.szStandardName, &dwSize);

				dwSize = sizeof(zone.szDaylightName);
				retVal = RegQueryValueEx(hSubKey, "Dlt", NULL, &dwType, (BYTE*)zone.szDaylightName, &dwSize);

				dwSize = sizeof(LONG);
				retVal = RegQueryValueEx(hSubKey, "Index", NULL, &dwType, (BYTE*)&zone.index, &dwSize);

				dwSize = sizeof(zone.tzi);
				retVal = RegQueryValueEx(hSubKey, "TZI", NULL, &dwType, (BYTE*)&zone.tzi, &dwSize);

				m_vctZones.push_back(zone);
			}
			
			RegCloseKey(hSubKey);
		}
		RegCloseKey(hRegKey);

		sort(m_vctZones.begin(), m_vctZones.end(), Compare);
	}

	return retVal;
}

BOOL CTimeZoneInformation::GetCurrentTimeZone(TimeZoneInfo& tziNative)
{
	TIME_ZONE_INFORMATION curTzi; memset(&curTzi, 0, sizeof(TIME_ZONE_INFORMATION));
	DWORD retVal = ::GetTimeZoneInformation(&curTzi);

	vector<TimeZoneInfo>::iterator iter = m_vctZones.begin();
	for (; iter != m_vctZones.end(); *iter++)
	{
		TimeZoneInfo zone = *iter;
		
		char szStandardName[32], szDaylightName[32];
		WideCharToMultiByte(CP_ACP, 0, curTzi.StandardName, -1, szStandardName, sizeof(szStandardName), "", NULL);
		WideCharToMultiByte(CP_ACP, 0, curTzi.DaylightName, -1, szDaylightName, sizeof(szDaylightName), "", NULL);
		if(zone.tzi.Bias == curTzi.Bias &&
		   zone.tzi.StandardBias == curTzi.StandardBias &&
		   !(stricmp(zone.szStandardName, szStandardName)) &&
		   (zone.tzi.DaylightBias == curTzi.DaylightBias ||
		   zone.tzi.StandardBias == curTzi.StandardBias &&
		   !(stricmp(zone.szDaylightName, szDaylightName)) ||
		   !(stricmp(zone.szStandardName, szDaylightName)) ) ) 
		{
			memcpy(&tziNative, &zone, sizeof(TimeZoneInfo));
			return TRUE;
		}			
	}

	return FALSE;
}

DWORD CTimeZoneInformation::GetCurrentTimeZone(TIME_ZONE_INFORMATION& tziNative)
{
	DWORD retVal = ::GetTimeZoneInformation(&tziNative);

	return retVal;
}

BOOL CTimeZoneInformation::FindTimeZoneFromDisplayName(char *pDisplayName, TimeZoneInfo& tziNative)
{
	vector<TimeZoneInfo>::iterator iter = m_vctZones.begin();
	for (; iter != m_vctZones.end(); *iter++)
	{
		TimeZoneInfo zone = *iter;
		if(stricmp(zone.szDisplayName, pDisplayName) == 0)
		{
			memcpy(&tziNative, &zone, sizeof(TimeZoneInfo));
			return TRUE;
		}
	}
	return FALSE;
}

BOOL CTimeZoneInformation::FindTimeZoneFromKeyName(char *pKeyName, int Bias, TimeZoneInfo& tziNative)
{
	vector<TimeZoneInfo>::iterator iter = m_vctZones.begin();
	for (; iter != m_vctZones.end(); *iter++)
	{
		TimeZoneInfo zone = *iter;
		if(stricmp(zone.szName, pKeyName) == 0 && zone.tzi.Bias == Bias)
		{
			memcpy(&tziNative, &zone, sizeof(TimeZoneInfo));
			return TRUE;
		}
	}
	return FALSE;
}
/*
BOOL CTimeZoneInformation::FindTimeZoneFromIndex(DWORD dwIndex, int Bias, TimeZoneInfo& tziNative)
{
	vector<TimeZoneInfo>::iterator iter = m_vctZones.begin();
	for (; iter != m_vctZones.end(); *iter++)
	{
		TimeZoneInfo zone = *iter;
		if(dwIndex == zone.index && Bias == zone.tzi.Bias)
		{
			memcpy(&tziNative, &zone, sizeof(TimeZoneInfo));
			return TRUE;
		}
	}
	return FALSE;
}
*/

void CTimeZoneInformation::SetTimeZoneToCombo(CWnd *pWnd)
{
	((CComboBox*)pWnd)->ResetContent(); // 기존 내용 삭제

	EnumZones();
	vector<TimeZoneInfo>::iterator iter = m_vctZones.begin();
	for (; iter != m_vctZones.end(); *iter++)
	{
		TimeZoneInfo tzi = *iter;
		int index = ((CComboBox*)pWnd)->AddString(tzi.szDisplayName);
	}

	return;
}
